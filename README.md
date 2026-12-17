# Fruit Store | Quản lý cửa hàng trái cây

Ứng dụng WinForms tiếng Việt quản lý danh mục, nhà cung cấp, sản phẩm, khách hàng, đơn hàng và thống kê. SQL Server giữ dữ liệu nghiệp vụ. Trung tâm XML trao đổi dữ liệu, kiểm tra tệp và tạo báo cáo HTML có thể in.

## Chạy trên Windows

1. Mở `QuanLyCuaHangTraiCay.sln` bằng Visual Studio 2022 có workload **.NET desktop development** và targeting pack **.NET Framework 4.7.2**. Dự án dùng `System.Data.SqlClient` và các thư viện .NET Framework sẵn có.
2. Kiểm tra dịch vụ SQL Server và database `QuanLyCuaHangTraiCay`. Máy hiện tại đã có cấu hình `FruitShopDB` trong `App.config`. Giữ nguyên khi dùng đúng máy và database hiện tại. Khi triển khai trên máy mới, cấu hình khóa này cho máy đích bằng tài khoản được phép. Giữ kín cả tệp cấu hình cạnh EXE.
3. Chỉ khi **khởi tạo một môi trường trống riêng**, xem lại `QuanLyBanHang.sql` đã được cung cấp bên ngoài solution. Script chứa lệnh tạo database, tạo bảng và nạp dữ liệu mẫu. Không chạy lại trên database đang dùng. Ứng dụng không chạy script này.
4. Chọn **Debug | Any CPU** rồi nhấn **F5**, hoặc chạy `bin\Release\QuanLyCuaHangTraiCay.exe` sau khi build. Khi sao chép bản chạy, mang theo `.exe.config`, `Schemas`, `Templates` và thư mục `Samples` nếu cần demo. Không cần mạng để soạn thảo, kiểm tra, truy vấn hay chuyển đổi tệp cục bộ.

## Thử nhanh trong ba phút

Vào **Quản lý XML** từ menu bên trái. Mở **Kiểm tra XSD**, chọn `Samples\Valid\XPath_XSLT.xml` và bấm **Kiểm tra**. Trong **XPath**, chọn lại tệp rồi thử `sum(//SanPham/SoLuongTon)`. Kết quả là **112**. Trong **XSLT · HTML**, dùng cùng tệp với **Báo cáo tồn kho**. Tổng giá trị theo giá nhập là **10.100.000 VNĐ**. Các bước này không ghi SQL.

## Trao đổi dữ liệu

### Xuất XML

- Chọn loại dữ liệu. Với sản phẩm, nhập mã danh mục, mã nhà cung cấp hoặc khoảng giá bán. Giá nhập vào ô lọc không dùng dấu nhóm hàng nghìn. Bỏ trống để lấy tất cả. Với đơn hàng, đánh dấu ngày cần áp dụng, chọn trạng thái hoặc nhập một hay nhiều mã cách nhau bằng dấu phẩy.
- Bấm **Xem trước**. Đối chiếu số dòng và bộ lọc. Chuyển giữa **Bảng dữ liệu** và **Mã XML**. Khi chọn đơn, bảng dưới hiển thị các dòng hàng tương ứng. Trên lưới sản phẩm hoặc đơn hàng, dùng Ctrl/Shift rồi **Chỉ lấy dòng chọn** để thu hẹp. **Bỏ giới hạn mã** và xem trước lại để trở về phạm vi rộng hơn.
- Chọn **Kèm XSD** nếu cần bản schema cùng tên tệp. Chọn **Lưu XML**, đặt tên và thư mục. Tệp XML và XSD có xác nhận ghi đè riêng. Sau khi lưu, dùng **Mở tệp** hoặc **Mở thư mục**. Nếu hủy hộp thoại thì không xuất. Mỗi tệp được lưu riêng, cần kiểm tra cả hai nếu ổ đĩa gặp lỗi.
- Từ **Sản phẩm**, lọc hoặc chọn nhiều dòng rồi bấm **Xuất XML**. Lựa chọn được chuyển bằng danh sách mã và truy vấn lại trên SQL. **Nhập XML** mở thẳng tab nhập. Sau khi nhập thành công, đóng Trung tâm để tải lại sản phẩm.
- Từ **Lập đơn hàng**, sau khi lưu thành công dùng **Xuất XML** hoặc **Hóa đơn HTML** cho đơn vừa lưu. Các đơn cũ truy cập từ Trung tâm. Từ **Thống kê**, chọn ngày rồi **Xuất XML** hoặc **Doanh thu HTML** để dùng các đơn chưa hủy trong kỳ.

### Nhập XML

1. Chọn tệp bất kỳ ở **Nhập XML**. Chấp nhận `DanhSachSanPham`, `DanhSachDanhMuc`, `DanhSachNhaCungCap`, `DanhSachKhachHang` và sản phẩm cũ `FruitShopData`. Không nhập đơn hàng vì chúng liên quan ghi chi tiết, tổng tiền và trừ tồn kho.
2. Kiểm tra bảng và chọn từng dòng để xem dữ liệu XML, lỗi và giá trị thay đổi. Xanh lá là thêm, xanh dương là cập nhật, xám là không đổi, đỏ là không hợp lệ và cam là xung đột. Có thể **Xuất lỗi XML** để xem các dòng cần sửa. Tệp lỗi chứa nguyên bản ghi bên trong mỗi phần tử `Loi`, cần sửa trong tệp dữ liệu gốc hoặc bản sao đúng cấu trúc trước khi nhập.
3. Chọn **Chỉ thêm mới**, **Chỉ cập nhật** hoặc **Thêm mới và cập nhật**. Mặc định chỉ thêm mới và chưa chọn dòng nào. Đánh dấu từng dòng hoặc **Chọn hợp lệ**. Đổi chế độ sẽ bỏ chọn. Dòng không đổi, lỗi, xung đột hoặc trái chế độ bị khóa.
4. Với sản phẩm đã có, ứng dụng giữ ngày nhập và mặc định giữ tồn kho. Nếu cần điều chỉnh kho, bật **Cho ghi đè tồn kho**, xem lại hai cột tồn rồi chọn lại dòng. Hệ thống cảnh báo lần nữa khi có thay đổi. Sản phẩm mới nhận tồn ban đầu từ XML.
5. **Xác nhận nhập** và trả lời Có mới bắt đầu ghi. Tất cả dòng đã chọn được kiểm tra lại bằng cùng kết nối và một `SqlTransaction` mức `Serializable`. Trạng thái hoặc giá trị SQL thay đổi sau xem trước sẽ hủy lô. Chỉ khi commit xong mới có thông báo thành công. Khi có lỗi, kiểm tra thông báo rollback, chọn **Đối chiếu lại** trước khi thử tiếp. Nếu mất kết nối khi commit, kiểm tra trực tiếp kết quả trước khi nhập lại.
6. Không có thao tác xóa khi thiếu bản ghi. Cột tùy chọn vắng mặt được giữ khi sửa và dùng mặc định SQL hoặc NULL khi thêm. Chuỗi rỗng khác với phần tử bị thiếu. Tệp không thể yêu cầu đặt một cột hiện có về NULL.

## Làm việc với tài liệu

| Tab | Cách sử dụng |
| --- | --- |
| Soạn thảo | Mở XML, tìm, sao chép, sửa, định dạng và kiểm tra cú pháp. Xem cây, chọn nút để xem chi tiết, hoặc xem bảng. Ctrl+S để lưu hoặc dùng Lưu thành. Có cảnh báo nếu bỏ bản sửa. Tệp UTF-8 sai cú pháp có thể mở dạng văn bản để sửa trước khi lưu. |
| Kiểm tra XSD | Chọn XML, để tự nhận diện hoặc chọn một trong năm XSD đóng gói. Bấm Kiểm tra và chọn dòng lỗi để xem chi tiết. Dòng, cột, phần tử hiển thị khi bộ đọc cung cấp. XSD hợp lệ chưa đảm bảo nhập được. |
| XPath | Chọn tệp, chọn mẫu hoặc nhập biểu thức XPath 1.0. Thực thi để xem bảng nút hoặc một giá trị, số kết quả và thời gian gồm đọc tệp. Dùng Xóa để nhập truy vấn khác. |
| XSLT · HTML | Chọn XML sản phẩm cho danh sách hoặc tồn kho, XML đơn hàng cho hóa đơn hoặc doanh thu. Xem trước, Lưu HTML, Mở trình duyệt và Ctrl+P để in. Có thể dùng Tạo HTML từ bản xem trước xuất mà chưa cần lưu XML. |
| Lịch sử | Đọc 500 thao tác gần nhất trong `%LOCALAPPDATA%\FruitStore\LichSu.xml`. Thông báo ghi lịch sử thất bại tách riêng khỏi kết quả nghiệp vụ. |

Mở `DataXML\sanpham.xml` bằng **Soạn thảo → Chuẩn hóa tệp cũ** rồi **Lưu thành** tên khác để tạo bản chuẩn. Khi nhập, kiểm tra XSD và tạo HTML, việc chuyển đổi thực hiện trong bộ nhớ. XPath truy vấn trên tệp gốc đúng như đã chọn. Không thực thi schema nhúng.

## Quy ước và giới hạn

- Mỗi tài liệu có một gốc `DanhSach` nối tên bảng, mỗi dòng mang tên bảng. Tuân thủ thứ tự `xs:sequence` trong `Schemas`. Ngày giờ dạng `2026-01-01T08:00:00` theo giờ địa phương của SQL DATETIME, giá dạng `65000.50`, boolean `true/false` hoặc `1/0`. Xuất UTF-8, bỏ cột NULL. Mã là chuỗi có tiền tố theo loại.
- Tài liệu giới hạn 10 MiB, 200.000 phần tử, 64 cấp. Không chấp nhận DTD hay nạp tài nguyên bên ngoài. XPath giới hạn 1.024 ký tự truy vấn, 50.000 nút kết quả và 10 triệu ký tự giá trị. Nên chia nhỏ lô lớn vì đối chiếu giữ dữ liệu bảng trong bộ nhớ và có thể khóa bảng khi ghi.
- Ngày thống kê tính từ đầu ngày được chọn đến trước đầu ngày kế tiếp của ngày kết thúc. Doanh thu cộng `TongTien` của mọi đơn khác `DA_HUY`, gồm cả đơn chờ xử lý và đang giao. Ngưỡng sắp hết là 1–19, hết hàng là 0. Báo cáo HTML lấy dữ liệu từ tệp, không đối soát tệp bên ngoài với sổ bán hàng.

## Mã nguồn và kiểm thử

`Forms` chứa giao diện và các phần của `frmQuanLyXML`, `Database` đọc cấu hình, `Services` thực hiện xử lý XML, `Utils` kiểm tra dữ liệu liên hệ. `Schemas` có 5 XSD, `Templates` có 4 XSLT. `Samples\Valid` và `Samples\Invalid` được tách khỏi dữ liệu cũ. Trạng thái mới, sửa hay không đổi của tệp mẫu phụ thuộc dữ liệu SQL tại thời điểm xem trước.

Từ thư mục solution, dùng PowerShell với Visual Studio 2022 Community theo đường dẫn trong `Tests\Run.ps1`. Lệnh thứ hai yêu cầu SQL Server LocalDB và đúng script đã cung cấp. Bộ kiểm thử tạo một database `FruitXmlTest_` có hậu tố ngẫu nhiên, nạp phần tạo bảng và dữ liệu ở đó rồi dọn database thử. Chỉ dùng script đã kiểm tra. Mã kiểm thử không biên dịch vào ứng dụng.

```powershell
.\Tests\Run.ps1
.\Tests\Run.ps1 -WithDatabase -SqlFile 'D:\SQL Server\QuanLyBanHang.sql'
```

## Khắc phục nhanh

| Hiện tượng | Cách xử lý |
| --- | --- |
| Không kết nối SQL | Kiểm tra dịch vụ, tên máy, quyền đăng nhập và database trong cấu hình đang chạy. Sau khi cấu hình trên máy đích, build lại để cập nhật .exe.config. Không chia sẻ mật khẩu trong ảnh lỗi. |
| Không thấy schema hoặc mẫu | Rebuild và kiểm tra hai thư mục Schemas và Templates cạnh EXE. |
| XML đúng cú pháp nhưng XSD báo lỗi | Kiểm tra đúng gốc, thứ tự trường, dấu chấm thập phân, giới hạn độ dài và mã trùng. |
| XSD đạt nhưng không nhập được | Kiểm tra giá bán so với giá nhập, danh mục/NCC đã có, tên duy nhất, số điện thoại và email. SQL UNIQUE chỉ cho một email NULL trong mỗi bảng. |
| Không thấy doanh thu | Chọn kỳ có đơn, chẳng hạn tháng 12/2024 trong dữ liệu của script. Kiểm tra trạng thái hủy. |
| Không xem trước HTML trên máy đích | Lưu HTML và mở bằng trình duyệt mặc định. Khung xem trước dùng WebBrowser của WinForms. |

Xem thêm [Hướng dẫn bảo vệ](HUONG_DAN_BAO_VE.md) và [Báo cáo nâng cấp, kiểm thử](BAO_CAO_NANG_CAP.md).
