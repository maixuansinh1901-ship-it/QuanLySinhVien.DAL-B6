using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.DAL.Entities;

namespace QuanLySinhVien.DAL
{
    public class StudentRepository
    {
        public async Task<List<Class>> LayDanhSachLopAsync()
        {
            using var context = new AppDbContext();
            return await context.Classes.ToListAsync();
        }

        public async Task<List<Student>> LayDanhSachAsync()
        {
            using var context = new AppDbContext();
            return await context.Students
                .Include(sv => sv.Class)
                .ToListAsync();
        }

        public async Task<List<Student>> LayDanhSachDatAsync()
        {
            using var context = new AppDbContext();
            return await context.Students
                .Include(sv => sv.Class)
                .Where(sv => sv.Grade >= 5)
                .OrderByDescending(sv => sv.Grade)
                .ToListAsync();
        }

        public async Task ThemAsync(Student sv)
        {
            using var context = new AppDbContext();
            context.Students.Add(sv);
            await context.SaveChangesAsync();
        }

        public async Task SuaAsync(Student svMoi)
        {
            using var context = new AppDbContext();
            Student? sv = await context.Students.FindAsync(svMoi.Id);
            if (sv != null)
            {
                sv.FullName = svMoi.FullName;
                sv.Grade = svMoi.Grade;
                sv.ClassId = svMoi.ClassId;
                await context.SaveChangesAsync();
            }
        }

        public async Task XoaAsync(int id)
        {
            using var context = new AppDbContext();
            Student? sv = await context.Students.FindAsync(id);
            if (sv != null)
            {
                context.Students.Remove(sv);
                await context.SaveChangesAsync();
            }
        }
    }
}