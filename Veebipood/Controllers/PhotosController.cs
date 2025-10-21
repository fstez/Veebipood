using Microsoft.AspNetCore.Mvc;

namespace Veebipood.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PhotosController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    public PhotosController(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;


    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int? albumId)
    {
        var client = _httpClientFactory.CreateClient("photos");
        var url = "photos";
        if (albumId.HasValue) url += $"?albumId={albumId.Value}";
        var response = await client.GetAsync(url);
        var content = await response.Content.ReadAsStringAsync();
        return Content(content, "application/json");
    }
}
