namespace ExcelFIleUpload.Models
{
    public class Department
    {
        public int DepatmentID { get; set; }
        public string Name { get; set; }
        public string GroupName { get; set; }
        public DateTime ModifiedDate { get; set; }

        public Department()
        {
            
        }
        public Department(int depatmentID, string name, string groupName, DateTime modifiedDate)
        {
            DepatmentID = depatmentID;
            Name = name;
            GroupName = groupName;
            ModifiedDate = modifiedDate;
        }
    }
}
