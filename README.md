# CineWorld -- Website Quản Lý Phim

Website quản lý phim được xây dựng bằng **ASP.NET Core MVC (.NET 10)**.
Dự án hỗ trợ quản lý phim và thể loại, đăng ký/đăng nhập, giỏ hàng, đặt
hàng và gửi email xác nhận.
# 8. Tác giả

-   **Họ tên:** Nguyễn Minh Đăng
-   **Mã số sinh viên:** 87243020288
-   **Tên dự án:** CineWorld -- Website Quản Lý Phim

## 2. Công nghệ sử dụng

-   ASP.NET Core MVC -- .NET 10
-   C#
-   Entity Framework Core
-   SQL Server
-   ASP.NET Core Identity
-   Session và Newtonsoft.Json
-   HTML, CSS, Bootstrap/Razor Views
-   SMTP Gmail để gửi email xác nhận đơn hàng

## 3. Chức năng chính

-   Đăng ký, đăng nhập và quản lý tài khoản.
-   Quản lý phim: thêm, xem, chỉnh sửa và xóa phim.
-   Quản lý thể loại phim.
-   Tải lên và hiển thị hình ảnh poster phim.
-   Thêm phim vào giỏ hàng, cập nhật/xóa sản phẩm khỏi giỏ hàng.
-   Nhập thông tin giao hàng và đặt hàng.
-   Lưu hóa đơn, chi tiết hóa đơn và thông tin giao hàng vào SQL Server.
-   Gửi email xác nhận sau khi đặt hàng.
-   Giao diện trang danh sách phim theo phong cách CineWorld.

## 4. Cấu trúc dự án

``` text
87243020288_NguyenMinhDang/
├── Controllers/       # Các controller xử lý yêu cầu
├── Data/              # ApplicationDbContext
├── Extension/         # Tiện ích Session và dịch vụ email
├── Migrations/        # Entity Framework Core migrations
├── Models/            # Các model của hệ thống
├── Views/             # Giao diện Razor
├── Validation/        # Các thuộc tính kiểm tra dữ liệu
├── wwwroot/           # CSS, JavaScript và hình ảnh
├── appsettings.json   # Cấu hình ứng dụng (không commit secrets)
├── Program.cs         # Cấu hình và khởi chạy ứng dụng
└── *.csproj           # File project
```

## 5. Yêu cầu môi trường

-   Windows, macOS hoặc Linux.
-   .NET 10 SDK.
-   SQL Server hoặc SQL Server tương thích.
-   Visual Studio hoặc Visual Studio Code.

Kiểm tra SDK:

``` bash
dotnet --version
```

## 6. Cách chạy project

### Bước 1: Clone repository

``` bash
git clone <GITHUB_REPOSITORY_URL>
cd 87243020288_NguyenMinhDang
```

### Bước 2: Cấu hình chuỗi kết nối

Tạo hoặc cập nhật cấu hình `ConnectionStrings:DefaultConnection` trong
`appsettings.Development.json` hoặc User Secrets. Không sử dụng thông
tin đăng nhập thật trong file được commit lên GitHub.

Ví dụ cấu hình minh họa:

``` json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=YOUR_DATABASE;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True"
  }
}
```

Thay các giá trị minh họa bằng thông tin SQL Server của riêng bạn. Không
đăng tải mật khẩu thật.

### Bước 3: Cấu hình email (nếu sử dụng chức năng gửi email)

Cấu hình địa chỉ Gmail và App Password bằng User Secrets hoặc biến môi
trường. Không commit Gmail App Password lên GitHub.

### Bước 4: Khôi phục package và cập nhật cơ sở dữ liệu

``` bash
dotnet restore
dotnet ef database update
```

Nếu máy chưa có công cụ EF Core CLI, cài đặt:

``` bash
dotnet tool install --global dotnet-ef
```

### Bước 5: Chạy ứng dụng

``` bash
dotnet run
```

Mở địa chỉ local được hiển thị trong terminal, thường có dạng
`http://localhost:xxxx` hoặc `https://localhost:xxxx`.

## 7. Publish lên Somee

Tạo bản phát hành bằng lệnh:

``` bash
dotnet publish -c Release -o ./publish
```

Sau đó nén **nội dung bên trong** thư mục `publish` thành ZIP và tải lên
File Manager của Somee theo cấu hình hosting.

Lưu ý: Không đưa thông tin bí mật vào repository công khai. Cấu hình
trên máy chủ phải được thiết lập an toàn và phù hợp với môi trường
hosting.

## 8. Lưu ý bảo mật khi đưa lên GitHub

-   Không commit mật khẩu SQL Server, Gmail App Password, API key hoặc
    secret.
-   Không commit `appsettings.json` nếu file chứa thông tin bí mật.
-   Có thể commit `appsettings.json` đã thay các giá trị nhạy cảm bằng
    placeholder, hoặc chỉ commit `appsettings.example.json`.
-   Dùng `.gitignore` để loại bỏ `bin/`, `obj/`, `.vs/`, `publish/` và
    các file cấu hình cá nhân.
-   Nếu đã lỡ commit mật khẩu, xóa khỏi file hiện tại là chưa đủ: cần
    thay/thu hồi mật khẩu đã lộ và xử lý lịch sử Git nếu repository đã
    công khai.

