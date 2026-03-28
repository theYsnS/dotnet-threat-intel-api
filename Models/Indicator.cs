namespace ThreatIntel.Models;

public enum IoCType { IP, Domain, Hash, URL, Email }
public enum ThreatLevel { Critical, High, Medium, Low, Unknown }

public class Indicator
{
    public int Id { get; set; }
    public IoCType Type { get; set; }
    public string Value { get; set; } = "";
    public ThreatLevel Threat { get; set; } = ThreatLevel.Unknown;
    public int ReputationScore { get; set; } = 0; // 0-100 (100 = most malicious)
    public string Source { get; set; } = "";
    public string Description { get; set; } = "";
    public List<string> Tags { get; set; } = new();
    public DateTime FirstSeen { get; set; } = DateTime.UtcNow;
    public DateTime LastSeen { get; set; } = DateTime.UtcNow;
    public int SightingsCount { get; set; } = 1;
    public bool IsActive { get; set; } = true;
}

public class BulkImportRequest
{
    public List<IndicatorCreate> Indicators { get; set; } = new();
}

public class IndicatorCreate
{
    public IoCType Type { get; set; }
    public string Value { get; set; } = "";
    public string Source { get; set; } = "";
    public string Description { get; set; } = "";
    public List<string> Tags { get; set; } = new();
}

public class ReputationResult
{
    public string Value { get; set; } = "";
    public int Score { get; set; }
    public ThreatLevel Threat { get; set; }
    public bool Found { get; set; }
    public int Sightings { get; set; }
}

public class ThreatStats
{
    public int TotalIndicators { get; set; }
    public int ActiveIndicators { get; set; }
    public Dictionary<string, int> ByType { get; set; } = new();
    public Dictionary<string, int> ByThreatLevel { get; set; } = new();
    public int AddedLast24h { get; set; }
    public int AddedLast7d { get; set; }
}
