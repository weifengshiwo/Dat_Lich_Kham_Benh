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
            Ten = "Bác sĩ khám răng",
            Slug = "bac-si-kham-rang",
            MoTa = "Sau đây là một số bác sĩ giỏi (hoặc đơn vị uy tín) chuyên Bác sĩ khám răng. Bệnh nhân có thể đặt lịch trước tại đây để đi khám và điều trị hiệu quả."
        };
        context.ChuyenKhoas.Add(nhaKhoa);
        context.SaveChanges();

        var coSo1 = new CoSoYTe
        {
            Ten = "Khám Nha khoa tại Nha khoa Thẩm mỹ Công nghệ cao VNES",
            MoTa = "Đội ngũ bác sĩ là những chuyên gia giàu kinh nghiệm, với các bác sĩ chuyên khoa II, thạc sĩ và bác sĩ đã tu nghiệp tại các nước như Đức, Pháp. Hệ thống trang thiết bị hiện đại theo tiêu chuẩn Châu Âu.",
            DiaChi = "Hà Nội",
            HinhAnh = "/images/clinic-vnes.svg",
            LaPhongKham = true,
            ChuyenKhoaId = nhaKhoa.Id
        };

        var coSo2 = new CoSoYTe
        {
            Ten = "Khám nha tại Nha khoa Minh Châu",
            MoTa = "Đội ngũ bác sĩ chuyên môn cao, giàu kinh nghiệm, giảng viên và đào tạo chuyên sâu về nha khoa – đặc biệt trong chỉnh nha (niềng răng) và cấy ghép implant.",
            DiaChi = "TP. Hồ Chí Minh",
            HinhAnh = "/images/clinic-minhchau.svg",
            LaPhongKham = true,
            ChuyenKhoaId = nhaKhoa.Id
        };

        context.CoSoYTes.AddRange(coSo1, coSo2);
        context.SaveChanges();

        var bacSis = new List<BacSi>
        {
            new()
            {
                HoTen = "Bác sĩ Hứa Thị Xuân",
                MoTa = "Nhiều năm kinh nghiệm lĩnh vực Nha khoa. Từng học tập và tu nghiệp tại Đài Loan. Bác sĩ nhận khám và điều trị cho đối tượng từ 7 đến 40 tuổi.",
                DoTuoiKham = "7 - 40 tuổi",
                HinhAnh = "/images/doctor-placeholder.svg",
                ChuyenKhoaId = nhaKhoa.Id,
                CoSoYTeId = coSo1.Id
            },
            new()
            {
                HoTen = "Bác sĩ Đỗ Hải Đăng",
                MoTa = "Hiện là Trưởng phòng khám Nha khoa Dr. Hải Đăng. Hơn 15 năm kinh nghiệm trong lĩnh vực Nha khoa. Bác sĩ nhận khám cho khách hàng từ 2 tuổi trở lên.",
                DoTuoiKham = "Từ 2 tuổi trở lên",
                HinhAnh = "/images/doctor-placeholder.svg",
                ChuyenKhoaId = nhaKhoa.Id
            },
            new()
            {
                HoTen = "ThS. BS Bùi Danh Lưu",
                HocVi = "ThS. BS",
                MoTa = "Bác sĩ có gần 10 năm kinh nghiệm chuyên sâu trong lĩnh vực cấy ghép implant và răng sứ thẩm mỹ. Giảng viên Bộ môn Nha Chu và Implant tại Trường Đại học Phenikaa. Hiện đang công tác tại Nha khoa Bảo Việt.",
                HinhAnh = "/images/doctor-placeholder.svg",
                ChuyenKhoaId = nhaKhoa.Id
            },
            new()
            {
                HoTen = "Bác sĩ Nguyễn Quốc Ái",
                MoTa = "Bác sĩ có hơn 20 năm kinh nghiệm trong khám và điều trị Nha khoa. Bác sĩ phụ trách chuyên môn của Nha Khoa Bảo Việt. Đã trải qua hàng trăm ca điều trị đa dạng, từ nha khoa cơ bản đến cấy ghép implant và thẩm mỹ răng.",
                HinhAnh = "/images/doctor-placeholder.svg",
                ChuyenKhoaId = nhaKhoa.Id
            },
            new()
            {
                HoTen = "Bác sĩ Trần Thị Lan Phương",
                MoTa = "Bác sĩ có nhiều năm kinh nghiệm về Nha khoa, Nha khoa Trẻ em. Chuyên gia Phục Hình và Nha Khoa Trẻ Em tại Nha Khoa Bảo Việt. Tốt nghiệp Trường Đại học Y Hà Nội.",
                HinhAnh = "/images/doctor-placeholder.svg",
                ChuyenKhoaId = nhaKhoa.Id
            },
            new()
            {
                HoTen = "Bác sĩ Trần Thanh Phương",
                MoTa = "Bác sĩ có chuyên môn trong lĩnh vực chỉnh nha và răng sứ thẩm mỹ. Tốt nghiệp Răng hàm mặt, Đại học Y Hà Nội. Hiện đang công tác tại Nha khoa Bảo Việt.",
                HinhAnh = "/images/doctor-placeholder.svg",
                ChuyenKhoaId = nhaKhoa.Id
            },
            new()
            {
                HoTen = "Bác sĩ Nguyễn Trung Thành",
                MoTa = "Nhiều năm kinh nghiệm trong khám và điều trị chuyên khoa Răng Hàm Mặt. Hiện đang công tác tại Bệnh viện Hồng Ngọc.",
                HinhAnh = "/images/doctor-placeholder.svg",
                ChuyenKhoaId = nhaKhoa.Id
            },
            new()
            {
                HoTen = "Bác sĩ Lê Thị Bích Phương",
                MoTa = "Nhiều năm kinh nghiệm trong lĩnh vực Nha khoa. Bác sĩ Cấp I, Giám đốc chuyên môn tại Nha khoa Lạc Việt Intech. Bác sĩ nhận khám mọi độ tuổi.",
                DoTuoiKham = "Mọi độ tuổi",
                HinhAnh = "/images/doctor-placeholder.svg",
                ChuyenKhoaId = nhaKhoa.Id
            },
            new()
            {
                HoTen = "BSCKI Lâm Văn Vượng",
                HocVi = "BSCKI",
                MoTa = "Tốt nghiệp thủ khoa đầu ra khóa 22 bác sĩ Chuyên Khoa I Răng hàm mặt – Trường Đại học Y Hà Nội. Giảng viên chỉnh nha, đã đào tạo cho hàng trăm y bác sĩ. Chuyên sâu: Chỉnh nha niềng răng và cấy ghép Implant.",
                HinhAnh = "/images/doctor-placeholder.svg",
                ChuyenKhoaId = nhaKhoa.Id,
                CoSoYTeId = coSo2.Id
            },
            new()
            {
                HoTen = "Bác sĩ Nguyễn Thị Thu Hiền",
                MoTa = "Nhiều năm kinh nghiệm lĩnh vực Nha khoa. Tốt nghiệp Khoa Răng hàm mặt - Đại học Y Hà Nội.",
                HinhAnh = "/images/doctor-placeholder.svg",
                ChuyenKhoaId = nhaKhoa.Id
            }
        };

        context.BacSis.AddRange(bacSis);
        context.SaveChanges();
    }
}
