using DatLichKhamBenh.Models;

namespace DatLichKhamBenh.Data;

public static class DbInitializer
{
    public static void Initialize(ApplicationDbContext context)
    {
        context.Database.EnsureCreated();

        if (context.ChuyenKhoas.Any())
            return;

        var nhaKhoa = new ChuyenKhoa
        {
            Ten = "Bác si khám rang",
            Slug = "bac-si-kham-rang",
            MoTa = "Danh sách bác si và co s? nha khoa uy tín giúp b?nh nhân d?t l?ch tru?c và khám hi?u qu?."
        };
        context.ChuyenKhoas.Add(nhaKhoa);
        context.SaveChanges();

        var coSo1 = new CoSoYTe
        {
            Ten = "Nha khoa Th?m m? Công ngh? cao VNES",
            MoTa = "Ð?i ngu bác si giàu kinh nghi?m, trang thi?t b? hi?n d?i theo tiêu chu?n châu Âu.",
            DiaChi = "Hà N?i",
            HinhAnh = "/images/clinic-vnes.svg",
            ChuyenKhoaId = nhaKhoa.Id
        };

        var coSo2 = new CoSoYTe
        {
            Ten = "Nha khoa Minh Châu",
            MoTa = "Chuyên sâu chỉnh nha, implant và ph?c hình th?m m? v?i h? th?ng vô trùng chu?n.",
            DiaChi = "TP. H? Chí Minh",
            HinhAnh = "/images/clinic-minhchau.svg",
            ChuyenKhoaId = nhaKhoa.Id
        };

        context.CoSoYTes.AddRange(coSo1, coSo2);
        context.SaveChanges();

        var bacSis = new List<BacSi>
        {
            new() { HoTen = "Bác si H?a Th? Xuân", MoTa = "Nhi?u nam kinh nghi?m linh v?c nha khoa, t?ng tu nghi?p t?i Ðài Loan.", DoTuoiKham = "7 - 40 tu?i", ChuyenKhoaId = nhaKhoa.Id, CoSoYTeId = coSo1.Id },
            new() { HoTen = "Bác si Ð? H?i Ðang", MoTa = "Hon 15 nam kinh nghi?m di?u tr? nha khoa t?ng quát và th?m m?.", DoTuoiKham = "T? 2 tu?i", ChuyenKhoaId = nhaKhoa.Id, CoSoYTeId = coSo1.Id },
            new() { HoTen = "ThS. BS Bùi Danh Luu", HocVi = "ThS. BS", MoTa = "Chuyên sâu c?y ghép implant và rang s? th?m m?.", ChuyenKhoaId = nhaKhoa.Id, CoSoYTeId = coSo2.Id },
            new() { HoTen = "Bác si Nguy?n Qu?c Ái", MoTa = "Hon 20 nam kinh nghi?m khám và di?u tr? nha khoa.", ChuyenKhoaId = nhaKhoa.Id, CoSoYTeId = coSo2.Id },
            new() { HoTen = "Bác si Tr?n Th? Lan Phuong", MoTa = "Chuyên gia ph?c hình và nha khoa tr? em.", ChuyenKhoaId = nhaKhoa.Id, CoSoYTeId = coSo2.Id },
            new() { HoTen = "BSCKI Lâm Van Vu?ng", HocVi = "BSCKI", MoTa = "Chuyên ch?nh nha ni?ng rang và c?y ghép implant.", ChuyenKhoaId = nhaKhoa.Id, CoSoYTeId = coSo2.Id }
        };

        context.BacSis.AddRange(bacSis);
        context.SaveChanges();
    }
}
