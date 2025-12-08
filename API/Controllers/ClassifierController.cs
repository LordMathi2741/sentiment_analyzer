using System.Text.Json;
using API.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace API.Controllers;

[ApiController]
[EnableRateLimiting("fixed")]
[Route("api/v1/classification")]
public sealed class ClassifierController : ControllerBase
{
    private readonly IClassifierService _classifierService;
    private readonly ILogger<ClassifierController> _logger;

    public ClassifierController(
        IClassifierService classifierService,
        ILogger<ClassifierController> logger
    )
    {
        _classifierService = classifierService;
        _logger = logger;
    }

    [HttpPost]
    public IActionResult Classify(string input)
    {
        var inputModel = new LLM.ConsoleApp.LLM.ModelInput
        {
            Col0 = input
        };
        _logger.LogInformation("Calling classification model...");
        var prediction = _classifierService.Classify(inputModel);
        _logger.LogInformation("Classification completed!.");
        _logger.LogInformation($"Prediction: {JsonSerializer.Serialize(prediction)}");
        return Ok(prediction);
    }
    
}