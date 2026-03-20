using FileSanitizer.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileSanitizer.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SanitizeController : ControllerBase
{
    private readonly SanitizationService _sanitizationService;

    public SanitizeController(SanitizationService sanitizationService)
    {
        _sanitizationService = sanitizationService;
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Sanitize(IFormFile file)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new ProblemDetails { Title = "No file provided.", Status = 400 });

        var fileBytes = new byte[file.Length];
        using var stream = file.OpenReadStream();
        await stream.ReadExactlyAsync(fileBytes);

        try
        {
            var sanitizedBytes = _sanitizationService.Sanitize(fileBytes);

            return File(sanitizedBytes, "application/octet-stream", file.FileName);
        }
        catch (NotSupportedException ex)
        {
            return BadRequest(new ProblemDetails { Title = ex.Message, Status = 400 });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ProblemDetails { Title = ex.Message, Status = 400 });
        }
    }
}
