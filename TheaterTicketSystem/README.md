# TheaterTicketSystem — WinForms Frontend

> Xem tài liệu đầy đủ tại [`../README.md`](../README.md)

Project này là phần **giao diện người dùng (WinForms VB.NET)** của hệ thống bán vé nhà hát.  
Nó **không kết nối trực tiếp vào PostgreSQL** — toàn bộ nghiệp vụ đi qua `TheaterTicketSystem.API`.

## Khởi động nhanh

```powershell
# Đảm bảo TheaterTicketSystem.API đang chạy trước, sau đó:
dotnet run
```

## Đổi URL API

Mở `Helpers/ApiClient.vb`, dòng 17:

```vbnet
Private Shared ReadOnly _baseUrl As String = "http://localhost:5000/api"
```
