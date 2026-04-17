using BI_REPORTS_API.Reposit;
using Microsoft.AspNetCore.Mvc;
using BI_REPORTS_API.Model; 

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    private readonly IBI _repository;

    public WeatherForecastController(IBI repository)
    {
        _repository = repository;
    }

    [HttpGet("bilinks")]
    public IActionResult Getbilinks()
    {
        var result = _repository.GetBILinks();

        if (result == null)
        {
            return NotFound("No data found.");
        }

        return Ok(result);   
    }
    [HttpGet("GetPermisionStatus")]
    public IActionResult GetPermisionStatus(string user , string password)
    {
        bool result = _repository.GetPermisionStatusInterface(user , password);  

        return Ok(result);
    }


  

    [HttpPost]
    [Route("AddBILinks")]
    public IActionResult AddBILinks([FromBody] BILinkModel model)
    {
        var result = _repository.AddBILinks(
            model.Name, model.Color, model.BorderColor, model.Url, model.Visible
        );
        return Ok(result);
    }





}
