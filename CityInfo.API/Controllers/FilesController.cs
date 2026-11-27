using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace CityInfo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FilesController(FileExtensionContentTypeProvider fileExtensionContentTypeProvider) 
        : ControllerBase
    {
        // async = modifier
        // await = operator

        [HttpGet("{fileId}")]
        public async Task<ActionResult> DownloadFile(string fileId)
        {
            var filePath = "sample-file.pdf";

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("File not found.");
            }

            if (!fileExtensionContentTypeProvider.TryGetContentType(filePath, out var contentType))
            { 
                contentType= "application/octet-stream";
            }

            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            return File(fileBytes, contentType, Path.GetFileName(filePath));
        }

        [HttpPost]
        public async Task<ActionResult> UploadFile(IFormFile file)
        {
            if (file == null || file.Length == 0 
                || file.Length>20971520 || file.ContentType != "application/pdf")
            {
                return BadRequest("No file uploaded or an invalid file has been inputted.");
            }

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), 
                $"uploadedFile_{Guid.NewGuid()}_{file.FileName}");

            await using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Ok(new { FileName = file.FileName, FileSize = file.Length });
        }        
    }
}
