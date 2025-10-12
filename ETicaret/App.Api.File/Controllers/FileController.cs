using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace App.Api.File.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileController : ControllerBase
    {
        private readonly IWebHostEnvironment _environment;
        private readonly string _uploadPath;

        public FileController(IWebHostEnvironment environment)
        {
            _environment = environment;
            _uploadPath = Path.Combine(_environment.ContentRootPath, "Uploads");
            
            // Uploads klasörünü oluştur
            if (!Directory.Exists(_uploadPath))
            {
                Directory.CreateDirectory(_uploadPath);
            }
        }

        [HttpPost("upload")]
        [Authorize]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return BadRequest(new { message = "Dosya seçilmedi." });
                }

                // Dosya boyutu kontrolü (10MB)
                if (file.Length > 10 * 1024 * 1024)
                {
                    return BadRequest(new { message = "Dosya boyutu 10MB'dan büyük olamaz." });
                }

                // Dosya uzantısı kontrolü
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".pdf", ".doc", ".docx" };
                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                
                if (!allowedExtensions.Contains(fileExtension))
                {
                    return BadRequest(new { message = "Geçersiz dosya türü. Sadece resim, PDF ve Word dosyaları kabul edilir." });
                }

                // Benzersiz dosya adı oluştur
                var fileName = $"{Guid.NewGuid()}{fileExtension}";
                var filePath = Path.Combine(_uploadPath, fileName);

                // Dosyayı kaydet
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                return CreatedAtAction(nameof(Download), new { fileName }, new
                {
                    message = "Dosya başarıyla yüklendi.",
                    fileName = fileName,
                    originalName = file.FileName,
                    size = file.Length,
                    uploadPath = filePath
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Dosya yüklenirken bir hata oluştu." });
            }
        }

        [HttpGet("download")]
        [AllowAnonymous]
        public IActionResult Download([FromQuery] string fileName)
        {
            try
            {
                if (string.IsNullOrEmpty(fileName))
                {
                    return BadRequest(new { message = "Dosya adı belirtilmedi." });
                }

                var filePath = Path.Combine(_uploadPath, fileName);
                
                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound(new { message = "Dosya bulunamadı." });
                }

                var fileBytes = System.IO.File.ReadAllBytes(filePath);
                var contentType = GetContentType(Path.GetExtension(fileName));

                return File(fileBytes, contentType, fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Dosya indirilirken bir hata oluştu." });
            }
        }

        [HttpDelete("delete")]
        [Authorize]
        public IActionResult Delete([FromQuery] string fileName)
        {
            try
            {
                if (string.IsNullOrEmpty(fileName))
                {
                    return BadRequest(new { message = "Dosya adı belirtilmedi." });
                }

                var filePath = Path.Combine(_uploadPath, fileName);
                
                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound(new { message = "Dosya bulunamadı." });
                }

                System.IO.File.Delete(filePath);

                return Ok(new { message = "Dosya başarıyla silindi." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Dosya silinirken bir hata oluştu." });
            }
        }

        [HttpGet("list")]
        [Authorize]
        public IActionResult ListFiles()
        {
            try
            {
                var files = Directory.GetFiles(_uploadPath)
                    .Select(filePath => new
                    {
                        fileName = Path.GetFileName(filePath),
                        size = new FileInfo(filePath).Length,
                        uploadDate = System.IO.File.GetCreationTime(filePath),
                        extension = Path.GetExtension(filePath)
                    })
                    .OrderByDescending(f => f.uploadDate)
                    .ToList();

                return Ok(files);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Dosya listesi alınırken bir hata oluştu." });
            }
        }

        private string GetContentType(string extension)
        {
            return extension.ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                _ => "application/octet-stream"
            };
        }
    }
}
