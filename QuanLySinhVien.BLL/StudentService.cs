using QuanLySinhVien.DAL;
using QuanLySinhVien.DAL.Entities;

namespace QuanLySinhVien.BLL;

public class StudentService
{
    private readonly StudentRepository _repository;

    public StudentService(StudentRepository repository)
    {
        _repository = repository;
    }

 
    public StudentService() : this(new StudentRepository()) { }

    public Task<List<Student>> LayDanhSachAsync() => _repository.LayDanhSachAsync();
    public Task<List<Student>> LocSinhVienDatAsync() => _repository.LocDatAsync();
    public Task<List<Class>> LayDanhSachLopAsync() => _repository.LayDanhSachLopAsync();

    public async Task ThemSinhVienAsync(string hoTen, double diem, int? classId)
    {
        KiemTra(hoTen, diem);
        await _repository.ThemAsync(new Student { FullName = hoTen, Grade = diem, ClassId = classId });
    }

    public async Task SuaSinhVienAsync(Student sv)
    {
        KiemTra(sv.FullName, sv.Grade);
        await _repository.SuaAsync(sv);
    }

    public Task XoaSinhVienAsync(int id) => _repository.XoaAsync(id);

    private static void KiemTra(string hoTen, double diem)
    {
        if (string.IsNullOrWhiteSpace(hoTen))
            throw new ArgumentException("Họ tên không được để trống!");
        if (diem < 0 || diem > 10)
            throw new ArgumentException("Điểm phải từ 0 đến 10!");
    }
}