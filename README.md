# Hệ Thống Bán Vé Nhà Hát

Ứng dụng quản lý bán vé nhà hát gồm hai tầng tách biệt:

- **Backend** — ASP.NET Core 8 Web API (C#), xử lý toàn bộ nghiệp vụ và truy cập PostgreSQL
- **Frontend** — WinForms VB.NET (.NET 8), giao diện người dùng, giao tiếp với backend qua HTTP

```
┌─────────────────────┐        HTTP/JSON        ┌──────────────────────┐        SQL        ┌─────────────┐
│  WinForms (VB.NET)  │  ──────────────────────▶ │  ASP.NET Core API    │  ────────────── ▶ │  PostgreSQL │
│  TheaterTicketSystem│  ◀────────────────────── │  TheaterTicketSystem │  ◀──────────────  │  theater_db │
└─────────────────────┘                          │  .API                │                   └─────────────┘
                                                 └──────────────────────┘
```

---

## Mục lục

1. [Yêu cầu hệ thống](#1-yêu-cầu-hệ-thống)
2. [Cấu trúc dự án](#2-cấu-trúc-dự-án)
3. [Cài đặt PostgreSQL và tạo database](#3-cài-đặt-postgresql-và-tạo-database)
4. [Cấu hình kết nối](#4-cấu-hình-kết-nối)
5. [Cách chạy chương trình](#5-cách-chạy-chương-trình)
6. [API Endpoints](#6-api-endpoints)
7. [Hướng dẫn sử dụng](#7-hướng-dẫn-sử-dụng)
8. [Thiết kế database](#8-thiết-kế-database)
9. [Giả định và giới hạn](#9-giả-định-và-giới-hạn)

---

## 1. Yêu cầu hệ thống

| Thành phần | Phiên bản tối thiểu | Ghi chú |
|---|---|---|
| **Windows** | Windows 10 / 11 | WinForms chỉ chạy trên Windows |
| **.NET SDK** | 8.0 | Dùng chung cho cả API và WinForms |
| **PostgreSQL** | 13+ | Khuyến nghị 15 hoặc 16 |
| **RAM** | 2 GB trống | Đủ để chạy cả API lẫn WinForms |

Kiểm tra .NET đã cài:

```powershell
dotnet --version
# Kết quả mong muốn: 8.0.xxx
```

---

## 2. Cấu trúc dự án

```
P.ALPHA Interview/
├── TheaterTicketSystem.sln              ← Solution gộp cả 2 project
│
├── TheaterTicketSystem/                 ← Frontend: WinForms VB.NET
│   ├── Database/
│   │   └── create_tables.sql           ← Script tạo bảng PostgreSQL
│   ├── Forms/
│   │   ├── frmMain.vb                  ← Menu chính
│   │   ├── frmPerformanceMaster.vb     ← Quản lý suất diễn
│   │   ├── frmBooking.vb               ← Đặt vé
│   │   ├── frmSeatAssignment.vb        ← Sơ đồ ghế
│   │   └── frmReport.vb                ← Báo cáo
│   ├── Helpers/
│   │   ├── ApiClient.vb                ← HTTP client + DTOs phía FE
│   │   └── AppTheme.vb                 ← Màu sắc, font, helper UI
│   ├── Models/                         ← Domain models (tham chiếu)
│   ├── Program.vb                      ← Entry point
│   └── TheaterTicketSystem.vbproj
│
└── TheaterTicketSystem.API/             ← Backend: ASP.NET Core Web API (C#)
    ├── Controllers/
    │   ├── PerformancesController.cs
    │   ├── BookingsController.cs
    │   ├── SeatAssignmentsController.cs
    │   └── SeatTypesController.cs
    ├── Repositories/                    ← Data access layer (raw Npgsql)
    │   ├── DbConnectionFactory.cs
    │   ├── PerformanceRepository.cs
    │   ├── BookingRepository.cs
    │   ├── SeatAssignmentRepository.cs
    │   └── SeatTypeRepository.cs
    ├── Models/                          ← Domain models
    ├── DTOs/                            ← Request / Response DTOs
    ├── Program.cs                       ← Cấu hình DI, Swagger, CORS
    └── appsettings.json                 ← Connection string, URL
```

---

## 3. Cài đặt PostgreSQL và tạo database

### 3.1 Cài đặt PostgreSQL

Tải và cài từ trang chính thức: https://www.postgresql.org/download/windows/

Trong quá trình cài, ghi nhớ:
- **Port**: mặc định `5432`
- **Username**: mặc định `postgres`
- **Password**: tự đặt — sẽ dùng lại ở bước cấu hình

### 3.2 Tạo database

Mở **psql** (hoặc **pgAdmin**) và chạy:

```sql
CREATE DATABASE theater_db
    ENCODING = 'UTF8'
    LC_COLLATE = 'vi_VN.UTF-8'   -- hoặc 'en_US.UTF-8' nếu locale tiếng Việt chưa có
    LC_CTYPE = 'vi_VN.UTF-8'
    TEMPLATE = template0;
```

> **Lưu ý:** Nếu locale `vi_VN.UTF-8` không tồn tại trên máy, dùng `en_US.UTF-8` vẫn hoạt động bình thường với tiếng Việt, vì ứng dụng lưu Unicode UTF-8 trực tiếp.

Cú pháp đơn giản hơn (không cần locale):

```sql
CREATE DATABASE theater_db;
```

### 3.3 Tạo bảng và dữ liệu mẫu

```powershell
# Chạy từ thư mục gốc của repo
psql -U postgres -d theater_db -f "TheaterTicketSystem\Database\create_tables.sql"
```

Hoặc trong pgAdmin: mở file `TheaterTicketSystem/Database/create_tables.sql` và nhấn **Run (F5)**.

Script sẽ tạo 4 bảng và nạp sẵn:
- 3 loại ghế: Ghế thường (150.000 ₫), Ghế VIP (350.000 ₫), Ghế đôi (500.000 ₫)
- 4 suất diễn mẫu để kiểm thử

---

## 4. Cấu hình kết nối

### 4.1 Cấu hình API (backend)

Mở file **`TheaterTicketSystem.API/appsettings.json`** và chỉnh sửa:

```json
{
  "ConnectionStrings": {
    "TheaterDB": "Host=localhost;Port=5432;Database=theater_db;Username=postgres;Password=YOUR_PASSWORD;"
  },
  "Urls": "http://localhost:5000"
}
```

| Tham số | Giá trị mặc định | Mô tả |
|---|---|---|
| `Host` | `localhost` | Địa chỉ máy chủ PostgreSQL |
| `Port` | `5432` | Cổng PostgreSQL (mặc định) |
| `Database` | `theater_db` | Tên database đã tạo ở bước 3 |
| `Username` | `postgres` | Tài khoản PostgreSQL |
| `Password` | _(để trống)_ | **Thay bằng mật khẩu thực tế của bạn** |
| `Urls` | `http://localhost:5000` | Cổng API lắng nghe |

Cú pháp connection string đầy đủ khi có thêm yêu cầu:

```
Host=localhost;Port=5432;Database=theater_db;Username=postgres;Password=abc123;
Pooling=true;Minimum Pool Size=1;Maximum Pool Size=10;Timeout=30;
```

### 4.2 Cấu hình WinForms (frontend)

WinForms **không kết nối database trực tiếp**. Nó chỉ cần biết URL của API.

Nếu cần đổi URL API, mở **`TheaterTicketSystem/Helpers/ApiClient.vb`**, dòng 17:

```vbnet
Private Shared ReadOnly _baseUrl As String = "http://localhost:5000/api"
```

Thay `http://localhost:5000` thành địa chỉ API của bạn nếu chạy trên máy khác.

---

## 5. Cách chạy chương trình

### Bước 1 — Khởi động API (bắt buộc làm trước)

```powershell
cd "TheaterTicketSystem.API"
dotnet run
```

Kết quả thành công trông như sau:

```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

Kiểm tra API hoạt động: mở trình duyệt vào `http://localhost:5000/swagger` — sẽ thấy giao diện Swagger UI liệt kê tất cả endpoints.

> **Giữ cửa sổ terminal này mở.** API phải chạy liên tục trong suốt phiên làm việc.

![Giao diện swagger](./images/swagger.png)

### Bước 2 — Khởi động WinForms (mở terminal mới)

```powershell
cd "TheaterTicketSystem"
dotnet run
```

![Giao diện chính](./images/main_ui.png)

### Chạy từ Visual Studio / Rider

Mở file `TheaterTicketSystem.sln`, đặt **Multiple Startup Projects**:

1. `TheaterTicketSystem.API` — Start
2. `TheaterTicketSystem` — Start

Nhấn **F5** để chạy cả hai.

### Tóm tắt nhanh

```powershell
# Terminal 1
cd "TheaterTicketSystem.API" && dotnet run

# Terminal 2 (sau khi Terminal 1 đã hiện "Now listening")
cd "TheaterTicketSystem" && dotnet run
```

---

## 6. API Endpoints

Base URL: `http://localhost:5000/api`

### Suất diễn

| Method | Endpoint | Mô tả |
|---|---|---|
| `GET` | `/performances` | Lấy danh sách (hỗ trợ `?Name=`, `?FromDate=`, `?ToDate=`) |
| `GET` | `/performances/{id}` | Chi tiết một suất diễn |
| `POST` | `/performances` | Thêm suất diễn mới |
| `PUT` | `/performances/{id}` | Cập nhật suất diễn |
| `DELETE` | `/performances/{id}` | Xóa suất diễn (cascade xóa vé và ghế) |

### Loại ghế

| Method | Endpoint | Mô tả |
|---|---|---|
| `GET` | `/seattypes` | Lấy tất cả loại ghế và giá |

### Đặt vé

| Method | Endpoint | Mô tả |
|---|---|---|
| `GET` | `/bookings` | Toàn bộ danh sách vé đã đặt |
| `GET` | `/bookings/{id}` | Chi tiết một vé |
| `POST` | `/bookings` | Đặt vé mới (tự tính tổng tiền theo loại ghế) |
| `DELETE` | `/bookings/{id}` | Hủy vé (cascade xóa ghế đã gán) |

### Gán ghế & Báo cáo

| Method | Endpoint | Mô tả |
|---|---|---|
| `GET` | `/seatassignments/seatmap/{bookingId}` | Sơ đồ ghế: trạng thái toàn bộ ghế cho một booking |
| `POST` | `/seatassignments` | Lưu danh sách ghế đã chọn (dùng transaction, kiểm tra trùng) |
| `GET` | `/seatassignments/booking/{bookingId}` | Danh sách ghế đã gán của một booking |
| `GET` | `/seatassignments/report` | Thống kê tổng hợp (thêm `?performanceId=` để lọc) |
| `GET` | `/seatassignments/report/details` | Chi tiết từng booking kèm ghế đã gán |

Tài liệu API tương tác đầy đủ: **`http://localhost:5000/swagger`**

---

## 7. Hướng dẫn sử dụng

### 7.1 Quản lý suất diễn

1. Từ menu chính, nhấn **"Quản lý Suất Diễn"**
2. **Tìm kiếm**: Nhập tên vở diễn vào ô tìm kiếm, hoặc tích "Lọc theo ngày" để lọc khoảng thời gian, nhấn **Tìm kiếm**
3. **Thêm mới**: Nhấn **➕ Thêm mới** → điền thông tin → **Thêm suất diễn**
4. **Chỉnh sửa**: Chọn một hàng → nhấn **✏ Chỉnh sửa** (hoặc double-click) → sửa → **Lưu thay đổi**
5. **Xóa**: Chọn một hàng → nhấn **🗑 Xóa** → xác nhận

> Xóa suất diễn sẽ tự động xóa toàn bộ vé đặt và ghế gán thuộc suất diễn đó (CASCADE).

![Quản lý suất diễn](./images/performance.png)

### 7.2 Đặt vé

1. Từ menu chính, nhấn **"Đặt Vé"**
2. Tìm suất diễn theo tên ở ô tìm kiếm phía trên combobox → nhấn **Tìm**
3. Chọn suất diễn từ combobox
4. Nhập **Tên khách hàng** (bắt buộc) và số điện thoại (tùy chọn)
5. Chọn **Loại ghế** — tổng tiền tự động cập nhật
6. Nhập **Số lượng vé**
7. Nhấn **🎫 ĐẶT VÉ NGAY** → xác nhận → vé được lưu với trạng thái `pending`
8. Chuyển sang **"Gán Ghế"** để chọn vị trí cụ thể

> Sau khi đặt vé thành công, trạng thái là `pending`. Trạng thái chuyển sang `confirmed` khi đã gán đủ ghế.

![Đặt vé](./images/booking.png)

### 7.3 Gán ghế — Sơ đồ nhà hát

1. Từ menu chính, nhấn **"Gán Ghế"**
2. Chọn booking từ combobox (hiển thị tên khách, suất diễn, số vé, số ghế đã gán)
3. Sơ đồ 10×10 hiện ra với 4 màu:

   | Màu | Ý nghĩa |
   |---|---|
   | ⬜ Trắng | Ghế trống, có thể chọn |
   | 🟦 Xanh dương | Đang được chọn cho booking này |
   | 🟩 Xanh lá | Đã gán cho booking này từ trước |
   | 🟥 Đỏ | Đã gán cho booking khác — không thể chọn |

4. Click vào ghế trắng để chọn, click lại để bỏ chọn
5. Số ghế chọn phải **bằng đúng** số vé đã đặt
6. Nhấn **💾 Lưu Ghế** → xác nhận → hệ thống kiểm tra trùng lặp trong transaction rồi lưu

![Gán ghế](./images/seat.png)

### 7.4 Báo cáo

1. Từ menu chính, nhấn **"Báo Cáo Doanh Thu"**
2. Chọn suất diễn cụ thể hoặc "Tất cả suất diễn"
3. Nhấn **📊 Xem Báo Cáo**
4. Xem **Thống kê tổng hợp**: số vé đặt, số ghế đã gán, doanh thu theo từng loại ghế
5. Xem **Chi tiết booking**: từng vé kèm danh sách ghế đã gán

![Báo cáo](./images/report.png)

---

## 8. Thiết kế database

### Sơ đồ quan hệ

```
seat_types          performances
──────────          ────────────
id (PK)             id (PK)
name                play_name
price               start_time
description         duration_minutes
                    venue
                    description
                    total_seats
                    created_at
       │                    │
       │                    │
       ▼                    ▼
            bookings
            ────────
            id (PK)
            performance_id (FK → performances.id)
            customer_name
            customer_phone
            seat_type_id (FK → seat_types.id)
            quantity
            total_amount
            booking_date
            status ('pending' | 'confirmed' | 'cancelled')
                    │
                    ▼
            seat_assignments
            ────────────────
            id (PK)
            booking_id (FK → bookings.id)
            performance_id (FK → performances.id)
            seat_row  CHAR(1)   -- 'A' đến 'J'
            seat_col  INTEGER   -- 1 đến 10
            assigned_at
            UNIQUE (performance_id, seat_row, seat_col)
```

### Các ràng buộc quan trọng

| Ràng buộc | Mục đích |
|---|---|
| `UNIQUE (performance_id, seat_row, seat_col)` | Mỗi ghế chỉ được gán một lần trong một suất diễn |
| `ON DELETE CASCADE` trên `bookings` | Xóa suất diễn → xóa toàn bộ vé liên quan |
| `ON DELETE CASCADE` trên `seat_assignments` | Xóa vé → xóa ghế đã gán |
| `CHECK (status IN (...))` | Trạng thái vé chỉ được là `pending`, `confirmed`, `cancelled` |
| `CHECK (duration_minutes > 0)` | Thời lượng suất diễn phải dương |
| `CHECK (quantity > 0)` | Số lượng vé phải dương |
| `CHECK (seat_row BETWEEN 'A' AND 'J')` | Hàng ghế hợp lệ |
| `CHECK (seat_col BETWEEN 1 AND 10)` | Cột ghế hợp lệ |

---

## 9. Giả định và giới hạn

### Giả định thiết kế

| # | Giả định |
|---|---|
| 1 | Sơ đồ ghế **cố định 10 hàng × 10 cột** (A–J, cột 1–10), tổng 100 ghế mỗi suất diễn |
| 2 | Trường `total_seats` trong bảng `performances` được lưu để mở rộng sau, nhưng UI hiện tại luôn hiển thị lưới 10×10 |
| 3 | Giá vé được tính tại thời điểm đặt và lưu thẳng vào `total_amount` — thay đổi giá loại ghế sau này **không** ảnh hưởng đến vé đã đặt |
| 4 | Một booking gắn với **một loại ghế duy nhất** — không thể trộn loại ghế trong cùng booking |
| 5 | Dữ liệu mẫu ban đầu gồm 3 loại ghế chuẩn; giá chỉ có thể chỉnh sửa trực tiếp trong database |
| 6 | API chạy tại `http://localhost:5000` — giao tiếp qua HTTP (không HTTPS) ở môi trường phát triển |

### Giới hạn hiện tại

| # | Giới hạn | Hướng mở rộng |
|---|---|---|
| 1 | **Không có xác thực / phân quyền** — bất kỳ ai cũng có thể dùng API | Thêm JWT Authentication, phân quyền theo vai trò (admin, nhân viên) |
| 2 | **Không có trang chọn ghế đa loại** — một booking chỉ được một loại ghế | Cho phép booking chứa nhiều `booking_item` với loại ghế khác nhau |
| 3 | **Sơ đồ 10×10 cứng trong code** — không phản ánh `total_seats` trong DB | Đọc cấu hình hàng/cột từ DB và vẽ sơ đồ động |
| 4 | **Không có chức năng in vé / xuất PDF** | Tích hợp thư viện iTextSharp hoặc QuestPDF |
| 5 | **Không có thống kê theo thời gian** (biểu đồ, xu hướng) | Tích hợp OxyPlot hoặc LiveCharts cho WinForms |
| 6 | **Chỉ chạy trên Windows** — WinForms không hỗ trợ đa nền tảng | Thay WinForms bằng Avalonia UI hoặc MAUI nếu cần cross-platform |
| 7 | **Không có xử lý đồng thời thực sự** cho trường hợp nhiều máy trạm cùng gán ghế | Đã có transaction + kiểm tra trùng phía server, đủ cho môi trường nhỏ. Thêm locking bi quan nếu cần scale |
| 8 | **Không có tính năng hoàn tiền / refund** — hủy vé chỉ xóa record | Thêm cột `refund_amount`, `refund_date` và luồng hoàn tiền |
| 9 | **Connection string lưu plaintext** trong `appsettings.json` | Dùng `dotnet user-secrets`, Azure Key Vault, hoặc biến môi trường OS cho production |
| 10 | **Không có migration tự động** — schema phải chạy thủ công qua SQL | Tích hợp FluentMigrator hoặc DbUp để quản lý version schema |

### Yêu cầu môi trường chạy

- Cả API và WinForms **phải chạy trên cùng một máy** hoặc trong cùng mạng nội bộ
- PostgreSQL phải **chấp nhận kết nối từ `localhost`** (mặc định đã được, kiểm tra `pg_hba.conf` nếu gặp lỗi xác thực)
- Tường lửa Windows không được chặn cổng `5000` (API) và `5432` (PostgreSQL)

---

## Thông tin công nghệ sử dụng

| Thành phần | Công nghệ | Phiên bản |
|---|---|---|
| Frontend | VB.NET WinForms | .NET 8.0 |
| Backend | ASP.NET Core Web API (C#) | .NET 8.0 |
| Cơ sở dữ liệu | PostgreSQL | 13+ |
| Driver DB | Npgsql | 8.0.3 (FE), 10.0.2 (API) |
| API Docs | Swashbuckle / Swagger | 10.1.5 |
| JSON | System.Text.Json | 10.0.5 |
