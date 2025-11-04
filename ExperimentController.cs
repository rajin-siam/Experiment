using Microsoft.AspNetCore.Mvc;

namespace ConfigDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExperimentController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;

    public ExperimentController(IConfiguration configuration, IWebHostEnvironment environment)
    {
        _configuration = configuration;
        _environment = environment;
    }

    [HttpGet("all")]
    public IActionResult GetAllSettings()
    {
        return Ok(new
        {
            Environment = _environment.EnvironmentName,
            ApplicationName = _configuration["AppSettings:ApplicationName"],
            Version = _configuration["AppSettings:Version"],
            MaxItemsPerPage = _configuration["AppSettings:MaxItemsPerPage"],
            ConnectionString = _configuration.GetConnectionString("DefaultConnection"),
            EnableAdvancedFeatures = _configuration["FeatureFlags:EnableAdvancedFeatures"],
            EnableNotifications = _configuration["FeatureFlags:EnableNotifications"],
            WeatherApiKey = _configuration["ApiKeys:WeatherApiKey"],
            PaymentGateway = _configuration["ApiKeys:PaymentGateway"]
        });
    }

    [HttpGet("appsettings")]
    public IActionResult GetAppSettings()
    {
        return Ok(new
        {
            ApplicationName = _configuration["AppSettings:ApplicationName"],
            Version = _configuration["AppSettings:Version"],
            MaxItemsPerPage = _configuration["AppSettings:MaxItemsPerPage"]
        });
    }

    [HttpGet("connection")]
    public IActionResult GetConnectionString()
    {
        return Ok(new
        {
            ConnectionString = _configuration.GetConnectionString("DefaultConnection")
        });
    }

    [HttpGet("features")]
    public IActionResult GetFeatureFlags()
    {
        return Ok(new
        {
            EnableAdvancedFeatures = _configuration["FeatureFlags:EnableAdvancedFeatures"],
            EnableNotifications = _configuration["FeatureFlags:EnableNotifications"]
        });
    }

    [HttpGet("environment")]
    public IActionResult GetEnvironment()
    {
        return Ok(new
        {
            EnvironmentName = _environment.EnvironmentName,
            IsDevelopment = _environment.IsDevelopment(),
            IsProduction = _environment.IsProduction(),
            IsStaging = _environment.IsStaging()
        });
    }

    [HttpGet("EmailSettings")]
    public IActionResult GetEmailSettings()
    {
        return Ok(new
        {
            SmtpServer = _configuration["EmailSettings:SmtpServer"],
            Port = _configuration["EmailSettings:Port"],
            SenderEmail = _configuration["EmailSettings:SenderEmail"]
        });

    }
}

