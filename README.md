# Watch Storage - Hệ Thống Quản Lý Tồn Kho Đồng Hồ

Hệ thống quản lý tồn kho được xây dựng với **ASP.NET Core Web API** (backend) và **Windows Forms** (ứng dụng desktop), tuân theo kiến trúc sạch (Clean Architecture).

## Kiến Trúc

```
┌─────────────────────┐      HTTP/JSON       ┌──────────────────────────────────┐
│  WinForms Client     │ ──────────────────→  │  ASP.NET Core Web API (.NET 9)   │
│  (Desktop App)       │ ←──────────────────  │                                  │
│                      │                      │  Controllers → Services → EF Core│
└─────────────────────┘                      │         ↓                        │
                                               │    SQL Server                    │
                                               └──────────────────────────────────┘
```

**Nguyên tắc thiết kế chính:**
- WinForms không truy cập trực tiếp database — mọi dữ liệu qua REST API
- Logic nghiệp vụ nằm trong tầng **Services**, không phải Controllers
- Controller chỉ xử lý các vấn đề HTTP (routing, validation, response)
- Database triggers tự động tính toán cột (`LineTotal`, `TotalAmount`)
- Sản phẩm sử dụng soft-delete (`IsActive`)

## Công Nghệ

| Thành phần          | Công nghệ                            |
|---------------------|---------------------------------------|
| Backend Framework   | ASP.NET Core 9.0 (MVC + Web API)     |
| ORM                 | Entity Framework Core 9.0            |
| Database            | SQL Server                            |
| Client              | Windows Forms (.NET 9.0-windows)     |
| API Documentation   | Swagger / OpenAPI                     |
| Xử lý lỗi           | Middleware tùy chỉnh + JSON cấu trúc  |

## Cấu Trúc Dự Án

```
Watch-Storage-FinalTerm.sln
├── database/
│   └── WatchStorageDb.sql                # Script tạo database đầy đủ (7 bảng, trigger, index, seed data)
├── WatchStorage/                          # Backend API
│   └── WatchStorage/
│       ├── Controllers/                   # API endpoints (mỏng)
│       │   ├── ProductsController.cs
│       │   ├── CustomersController.cs
│       │   ├── OrdersController.cs
│       │   └── DashboardController.cs
│       ├── Services/                      # Logic nghiệp vụ
│       │   ├── IProductService.cs / ProductService.cs
│       │   ├── ICustomerService.cs / CustomerService.cs
│       │   ├── IOrderService.cs / OrderService.cs
│       │   ├── IDashboardService.cs / DashboardService.cs
│       ├── Data/
│       │   └── WatchStorageDbContext.cs
│       ├── Models/
│       │   ├── Product.cs
│       │   ├── Customer.cs
│       │   ├── Order.cs
│       │   ├── OrderItem.cs
│       │   └── OrderStatus.cs
│       ├── Contracts/                     # DTOs Request/Response
│       │   ├── Common/
│       │   │   ├── ApiResponse.cs
│       │   │   └── PagedResponse.cs
│       │   ├── Products/
│       │   ├── Customers/
│       │   ├── Orders/
│       │   └── Dashboard/
│       ├── Middleware/
│       │   └── ExceptionHandlingMiddleware.cs
│       ├── Program.cs
│       └── appsettings.json
├── WatchStorage.Winforms/                 # Ứng dụng Desktop
│   └── WatchStorage.Winforms/
│       ├── Form1.cs                       # Menu chính
│       ├── ProductForm.cs                 # Quản lý sản phẩm
│       ├── CustomerForm.cs               # Quản lý khách hàng
│       ├── OrderForm.cs                  # Quản lý đơn hàng
│       ├── DashboardForm.cs              # Thống kê
│       ├── Services/
│       │   └── ApiClient.cs              # HTTP client wrapper
│       └── Models/
│           ├── ProductDto.cs
│           ├── CustomerDto.cs
│           ├── OrderDto.cs
│           ├── OrderItemDto.cs
│           └── DashboardDto.cs
└── README.md
```

## Cơ Sở Dữ Liệu

Database `WatchStorageDb` với 7 bảng, 3 trigger, 11+ index, ràng buộc đầy đủ và dữ liệu mẫu.

### Các Bảng

| Bảng              | Mô tả                          |
|-------------------|--------------------------------|
| Categories        | Danh mục sản phẩm (5 mẫu)     |
| Suppliers         | Nhà cung cấp (5 mẫu)          |
| Products          | Sản phẩm (10 mẫu)             |
| Customers         | Khách hàng (5 mẫu)            |
| Orders            | Đơn hàng                       |
| OrderItems        | Chi tiết đơn hàng              |
| StockTransactions | Lịch sử thay đổi tồn kho       |

### Các Trigger

| Trigger                              | Chức năng                                              |
|--------------------------------------|--------------------------------------------------------|
| `TR_OrderItems_RecalcOrderTotal`     | Tự động cập nhật `TotalAmount` khi thêm/xóa item      |
| `TR_Products_StockChange`            | Kiểm tra tồn kho âm + tự động ghi log thay đổi         |
| `TR_OrderItems_StockManagement`      | Trừ/hoàn tồn kho khi tạo/xóa đơn hàng + ghi audit trail|

### Ràng Buộc Quan Trọng
- Mã sản phẩm, khách hàng, đơn hàng là duy nhất
- `UnitPrice >= 0`, `StockQuantity >= 0`, `Quantity > 0`
- Xóa đơn hàng → cascade xóa OrderItems
- Xóa khách hàng bị chặn nếu có đơn hàng

Script tạo database đầy đủ: `database/WatchStorageDb.sql`

## API Endpoints

### Sản Phẩm

| Method | Endpoint                    | Mô tả                       |
|--------|-----------------------------|-----------------------------|
| GET    | `/api/products`             | Danh sách (`?search=&page=&pageSize=`) |
| GET    | `/api/products/{id}`        | Chi tiết                     |
| POST   | `/api/products`             | Thêm mới                     |
| PUT    | `/api/products/{id}`        | Cập nhật                     |
| DELETE | `/api/products/{id}`        | Soft-delete (`IsActive=false`) |

### Khách Hàng

| Method | Endpoint                    | Mô tả                       |
|--------|-----------------------------|-----------------------------|
| GET    | `/api/customers`            | Danh sách (`?search=&page=&pageSize=`) |
| GET    | `/api/customers/{id}`       | Chi tiết                     |
| POST   | `/api/customers`            | Thêm mới                     |
| PUT    | `/api/customers/{id}`       | Cập nhật                     |
| DELETE | `/api/customers/{id}`       | Xóa (chặn nếu có đơn hàng)   |

### Đơn Hàng

| Method | Endpoint                       | Mô tả                             |
|--------|---------------------------------|-----------------------------------|
| GET    | `/api/orders`                  | Danh sách (`?search=&page=&pageSize=`) |
| GET    | `/api/orders/{id}`             | Chi tiết (kèm items)              |
| POST   | `/api/orders`                  | Tạo mới (trừ tồn kho)             |
| DELETE | `/api/orders/{id}`             | Xóa (hoàn tồn kho)                |
| PUT    | `/api/orders/{id}/cancel`      | Hủy (hoàn tồn kho)                |

### Dashboard

| Method | Endpoint                    | Mô tả                                  |
|--------|-----------------------------|----------------------------------------|
| GET    | `/api/dashboard`            | Thống kê (`?fromDate=&toDate=`)        |

Kết quả trả về: doanh thu, số đơn hàng theo trạng thái, top 10 sản phẩm bán chạy, sản phẩm sắp hết hàng.

### Định Dạng Lỗi

```json
{
  "success": false,
  "message": "Mô tả lỗi",
  "errors": null
}
```

Mã HTTP:
| Mã | Ý nghĩa                          |
|----|----------------------------------|
| 400| Dữ liệu đầu vào không hợp lệ     |
| 404| Không tìm thấy tài nguyên         |
| 409| Xung đột (mã trùng, tồn kho không đủ) |
| 500| Lỗi máy chủ nội bộ                |

## Logic Nghiệp Vụ

### Quản Lý Tồn Kho
- **Tạo đơn hàng**: Tự động trừ tồn kho (dùng database transaction)
- **Tồn kho không đủ**: Trả về 409 kèm chi tiết sản phẩm
- **Xóa/Hủy đơn hàng**: Hoàn lại tồn kho
- **Audit trail**: Mọi thay đổi tồn kho được ghi vào bảng `StockTransactions`

### Vòng Đời Đơn Hàng
1. **Tạo mới** → Trạng thái `Pending`
2. **Hủy** → `PUT /api/orders/{id}/cancel` → trạng thái `Cancelled`, hoàn tồn kho
3. **Xóa** → Xóa vĩnh viễn, hoàn tồn kho

### Soft-Delete (Sản Phẩm)
- Sản phẩm dùng cờ `IsActive` thay vì xóa hẳn
- API chỉ trả về sản phẩm đang active
- Sản phẩm đã xóa không thể tham chiếu trong đơn hàng mới

## Hướng Dẫn Cài Đặt

### Yêu Cầu
- .NET 9.0 SDK
- SQL Server
- Visual Studio 2022 (khuyến nghị) hoặc VS Code

### 1. Tạo Database

Chạy script trong SSMS hoặc sqlcmd:
```powershell
sqlcmd -S POE\MAY1 -i database\WatchStorageDb.sql
```

Script tự động tạo database `WatchStorageDb` với đầy đủ bảng, trigger, index và dữ liệu mẫu.

### 2. Cấu Hình Kết Nối

Sửa `WatchStorage/WatchStorage/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=POE\\MAY1;Initial Catalog=WatchStorageDb;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;"
  }
}
```

### 3. Chạy API

```powershell
dotnet run --project .\WatchStorage\WatchStorage
```

URL mặc định:
- HTTP: `http://localhost:5057`
- Swagger UI: `http://localhost:5057/swagger`

### 4. Chạy WinForms Client

```powershell
dotnet run --project .\WatchStorage.Winforms\WatchStorage.Winforms
```

**Lưu ý:** Nếu API chạy ở cổng khác, sửa URL trong `Form1.cs`:
```csharp
_apiClient = new Services.ApiClient("http://localhost:5057");
```

### Kiểm Tra Nhanh
1. Khởi động API — kiểm tra Swagger tại `/swagger`
2. Khởi động WinForms client
3. Tạo sản phẩm (Manage Products → Create)
4. Tạo khách hàng (Manage Customers → Create)
5. Tạo đơn hàng (Manage Orders → chọn khách hàng, thêm items, Create)
6. Kiểm tra đơn hàng hiển thị trong danh sách
7. Mở Dashboard để xem thống kê

## Cải Tiến Trong Tương Lai

- **Xác thực & Phân quyền** — JWT để bảo vệ API
- **Phân trang WinForms** — Điều khiển phân trang trên client
- **Xuất dữ liệu** — Excel/PDF
- **Báo cáo** — Biểu đồ và lọc nâng cao
- **Caching** — Cache dữ liệu danh mục
- **Logging** — Serilog cho log có cấu trúc
- **Docker** — Container hóa API
- **SignalR** — Cập nhật real-time trạng thái đơn hàng
- **Unit Tests** — xUnit cho Services và Controllers
