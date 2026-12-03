# Highlands Coffee — Quản lý cửa hàng

Bài tập lớn Lập trình .NET, Trường Đại học Điện lực. Ứng dụng C# WinForms (.NET 8), ADO.NET, SQL Server; một cửa hàng, một ứng dụng, ba vai trò. Không phải phần mềm chính thức của Highlands Coffee.

## 1. Thông tin sinh viên

Giảng viên: ThS. Cấn Đức Điệp. Lớp D19CNPM3, khóa 2024–2029.

| Họ và tên | Mã sinh viên | Phần phụ trách |
|---|---|---|
| Mai Thị Nguyệt Ánh | 24810310188 | Quản lý: sản phẩm, danh mục, topping, khuyến mãi, thống kê |
| Ngô Trung Chiến | 24810310198 | Nhân viên: đăng nhập, bán hàng, đơn hàng, thanh toán, tra cứu |
| Nguyễn Trường Giang | 24810310 (cần xác nhận đủ mã) | Khách hàng: đăng ký, đặt hàng, hồ sơ, đánh giá, phản hồi, tìm kiếm |

## 2. Hình ảnh kết quả thực tế

Chưa có ảnh chụp của bản mã nguồn này. Sau khi chạy thành công trên Windows, chụp đúng năm màn hình sau, lưu tại `images/` rồi nhúng vào README bằng cú pháp Markdown `![Tên ảnh](images/ten_anh.png)`; không dùng ảnh giả hoặc ảnh phiên bản cũ làm bằng chứng kiểm thử.

| Ảnh cần chụp | Đường dẫn |
|---|---|
| Màn hình chính của ứng dụng | `images/01_main_screen.png` |
| Quản lý sản phẩm (CRUD) | `images/02_crud_screen.png` |
| Bán hàng hoặc thanh toán | `images/03_transaction_screen.png` |
| Thống kê doanh thu và Top 5 | `images/04_report_screen.png` |
| Minh họa xử lý lỗi / an toàn dữ liệu | `images/05_error_handling.png` |

## 3. Kiến trúc và chức năng

```text
Highlands.sln
Database/
  ScriptDB.sql               # Cài đặt đầy đủ và dữ liệu mẫu khi DB chưa có sản phẩm
  DungChung/                 # SQL chạy có kiểm soát từ app
  QuanLy/                    # Ràng buộc UNIQUE tùy chọn
  KhachHang/                 # SQL khách hàng
HighlandsCoffee/
  DTO/                       # Các kiểu dữ liệu
  DAL/                       # Truy vấn SQL, giao dịch
  BUS/                       # Kiểm tra quyền, nghiệp vụ, giỏ hàng
  GUI/                       # WinForms, cấu hình, tài nguyên
```

Mỗi tầng có project riêng; chỉ GUI tạo EXE. Luồng nghiệp vụ chính: GUI → BUS → DAL → SQL Server; DTO mang dữ liệu. Giữ namespace cũ để tương thích Designer. Các kiểm tra giá, trạng thái và ràng buộc phụ thuộc dữ liệu vẫn nằm trong DAL cùng SqlTransaction. GUI còn tham chiếu kiểu cấu hình kết nối/ngoại lệ kỹ thuật từ DAL qua project reference bắc cầu. Quản lý tái sử dụng khung Nhân viên, không sao chép mã bán hàng.

- Quản lý: CRUD sản phẩm, danh mục, topping, khuyến mãi; thống kê doanh thu, sản phẩm bán chạy; dùng được chức năng Nhân viên. BUS kiểm tra phiên và quyền Quản lý.
- Nhân viên: bán tại quầy, giỏ hàng, lưu đơn tạm, nhận và xử lý đơn online, thanh toán tiền mặt/chuyển khoản, hóa đơn, lịch sử, tìm kiếm. Chỉ ghi doanh thu khi xác nhận đã thu tiền.
- Khách hàng: đăng ký/đăng nhập, thực đơn, giỏ hàng, đặt món, lịch sử/trạng thái và hủy đơn chờ, hồ sơ, đổi mật khẩu, đánh giá món đã mua, phản hồi.
- Các tiện ích tài khoản nội bộ theo quyền quản lý đã có từ bản gốc được giữ lại. Không thêm quản lý kho, chi phí/lợi nhuận, tích điểm, OTP, ví điện tử, đa chi nhánh hoặc kết nối cổng thanh toán. Chuyển khoản là phương thức được ghi nhận, không xác thực ngân hàng tự động.

### Vị trí ôn tập

Tất cả đường dẫn dưới đây tính từ `HighlandsCoffee/`.

| Kiến thức / nghiệp vụ | File |
|---|---|
| Kết nối, SqlParameter, SqlDataAdapter, ExecuteScalar | `DAL/DungChung/Database.cs` |
| CRUD, tìm kiếm LIKE | `DAL/QuanLy/SanPhamDAL.cs`, `BUS/QuanLy/SanPhamBUS.cs`, `GUI/QuanLy/FormQuanLySanPham.cs` |
| Đăng nhập và vai trò | `GUI/DungChung/UnifiedLogin.cs`, `BUS/DungChung/TaiKhoanBUS.cs`, `DAL/DungChung/TaiKhoanDAL.cs` |
| Kiểm tra quyền | `BUS/DungChung/PhienLamViec.cs`, `DTO/NhanVien/NhanVien.cs` |
| Giỏ hàng, danh sách đối tượng | `BUS/DungChung/GioHang.cs`, `DTO/DungChung/Models.cs` |
| SqlTransaction, Commit, Rollback | `DAL/NhanVien/DonHangDAL.cs` |
| Thanh toán | `GUI/NhanVien/FormThanhToan.cs`, `BUS/NhanVien/DonHangBUS.cs` |
| Đơn online, async/await, Task.Run | `GUI/NhanVien/FormDonOnline.cs`, `GUI/NhanVien/FormKhung.cs` |
| Thống kê ExecuteScalar, SqlDataReader, DataTable | `DAL/QuanLy/ThongKeDAL.cs`, `BUS/QuanLy/ThongKeBUS.cs`, `GUI/QuanLy/FormThongKe.cs` |
| Đặt hàng khách | `GUI/KhachHang/MainForm.DatHang.cs`, `BUS/KhachHang/KhachBUS.cs`, `DAL/KhachHang/KhachDAL.DonHang.cs` |
| Đánh giá | `GUI/KhachHang/MainForm.DanhGia.cs`, `DAL/KhachHang/KhachDAL.DanhGia.cs` |

Các file `.Designer.cs` chứa khai báo và bố trí control, không cần học thuộc từng dòng. Giữ giao diện điều hướng hiện tại; không chuyển sang MDI hoặc thêm SqlCommandBuilder/CancellationTokenSource chỉ để có kỹ thuật không cần thiết. Các tác vụ nền hiện có dùng await hoặc BeginInvoke để cập nhật UI; chưa kiểm thử cross-thread khi chạy thật.

## 4. Chạy ứng dụng

1. Windows, Visual Studio 2022 có workload .NET desktop development, .NET 8 SDK, SQL Server.
2. Mở `Highlands.sln`, restore NuGet, chọn `GUI` làm Startup Project, Rebuild Solution, F5.
3. Cấu hình đúng instance SQL Server và HighlandsDB trong hộp thoại kết nối hoặc `HighlandsCoffee/GUI/ketnoi.config`. Mặc định localhost\SQLEXPRESS, Windows Authentication. Không commit thông tin kết nối cá nhân, mật khẩu hoặc file backup. Có thể sử dụng biến môi trường HIGHLANDS_DB_CONNECTION / HIGHLANDS_DB_PASSWORD.
4. App kiểm tra bảng cần thiết; không reset DB. Nếu dùng SSMS cài đặt thủ công, sao lưu và kiểm tra `Database/ScriptDB.sql` trước khi chạy trên đúng server. Script tạo bảng nếu thiếu, thêm ràng buộc chống trùng nếu phù hợp, nạp menu mẫu chỉ khi chưa có sản phẩm. Không chạy cài đặt thử trên dữ liệu thật. Cấu trúc CSDL cũ của nhóm chưa được kiểm chứng trực tiếp.

Các script nhỏ được giữ để app nhúng và thực hiện đúng luồng cài đặt trước đây. Các batch đánh dấu SSMS-ONLY trong ScriptDB.sql chỉ dành cho cài đặt thủ công. `Database/DungChung/dong-bo-don-cu.sql` bổ sung lịch sử đơn cũ khi cần; không xóa đơn. `Database/QuanLy/tao-bang.sql` chỉ thêm ràng buộc UNIQUE tùy chọn.

### Tài khoản demo

Chỉ khi cần tạo/đặt lại tài khoản trên HighlandsDB thử nghiệm, chạy tại thư mục chứa solution:

```powershell
dotnet run --project .\HighlandsCoffee\GUI\GUI.csproj -- --setup-demo-accounts
```

Xác nhận đúng máy chủ và database. ql001 (Quản lý), nv001 (Nhân viên), kh001 (Khách hàng); mật khẩu mẫu chung 12345678. Thao tác có thể đặt lại mật khẩu/vai trò tài khoản mẫu, không thực hiện tự động khi chạy thông thường. Không dùng mật khẩu mẫu cho dữ liệu thật.

## 5. Phân công và GitHub

Repo nộp công khai theo yêu cầu thực hành; không đưa dữ liệu khách hàng, mật khẩu SQL, bin/obj/.vs hoặc file ZIP lên Git. Ba gói mã nguồn được chia không trùng đường dẫn; phần dùng chung được phân bổ theo trách nhiệm đề xuất, cần thống nhất trong nhóm theo công việc thực tế.

| Nhánh | Người phụ trách | Phần riêng và phần dùng chung được giao | Số file |
|---|---|---|---:|
| `quan-ly` | Ánh | Quản lý; SQL khởi tạo và menu mẫu; kết nối, cấu hình, cài đặt CSDL | 45 |
| `nhan-vien` | Chiến | Nhân viên; giỏ hàng, thực đơn, khuyến mãi dùng chung, hộp chọn món và ảnh sản phẩm | 45 |
| `khach-hang` | Giang | Khách hàng; xác thực, phiên, đăng nhập chung, tích hợp, tài nguyên giao diện chung còn lại, solution, cấu hình project và README | 44 |

Để mỗi thành viên chỉ cần một gói ZIP, không cần gói bộ khung thứ tư:

1. Nhóm trưởng tạo repository trống và mời hai thành viên. Khởi tạo một commit rỗng trên main (không thêm README từ giao diện GitHub). Tại thư mục mới trên máy, chạy `git init -b main`, `git commit --allow-empty -m "Khoi tao repository"`, `git remote add origin <URL-repo-chinh>`, `git push -u origin main`. Nếu repo đã có commit, không thực hiện bước khởi tạo hoặc ghi đè lịch sử.
2. Mỗi thành viên clone repo chính vào thư mục riêng, tạo nhánh của mình từ main. Giải nén gói ZIP của mình trực tiếp vào gốc repo đã clone (gói chứa đường dẫn Database/, HighlandsCoffee/, ...; không tạo thư mục lồng). Không giải nén đè lên công việc chưa commit.
3. Ví dụ người phụ trách Nhân viên, thực hiện trong repo đã clone, trước khi giải nén gói:

```powershell
git switch main
git pull --ff-only origin main
git switch -c nhan-vien
# Giai nen goi NhanVien vao goc repo clone, khong chep file ZIP.
git add -- .
git diff --cached --stat
git commit -m "Them phan he nhan vien va code dung chung phu trach"
git push -u origin nhan-vien
```

Hai người còn lại thay tên nhánh và nội dung commit phù hợp. Dùng tên và email Git của chính mình. Kiểm tra danh sách file staged, chỉ commit công việc thực tế của mình. Không tạo lịch sử giả.

4. Mở Pull Request của từng nhánh vào main, merge lần lượt Nhân viên → Quản lý → Khách hàng, chọn Create a merge commit để giữ commit gốc. Không xóa nhánh cho đến khi kiểm tra xong.
5. Sau khi merge đủ ba gói, main có 134 file nguồn (chưa tính ảnh chụp bổ sung sau này), gồm đủ bốn project và một ứng dụng GUI. Các gói riêng không build độc lập; chỉ mở Highlands.sln khi đã ghép đủ. Cả ba thành viên pull main mới về để học và kiểm thử.

## 6. Kiểm thử trước khi nộp

Thực hiện trên database thử nghiệm đã sao lưu:

1. Rebuild Solution, đăng nhập/đăng xuất đủ ba vai trò. Nhân viên không mở trang quản lý. Quản lý mở được bán hàng và đơn online.
2. Thêm/sửa sản phẩm, thử giá 0, tên trống; tìm với từ khóa `%' OR 1=1 --` (phải được xử lý như dữ liệu tìm kiếm, không chạy như câu SQL). Không dùng dữ liệu thật khi kiểm thử.
3. Khách đặt online; nhân viên xác nhận/thu tiền; kiểm tra đơn hoàn thành và doanh thu chỉ ghi một lần. Thử thanh toán hai lần cùng đơn.
4. Kiểm tra rollback trên DB thử nghiệm: tạo đơn online với món mới chưa từng bán, xóa món đó trước khi thu tiền, rồi thử hoàn thành đơn. Phải báo món không còn, không ghi hóa đơn/doanh thu mới và không hoàn thành đơn. Đây là kịch bản kiểm thử đề xuất, chưa thực hiện; nếu ràng buộc DB chặn xóa, dùng ca lỗi thực tế khác, không sửa DB để giả tạo kết quả.
5. Khách chỉ thấy đơn của mình, chỉ hủy đơn chờ, đánh giá món đã hoàn thành một lần. Thử mất kết nối, nhập sai mật khẩu, đổi mật khẩu.
6. Thống kê khoảng ngày đúng, Top 5, ngày không có dữ liệu; trong lúc tải báo cáo có thể di chuyển cửa sổ và đổi trang. Chụp 5 ảnh ở mục 2 khi chạy thực tế.

Bản này đã kiểm tra tĩnh đường dẫn và tổ chức mã nguồn, chưa build WinForms hoặc thực thi SQL Server trong môi trường Windows. Chưa xác nhận rubric chấm cuối kỳ riêng; các bài thực hành là căn cứ tham chiếu. Logo thương hiệu chỉ dùng trong đồ án, cần quyền khi phân phối công khai. Kiến trúc desktop truy cập SQL trực tiếp phù hợp môi trường đồ án/mạng tin cậy, không phải hệ thống bán hàng triển khai công khai.
