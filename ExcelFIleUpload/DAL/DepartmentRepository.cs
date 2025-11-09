using ExcelFIleUpload.Models;
using System.Data;
using System.Data.SqlClient;

namespace ExcelFIleUpload.DAL
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly IDataAccess _dataAccess;

        public DepartmentRepository(IDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public async Task AddDepartmentsAsync(IEnumerable<Department> departments)
        {
            string insertSql = @"
                INSERT INTO HumanResources.Department (Name, GroupName, ModifiedDate)
                VALUES (@Name, @GroupName, @ModifiedDate)";


            var addParams = (IDbConnection connection, IDbCommand cmd, Department department) =>
            {
                cmd.Parameters.Add(new SqlParameter("@Name", department.Name));
                cmd.Parameters.Add(new SqlParameter("@GroupName", department.GroupName));
                cmd.Parameters.Add(new SqlParameter("@ModifiedDate", DateTime.Now));
                return cmd;
            };

            await _dataAccess.BulkInsertAsync(departments, addParams);
        }

        public Task<Department> GetAllDeprtmentsAsync()
        {
            throw new NotImplementedException();
        }
    }
}
