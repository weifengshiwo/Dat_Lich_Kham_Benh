# Đặt lịch khám bệnh – BookingCare (CMP175)

Ứng dụng web đặt lịch khám bệnh mô phỏng giao diện [BookingCare – Bác sĩ khám răng](https://bookingcare.vn/kham-chua-benh/bac-si-kham-rang--i682), xây dựng theo chương trình **CMP175 – Lập trình Web** (HUTECH).

## Công nghệ (theo học phần)

- **Front-end:** HTML, CSS, JavaScript, Bootstrap, jQuery
- **Back-end:** ASP.NET Core MVC (.NET 10)
- **Cơ sở dữ liệu:** SQL Server + Entity Framework Core (Code First)
- **Ajax / Web API:** `BacSiApiController` tìm kiếm bác sĩ realtime

## Chạy dự án

```bash
cd DatLichKhamBenh
dotnet run
```

Mở trình duyệt: `https://localhost:5xxx` hoặc `http://localhost:5xxx`

**Trang chính:** `/kham-chua-benh/bac-si-kham-rang`

## Cấu trúc

| Thành phần | Mô tả |
|------------|--------|
| `KhamChuaBenhController` | Trang danh sách bác sĩ khám răng |
| `BacSiController` | Chi tiết bác sĩ |
| `LichHenController` | Đặt lịch & quản lý lịch hẹn |
| `Api/BacSiApiController` | API Ajax tìm kiếm |
| `Data/ApplicationDbContext` | EF Core |
| `Data/DbInitializer` | Seed dữ liệu từ BookingCare |

## Yêu cầu

- .NET SDK 10
- SQL Server LocalDB (mặc định trong `appsettings.json`)
