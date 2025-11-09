namespace ExcelFIleUpload.Services
{
    public interface IDepartmentService
    {
        Task ProcessExcelUploadAsync(IFormFile formFile);
    }
}
