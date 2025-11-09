using ExcelFIleUpload.Models;

namespace ExcelFIleUpload.DAL
{
    public interface IDepartmentRepository
    {
        Task<Department> GetAllDeprtmentsAsync();
        Task AddDepartmentsAsync(IEnumerable<Department> departments);
    }
}
