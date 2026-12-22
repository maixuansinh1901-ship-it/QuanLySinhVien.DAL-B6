using QuanLySinhVien.DAL;
using QuanLySinhVien.DAL.Entities;

namespace QuanLySinhVien.BLL
{
    public class StudentService
    {
        private readonly StudentRepository _repository = new StudentRepository();

        public async Task<List<Class>> LayDanhSachLopAsync()
        {
            return await _repository.LayDanhSachLopAsync();
        }

        public async Task<List<Student>> LayDanhSachAsync()
        {
            return await _repository.LayDanhSachAsync();
        }

        public async Task<List<Student>> LayDanhSachDatAsync()
        {
            return await _repository.LayDanhSachDatAsync();
        }

        public async Task ThemSinhVienAsync(string hoTen, double diem, int classId)
        {
            Validate(hoTen, diem);

            var svMoi = new Student
            {
                FullName = hoTen.Trim(),
                Grade = diem,
                ClassId = classId
            };
            await _repository.ThemAsync(svMoi);
        }

        public async Task SuaSinhVienAsync(int id, string hoTen, double diem, int classId)
        {
            Validate(hoTen, diem);

            var svSua = new Student
            {
                Id = id,
                FullName = hoTen.Trim(),
                Grade = diem,
                ClassId = classId
            };
            await _repository.SuaAsync(svSua);
        }

        public async Task XoaSinhVienAsync(int id)
        {
            await _repository.XoaAsync(id);
        }

        private static void Validate(string hoTen, double diem)
        {
            if (string.IsNullOrWhiteSpace(hoTen))
                throw new ArgumentException("Họ tên không được để trống!");

            if (diem < 0 || diem > 10)
                throw new ArgumentException("Điểm phải từ 0 đến 10!");
        }
    }
}