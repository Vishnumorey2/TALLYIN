using Microsoft.AspNetCore.Mvc;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TallyController : ControllerBase
{
    private readonly TallyService _tallyService;

    public TallyController(TallyService tallyService)
    {
        _tallyService = tallyService;
    }

    [HttpGet("status")]
    public IActionResult Status()
    {
        return Ok(new
        {
            message = "Tally API is configured",
            tallyUrl = "http://localhost:9000",
            status = "Ready for integration"
        });
    }

    [HttpGet("companies")]
    public async Task<IActionResult> GetCompanies()
{
    var result = await _tallyService.GetCompanies();
    return Ok(result);
}

[HttpPost("select-company")]
public async Task<IActionResult> SelectCompany([FromBody] SelectCompanyRequest request)
{
    var selected = await _tallyService.SelectCompany(request.CompanyName);

    if (!selected)
    {
        return NotFound(new
        {
            message = $"Company '{request.CompanyName}' was not found in Tally."
        });
    }

    return Ok(new
    {
        message = "Company selected successfully",
        companyName = request.CompanyName
    });
}

public class SelectCompanyRequest
{
    public string CompanyName { get; set; } = string.Empty;
}

}