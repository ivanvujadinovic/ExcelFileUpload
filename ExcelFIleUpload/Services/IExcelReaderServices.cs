using ExcelFIleUpload.Models;

namespace ExcelFIleUpload.Services
{
    public interface IExcelReaderServices
    {
        Task<List<Department>> ReadDepartmentFromExcelAsync(IFormFile formFile);
    }
}
