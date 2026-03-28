using Microsoft.EntityFrameworkCore;
using ThreatIntel.Models;

public interface IIoCService
{
    Task<List<Indicator>> GetAllAsync(int page = 1, int pageSize = 50);
    Task<Indicator?> GetByIdAsync(int id);
    Task<Indicator> CreateAsync(IndicatorCreate dto);
    Task<ReputationResult> CheckReputationAsync(string value);
    Task<List<Indicator>> SearchAsync(string query);
    Task<int> BulkImportAsync(List<IndicatorCreate> indicators);
    Task<ThreatStats> GetStatsAsync();
}

public class IoCService : IIoCService
{
    private readonly ThreatDbContext _db;
    public IoCService(ThreatDbContext db) => _db = db;

    public async Task<List<Indicator>> GetAllAsync(int page, int pageSize)
    {
        return await _db.Indicators
            .OrderByDescending(i => i.LastSeen)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<Indicator?> GetByIdAsync(int id) => await _db.Indicators.FindAsync(id);

    public async Task<Indicator> CreateAsync(IndicatorCreate dto)
    {
        var existing = await _db.Indicators.FirstOrDefaultAsync(i => i.Value == dto.Value);
        if (existing != null)
        {
            existing.SightingsCount++;
            existing.LastSeen = DateTime.UtcNow;
            existing.ReputationScore = Math.Min(100, existing.ReputationScore + 10);
            await _db.SaveChangesAsync();
            return existing;
        }

        var indicator = new Indicator
        {
            Type = dto.Type, Value = dto.Value, Source = dto.Source,
            Description = dto.Description, Tags = dto.Tags,
            ReputationScore = CalculateInitialScore(dto.Type)
        };
        indicator.Threat = ScoreToThreatLevel(indicator.ReputationScore);

        _db.Indicators.Add(indicator);
        await _db.SaveChangesAsync();
        return indicator;
    }

    public async Task<ReputationResult> CheckReputationAsync(string value)
    {
        var indicator = await _db.Indicators.FirstOrDefaultAsync(i => i.Value == value);
        if (indicator == null)
            return new ReputationResult { Value = value, Score = 0, Found = false, Threat = ThreatLevel.Unknown };

        return new ReputationResult
        {
            Value = value, Score = indicator.ReputationScore, Found = true,
            Threat = indicator.Threat, Sightings = indicator.SightingsCount
        };
    }

    public async Task<List<Indicator>> SearchAsync(string query)
    {
        return await _db.Indicators
            .Where(i => i.Value.Contains(query) || i.Description.Contains(query) || i.Source.Contains(query))
            .OrderByDescending(i => i.ReputationScore)
            .Take(100)
            .ToListAsync();
    }

    public async Task<int> BulkImportAsync(List<IndicatorCreate> indicators)
    {
        int count = 0;
        foreach (var dto in indicators)
        {
            await CreateAsync(dto);
            count++;
        }
        return count;
    }

    public async Task<ThreatStats> GetStatsAsync()
    {
        var all = await _db.Indicators.ToListAsync();
        var now = DateTime.UtcNow;
        return new ThreatStats
        {
            TotalIndicators = all.Count,
            ActiveIndicators = all.Count(i => i.IsActive),
            ByType = all.GroupBy(i => i.Type.ToString()).ToDictionary(g => g.Key, g => g.Count()),
            ByThreatLevel = all.GroupBy(i => i.Threat.ToString()).ToDictionary(g => g.Key, g => g.Count()),
            AddedLast24h = all.Count(i => (now - i.FirstSeen).TotalHours <= 24),
            AddedLast7d = all.Count(i => (now - i.FirstSeen).TotalDays <= 7),
        };
    }

    private static int CalculateInitialScore(IoCType type) => type switch
    {
        IoCType.IP => 40,
        IoCType.Domain => 50,
        IoCType.Hash => 70,
        IoCType.URL => 60,
        IoCType.Email => 30,
        _ => 20
    };

    private static ThreatLevel ScoreToThreatLevel(int score) => score switch
    {
        >= 80 => ThreatLevel.Critical,
        >= 60 => ThreatLevel.High,
        >= 40 => ThreatLevel.Medium,
        >= 20 => ThreatLevel.Low,
        _ => ThreatLevel.Unknown
    };
}
