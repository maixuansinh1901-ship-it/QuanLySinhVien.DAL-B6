namespace QuanLySinhVien.DAL.Entities
{
    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public double Grade { get; set; }

        public int ClassId { get; set; }
        public Class? Class { get; set; }
    }
}