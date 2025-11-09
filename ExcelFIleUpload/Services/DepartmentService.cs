
using ExcelFIleUpload.DAL;

namespace ExcelFIleUpload.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IExcelReaderServices _excelReaderServices;
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentService(IExcelReaderServices excelReaderServices, IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
            _excelReaderServices = excelReaderServices;
        }


        public async Task ProcessExcelUploadAsync(IFormFile formFile)
        {
            var departmentsToUpload = _excelReaderServices.ReadDepartmentFromExcelAsync(formFile);

            if (departmentsToUpload == null)
            {
                throw new InvalidOperationException("No valid data in excel file.");
            }

            await _departmentRepository.AddDepartmentsAsync((IEnumerable<Models.Department>)departmentsToUpload);
        }
    }
}
