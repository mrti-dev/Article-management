# Bóngđá+ - Tạp chí Bóng đá Điện tử

## Giới thiệu
**Bóngđá+** là ứng dụng web tin tức bóng đá được xây dựng trên nền tảng ASP.NET Web Forms (.NET Framework 4.7.2). Ứng dụng cho phép người dùng đọc tin tức, tìm kiếm bài viết, yêu thích bài viết và quản lý nội dung.

## Công nghệ sử dụng
- **Backend**: ASP.NET Web Forms (C#), .NET Framework 4.7.2
- **Frontend**: HTML5, CSS3, JavaScript
- **UI Library**: Font Awesome 7.2.0 (icons)
- **Dữ liệu**: Lưu trữ trong bộ nhớ ứng dụng (`Application` state)

## Cấu trúc dự án
```
BTL/
├── aspx/              # Trang giao diện
│   ├── home.aspx      # Trang chủ - hiển thị tin tức
│   ├── detail.aspx    # Chi tiết bài báo
│   ├── login.aspx     # Đăng nhập
│   ├── register.aspx  # Đăng ký tài khoản
│   ├── QuanLyBaiBao.aspx     # Quản lý bài báo (admin)
│   └── QuanLyTaiKhoan.aspx   # Quản lý tài khoản (admin)
├── css/               # Stylesheet
│   ├── global.css     # Hệ thống thiết kế chung (variables, components)
│   ├── home.css       # Trang chủ
│   ├── detail.css     # Chi tiết bài báo
│   ├── log_register.css   # Đăng nhập / Đăng ký
│   ├── QuanLy.css     # Quản lý tài khoản
│   └── QuanLy2.css    # Quản lý bài báo
├── class/             # Model classes
│   ├── article.cs     # Bài báo
│   └── user.cs        # Người dùng
├── image/             # Hình ảnh
├── fonts/             # Font Awesome icons
├── Global.asax.cs     # Khởi tạo dữ liệu mẫu
└── Web.config         # Cấu hình ứng dụng
```

## Chức năng chính

### Người dùng
- Xem danh sách tin tức theo danh mục (Việt Nam, Champions League, Tây Ban Nha, Đức, Pháp, Italia, Anh)
- Xem chi tiết bài báo với breadcrumb điều hướng
- Tìm kiếm bài viết theo từ khóa
- Yêu thích / bỏ yêu thích bài viết
- Đăng ký tài khoản mới
- Đăng nhập / đăng xuất

### Quản trị
- **Quản lý bài báo**: Thêm, sửa, xóa, tìm kiếm bài viết
- **Quản lý tài khoản**: Thêm, sửa, xóa, tìm kiếm người dùng

## Tài khoản mẫu
| Tài khoản | Mật khẩu | Vai trò |
|-----------|----------|---------|
| user | 123456 | Người dùng thông thường |
| admin1 | 123456 | Quản lý tài khoản |
| admin2 | 123456 | Quản lý bài báo |

## Hướng dẫn chạy
1. Mở solution `BTL.sln` bằng Visual Studio
2. Đảm bảo đã cài đặt .NET Framework 4.7.2
3. Build solution (Ctrl + Shift + B)
4. Chạy ứng dụng (F5)

## Thiết kế giao diện
- **Responsive**: Hỗ trợ Mobile (320px+), Tablet (768px+), Laptop (1024px+), Desktop (1440px+)
- **CSS Variables**: Màu sắc, spacing, typography được quản lý tập trung
- **Accessibility**: ARIA labels, semantic HTML, keyboard navigation, focus-visible
- **Animations**: Fade, slide, hover transitions (150-300ms)
- **Typography**: Hệ thống font phân cấp rõ ràng với `Segoe UI`

## Danh mục bài viết
1. Việt Nam
2. Champions League
3. Tây Ban Nha
4. Đức
5. Pháp
6. Italia
7. Anh
