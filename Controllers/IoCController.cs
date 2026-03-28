using Microsoft.AspNetCore.Mvc;
using ThreatIntel.Models;

[Route("api/ioc")]
[ApiController]
public class IoCController : ControllerBase
{
    private readonly IIoCService _service;
    public IoCController(IIoCService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1) =>
        Ok(await _service.GetAllAsync(page));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var indicator = await _service.GetByIdAsync(id);
        return indicator == null ? NotFound() : Ok(indicator);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] IndicatorCreate dto) =>
        Ok(await _service.CreateAsync(dto));

    [HttpGet("check/{value}")]
    public async Task<IActionResult> Check(string value) =>
        Ok(await _service.CheckReputationAsync(value));

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string q) =>
        Ok(await _service.SearchAsync(q));

    [HttpPost("bulk")]
    public async Task<IActionResult> BulkImport([FromBody] BulkImportRequest request) =>
        Ok(new { imported = await _service.BulkImportAsync(request.Indicators) });
}

[Route("api/stats")]
[ApiController]
public class StatsController : ControllerBase
{
    private readonly IIoCService _service;
    public StatsController(IIoCService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetStats() => Ok(await _service.GetStatsAsync());
}
