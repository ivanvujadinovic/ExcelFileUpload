using ExcelFIleUpload.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace ExcelFIleUpload.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DepartmentControler : ControllerBase
    {
        private readonly IDepartmentService _departmentService;
        private readonly ILogger<DepartmentControler> _logger;
        public DepartmentControler(IDepartmentService departmentService, ILogger<DepartmentControler> logger)
        {
            _departmentService = departmentService;
            _logger = logger;
        }

        [HttpPost("upload-excel")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("File is not posted or it is empty.");
            }

            if (!file.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("Only .xlsx files are supported.");
            }

            try
            {
                await _departmentService.ProcessExcelUploadAsync(file);

                return Ok("Departments added successfuly.");
            }
            catch (InvalidOperationException ex) 
            {
                _logger.LogWarning(ex, "Error:", ex.Message);
                return BadRequest(ex.Message); 
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while executing excel file.");
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error: {ex.Message}");
            }
        }
    }
}
