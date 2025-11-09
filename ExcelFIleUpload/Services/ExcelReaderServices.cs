using ExcelFIleUpload.Models;
using OfficeOpenXml;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Globalization;

namespace ExcelFIleUpload.Services
{
    public class ExcelReaderServices : IExcelReaderServices
    {
        public ExcelReaderServices()
        {
            OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
        }

        public async Task<List<Department>> ReadDepartmentFromExcelAsync(IFormFile formFile)
        {
            var departments = new List<Department>();

            if (formFile == null || formFile.Length == 0)
            {
                return departments;
            }

            using (var stream = new MemoryStream())
            {
                await formFile.CopyToAsync(stream);
                stream.Position = 0;
                using (var package = new ExcelPackage(stream))
                {
                    var worksheet = package.Workbook.Worksheets.FirstOrDefault();

                    if (worksheet == null)
                    {
                        return departments;
                    }

                    int rowCount = worksheet.Dimension.Rows;
                    int colCount = worksheet.Dimension.Columns;

                    var headerMap = new Dictionary<string, int>();
                    for (int col = 1; col <= colCount; col++)
                    {
                        var headerText = worksheet.Cells[1, col].Text.Trim();

                        if (!string.IsNullOrEmpty(headerText))
                        {
                            headerMap[headerText] = col;
                        }
                    }

                    for (int row = 2; row <= rowCount; row++)
                    {
                        var department = new Department();

                        if (headerMap.ContainsKey("Name"))
                        {
                            department.Name = worksheet.Cells[row, headerMap["Name"]].Text.Trim();
                        }

                        if (headerMap.ContainsKey("GroupName"))
                        {
                            department.GroupName = worksheet.Cells[row, headerMap["GroupName"]].Text.Trim();
                        }

                        if (headerMap.ContainsKey("ModifiedDate"))
                        {
                            //department.ModifiedDate = worksheet.Cells[row, headerMap["GroupName"]]; date da se sredi
                        }

                        if (!string.IsNullOrEmpty(department.Name) && !string.IsNullOrEmpty(department.GroupName))
                        {
                            departments.Add(department);
                        }
                    }
                }
            }

            return departments;
        }
    }
}
