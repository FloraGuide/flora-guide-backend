using Microsoft.AspNetCore.Mvc;
using FloraGuide.API.Models.DTOs;
using FloraGuide.API.Services.Interfaces;

namespace FloraGuide.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FlowerController : ControllerBase
{
    private readonly IFlowerIdentificationService _flowerIdentificationService;

    public FlowerController(IFlowerIdentificationService flowerIdentificationService)
    {
        _flowerIdentificationService = flowerIdentificationService;
    }

    [HttpPost("identify")]
    public async Task<IActionResult> IdentifyFlower([FromBody] FlowerIdentificationRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ImageBase64))
        {
            return BadRequest(new { message = "Image data is required" });
        }

        var result = await _flowerIdentificationService.IdentifyFlowerAsync(request.ImageBase64);

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(result);
    }

    [HttpPost("details")]
    public async Task<IActionResult> GetFlowerDetails([FromQuery] FlowerIdentificationResponse plant)
    {
        if (string.IsNullOrWhiteSpace(plant.ScientificName))
        {
            return BadRequest(new { message = "No flower furnished" });
        }
        var result = await _flowerIdentificationService.GetPlantDetailsAsync(plant);
        if (result == null)
        {
            return NotFound(new { message = "Flower details not found" });
        }
        return Ok(result);
    }
}