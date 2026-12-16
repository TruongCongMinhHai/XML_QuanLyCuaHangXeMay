# CHƯƠNG 2 (TIẾP THEO) — 2.3. THIẾT KẾ VÀ CÀI ĐẶT CHƯƠNG TRÌNH

> **Ghi chú biên tập (dành cho nhóm khi ghép vào Word):**
> - Tài liệu này trình bày đầy đủ nội dung **Mục 2.3: Thiết kế và Cài đặt chương trình** của Chương 2 theo đúng chuẩn đồ án môn *Công nghệ XML* (Trường ĐH Sư phạm Kỹ thuật — ĐH Đà Nẵng).
> - Các đoạn đánh dấu `[CHÈN ẢNH CHỤP MÀN HÌNH ...]` đã được ghi rõ góc chụp và chú thích chuẩn **Hình 2.x** để nhóm chỉ cần chụp màn hình ứng dụng đang chạy rồi chèn vào Word và cập nhật *Danh mục hình ảnh* tự động.

---

## 2.3.1. Kiến trúc tổ chức thư mục Solution và ánh xạ dữ liệu

Ứng dụng **Quản lý Cửa hàng Xe máy** được xây dựng trên nền tảng **C# Windows Forms (.NET 10)** theo mô hình phân tầng rõ ràng nhằm tách biệt giữa tầng giao diện người dùng (UI), tầng xử lý nghiệp vụ & công nghệ XML, và tầng lưu trữ dữ liệu kép (**tệp XML cục bộ kết hợp đồng bộ 2 chiều với Microsoft SQL Server**).

### a) Sơ đồ kiến trúc tổng thể hệ thống

```mermaid
flowchart TB
    subgraph UI["Tầng Giao diện (Presentation Layer - WinForms .NET 10)"]
        Login["FrmDangNhap (Xác thực)"]
        Main["FrmMain (Điều hướng & Phân quyền)"]
        Controls["Controls: Dashboard | XeMay | HoaDon | KhachHang | NhanVien | TaiKhoan | TimKiemXslt"]
    end

    subgraph SVC["Tầng Dịch vụ & Xử lý XML (Service Layer)"]
        XmlData["XmlDataService<br/>(DOM / XPath CRUD, Sinh mã)"]
        XmlVal["XmlValidatorService<br/>(XmlSchemaSet Validate XSD)"]
        XsltSvc["XsltReportService<br/>(XslCompiledTransform -> HTML5)"]
        DbSync["DatabaseSyncService<br/>(SQL Server <-> XML, FK 3 tầng)"]
        RssSvc["RssFeedService<br/>(Tạo, Đọc & Kiểm chuẩn RSS 2.0)"]
    end

    subgraph DATA["Tầng Dữ liệu (Data Layer)"]
        XmlFiles["Data/Xml/*.xml<br/>(6 bảng UTF-8 + XeMayRss.xml)"]
        XsdFiles["Data/Xsd/*.xsd<br/>(6 lược đồ W3C XSD)"]
        XsltFiles["Data/Xslt/*.xslt<br/>(6 stylesheet HTML5/In ấn)"]
        SqlDb[("Microsoft SQL Server<br/>DB: QLCuaHangXeMay")]
        HtmlOut["Output/*_Report.html<br/>(Mở trên Trình duyệt Web)"]
    end

    Login --> XmlData
    Main --> Controls
    Controls --> XmlData
    Controls --> XmlVal
    Controls --> XsltSvc
    Controls --> DbSync
    Controls --> RssSvc

    XmlData <--> XmlFiles
    XmlVal --> XmlFiles
    XmlVal --> XsdFiles
    XsltSvc --> XmlFiles
    XsltSvc --> XsltFiles
    XsltSvc --> HtmlOut
    RssSvc <--> XmlFiles
    DbSync <--> XmlFiles
    DbSync --> XmlVal
    DbSync <--> SqlDb
```

### b) Cấu trúc thư mục mã nguồn Solution

```text
XML_QuanLyCuaHangXeMay/
├── Database/
│   └── QLCuaHangXeMay.sql              # Script khởi tạo DB SQL Server 6 bảng + dữ liệu mẫu
├── QLCuaHangXeMay.sln                  # Tệp Solution mở bằng Visual Studio 2022/2026
├── QLCuaHangXeMay/
│   ├── QLCuaHangXeMay.csproj           # Project WinForms .NET 10 + Microsoft.Data.SqlClient 6.1.8
│   ├── Program.cs                      # Điểm khởi chạy ứng dụng (luồng Đăng nhập <-> FrmMain)
│   ├── Data/
│   │   ├── Config/DbConfig.xml         # Lưu cấu hình kết nối SQL Server bằng định dạng XML
│   │   ├── Xml/                        # 6 tệp dữ liệu XML (UTF-8) + XeMayRss.xml (RSS 2.0)
│   │   ├── Xsd/                        # 6 lược đồ kiểm chuẩn XSD chuẩn W3C
│   │   ├── Xslt/                       # 6 stylesheet XSLT biến đổi sang HTML5
│   │   └── TestSample/                 # Bộ tệp XML cố tình sai kiểu/cấu trúc để demo bắt lỗi XSD
│   ├── Models/
│   │   ├── Entities.cs                 # 6 lớp thực thể + DbConfig + ValidationResultItem
│   │   └── AppSession.cs               # Lưu phiên đăng nhập và phân quyền (Admin / NhanVien)
│   ├── Services/
│   │   ├── XmlPaths.cs                 # Định nghĩa đường dẫn và thứ tự đồng bộ khóa ngoại 3 tầng
│   │   ├── XmlDataService.cs           # Xử lý DOM/XPath CRUD, tìm kiếm, sinh mã tự động
│   │   ├── XmlValidatorService.cs      # Kiểm tra hợp lệ XML đối chiếu XSD bằng XmlSchemaSet
│   │   ├── XsltReportService.cs        # Biến đổi XML + XSLT -> HTML5 mở trình duyệt
│   │   ├── DatabaseSyncService.cs      # Đồng bộ 2 chiều SQL Server <-> XML an toàn Transaction
│   │   ├── RssFeedService.cs           # Xuất, đọc và kiểm chuẩn bảng tin RSS 2.0 (RFC 822)
│   │   └── UiHelper.cs                 # Chuẩn hóa giao diện, bảng dữ liệu & sắp xếp thông minh
│   ├── Forms/
│   │   ├── FrmDangNhap.cs              # Màn hình đăng nhập đọc từ TaiKhoan.xml
│   │   └── FrmMain.cs                  # Giao diện chính toàn màn hình, sidebar phân quyền
│   └── Controls/                       # Các UserControl độc lập cho từng chức năng nghiệp vụ
└── README.md                           # Tài liệu hướng dẫn cài đặt, chạy và quy ước nhánh Git
```

### c) Bảng ánh xạ 6 bảng SQL Server ↔ 6 tệp XML / XSD / XSLT

| STT | Bảng SQL Server (`dbo`) | Tệp dữ liệu XML | Lược đồ XSD | Stylesheet XSLT | Khóa chính (PK) & Khóa ngoại (FK) | Quy tắc sinh mã / Ghi chú |
| :-: | :--- | :--- | :--- | :--- | :--- | :--- |
| 1 | `NhanVien` | `NhanVien.xml` | `NhanVien.xsd` | `NhanVien.xslt` | **PK:** `MaNV` | Tự sinh `NV001..`, lấp khoảng trống khi xóa |
| 2 | `KhachHang` | `KhachHang.xml` | `KhachHang.xsd` | `KhachHang.xslt` | **PK:** `MaKH` | Tự sinh `KH001..`, lấp khoảng trống khi xóa |
| 3 | `XeMay` | `XeMay.xml` | `XeMay.xsd` | `XeMay.xslt` | **PK:** `MaXe` | Tự sinh `XE001..`, lấp khoảng trống khi xóa |
| 4 | `TaiKhoan` | `TaiKhoan.xml` | `TaiKhoan.xsd` | `TaiKhoan.xslt` | **PK:** `TenDangNhap`<br/>**FK:** `MaNV → NhanVien` | Quan hệ 1–1 với Nhân viên; quyền `Admin`/`NhanVien` |
| 5 | `HoaDon` | `HoaDon.xml` | `HoaDon.xsd` | `HoaDon.xslt` | **PK:** `MaHD`<br/>**FK:** `MaNV`, `MaKH` | Tăng liên tục `HD001..` (`max+1`), không tái sử dụng mã cũ |
| 6 | `CTHoaDon` | `CTHoaDon.xml` | `CTHoaDon.xsd` | `CTHoaDon.xslt` | **PK ghép:** `(MaHD, MaXe)`<br/>**FK:** `MaHD`, `MaXe` | Liên kết Hóa đơn & Xe máy; tự động trừ/hoàn tồn kho |

---

## 2.3.2. Cấu trúc dữ liệu XML, lược đồ XSD và cơ chế kiểm tra hợp lệ

### a) Thiết kế cấu trúc tệp XML tiêu biểu

Toàn bộ 6 tệp dữ liệu XML đều sử dụng bảng mã **UTF-8 (không BOM)** nhằm hiển thị chính xác tiếng Việt có dấu trên cả WinForms, SQL Server và trình duyệt Web. Phần tử gốc thống nhất là `<NewDataSet>` (tương thích hoàn toàn với `XmlDocument`, `XPathDocument`, `XslCompiledTransform` và `DataSet`).

**Trích đoạn tệp `Data/Xml/XeMay.xml`:**

```xml
<?xml version="1.0" encoding="utf-8"?>
<NewDataSet>
  <XeMay>
    <MaXe>XE001</MaXe>
    <TenXe>Honda Vision 2025 Tiêu Chuẩn</TenXe>
    <HangSX>Honda</HangSX>
    <LoaiXe>Xe tay ga</LoaiXe>
    <MauSac>Trắng đen</MauSac>
    <DungTichCC>110</DungTichCC>
    <NamSX>2025</NamSX>
    <SoLuongTon>12</SoLuongTon>
    <GiaBan>32500000</GiaBan>
    <MoTa>Tiết kiệm nhiên liệu, khóa thông minh SmartKey, cốp rộng.</MoTa>
  </XeMay>
</NewDataSet>
```

**Trích đoạn tệp `Data/Xml/HoaDon.xml` và `Data/Xml/CTHoaDon.xml`:**

```xml
<!-- HoaDon.xml: trường NgayLap tuân thủ chuẩn ISO yyyy-MM-dd (xs:date) -->
<HoaDon>
  <MaHD>HD003</MaHD>
  <MaNV>NV003</MaNV>
  <MaKH>KH003</MaKH>
  <NgayLap>2026-12-10</NgayLap>
  <TongTien>72900000</TongTien>
  <GhiChu>Mua 2 xe cho gia đình (1 Exciter + 1 Wave Alpha)</GhiChu>
</HoaDon>

<!-- CTHoaDon.xml: 2 dòng chi tiết tương ứng với hóa đơn HD003 -->
<CTHoaDon>
  <MaHD>HD003</MaHD>
  <MaXe>XE005</MaXe>
  <SoLuong>1</SoLuong>
  <DonGia>54000000</DonGia>
  <ThanhTien>54000000</ThanhTien>
</CTHoaDon>
<CTHoaDon>
  <MaHD>HD003</MaHD>
  <MaXe>XE004</MaXe>
  <SoLuong>1</SoLuong>
  <DonGia>18900000</DonGia>
  <ThanhTien>18900000</ThanhTien>
</CTHoaDon>
```

### b) Thiết kế lược đồ XSD chuẩn W3C

Nhóm lựa chọn **XML Schema Definition (XSD)** thay vì DTD do XSD được viết bằng chính cú pháp XML, hỗ trợ phong phú các kiểu dữ liệu cơ bản (`xs:string`, `xs:int`, `xs:decimal`, `xs:date`), biểu thức chính quy (`xs:pattern`), miền giá trị (`xs:minInclusive`, `xs:maxInclusive`, `xs:minExclusive`), tập liệt kê (`xs:enumeration`) và ràng buộc khóa chính duy nhất (`xs:key`).

**Trích đoạn lược đồ `Data/Xsd/XeMay.xsd`:**

```xml
<?xml version="1.0" encoding="utf-8"?>
<xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" elementFormDefault="qualified">
  <xs:element name="NewDataSet">
    <xs:complexType>
      <xs:sequence>
        <xs:element name="XeMay" minOccurs="0" maxOccurs="unbounded">
          <xs:complexType>
            <xs:sequence>
              <xs:element name="MaXe">
                <xs:simpleType>
                  <xs:restriction base="xs:string">
                    <xs:pattern value="XE[0-9]{3,}"/>
                  </xs:restriction>
                </xs:simpleType>
              </xs:element>
              <xs:element name="TenXe">
                <xs:simpleType>
                  <xs:restriction base="xs:string">
                    <xs:minLength value="2"/>
                    <xs:maxLength value="150"/>
                  </xs:restriction>
                </xs:simpleType>
              </xs:element>
              <xs:element name="HangSX" type="xs:string"/>
              <xs:element name="LoaiXe" type="xs:string"/>
              <xs:element name="MauSac" type="xs:string"/>
              <xs:element name="DungTichCC">
                <xs:simpleType>
                  <xs:restriction base="xs:int">
                    <xs:minInclusive value="0"/>
                    <xs:maxInclusive value="2500"/>
                  </xs:restriction>
                </xs:simpleType>
              </xs:element>
              <xs:element name="NamSX">
                <xs:simpleType>
                  <xs:restriction base="xs:int">
                    <xs:minInclusive value="2000"/>
                    <xs:maxInclusive value="2026"/>
                  </xs:restriction>
                </xs:simpleType>
              </xs:element>
              <xs:element name="SoLuongTon">
                <xs:simpleType>
                  <xs:restriction base="xs:int">
                    <xs:minInclusive value="0"/>
                  </xs:restriction>
                </xs:simpleType>
              </xs:element>
              <xs:element name="GiaBan">
                <xs:simpleType>
                  <xs:restriction base="xs:decimal">
                    <xs:minExclusive value="0"/>
                  </xs:restriction>
                </xs:simpleType>
              </xs:element>
              <xs:element name="MoTa" type="xs:string" minOccurs="0"/>
            </xs:sequence>
          </xs:complexType>
        </xs:element>
      </xs:sequence>
    </xs:complexType>
    <!-- Ràng buộc khóa chính MaXe không được trùng lặp -->
    <xs:key name="PK_XeMay">
      <xs:selector xpath="XeMay"/>
      <xs:field xpath="MaXe"/>
    </xs:key>
  </xs:element>
</xs:schema>
```

Đối với bảng chi tiết hóa đơn (`Data/Xsd/CTHoaDon.xsd`), nhóm thiết lập **khóa chính tổng hợp 2 trường** giúp ngăn chặn việc ghi trùng cùng một mã xe trên cùng một hóa đơn:

```xml
<xs:key name="PK_CTHoaDon">
  <xs:selector xpath="CTHoaDon"/>
  <xs:field xpath="MaHD"/>
  <xs:field xpath="MaXe"/>
</xs:key>
```

### c) Cơ chế kiểm tra hợp lệ bằng `XmlSchemaSet`

Lớp `XmlValidatorService` sử dụng `XmlSchemaSet` kết hợp `XmlReader` với chế độ `ValidationType.Schema`. Khi đọc tuần tự tài liệu XML, mọi vi phạm về cấu trúc, thứ tự thẻ, kiểu dữ liệu hoặc khóa chính đều kích hoạt sự kiện `ValidationEventHandler`, ghi nhận chính xác **Tên tệp, Số dòng (`LineNumber`), Vị trí cột (`LinePosition`) và Nội dung lỗi**:

```csharp
var schemas = new XmlSchemaSet();
schemas.Add(null, xsdPath);
schemas.Compile();

var settings = new XmlReaderSettings
{
    ValidationType = ValidationType.Schema,
    Schemas = schemas,
    ValidationFlags = XmlSchemaValidationFlags.ReportValidationWarnings
};

settings.ValidationEventHandler += (_, e) =>
{
    result.IsValid = false;
    string severity = e.Severity == XmlSeverityType.Warning ? "Cảnh báo" : "Lỗi XSD";
    int line = e.Exception?.LineNumber ?? 0;
    int col = e.Exception?.LinePosition ?? 0;
    result.Errors.Add($"[{severity}] Tệp {xmlFileName} (Dòng {line}, Cột {col}): {e.Message}");
};

using var reader = XmlReader.Create(xmlPath, settings);
while (reader.Read()) { }
```

Nhằm minh chứng khả năng phát hiện lỗi thực tế, nhóm xây dựng sẵn 2 tệp kiểm thử trong `Data/TestSample/`:

| Tệp kiểm thử | Lỗi cố tình cài đặt | Kết quả hệ thống phát hiện |
| :--- | :--- | :--- |
| `XeMay_Error_DataType.xml` | `<MaXe>SAI01</MaXe>`, `<SoLuongTon>-5</SoLuongTon>`, `<GiaBan>abc</GiaBan>` | Báo chính xác 4 lỗi tại **Dòng 5 Cột 18** (sai pattern `MaXe`), **Dòng 12 Cột 21** (vi phạm `minInclusive`), **Dòng 13 Cột 18** (sai kiểu `decimal`) và **Dòng 4 Cột 4** (vi phạm `PK_XeMay`). |
| `XeMay_Error_Structure.xml` | Thiếu thẻ bắt buộc `<TenXe>` và đảo thứ tự `<LoaiXe>` trước `<HangSX>` | Báo chính xác lỗi tại **Dòng 6 Cột 6**: phần tử con không hợp lệ `LoaiXe`, yêu cầu thẻ `TenXe` theo đúng `xs:sequence`. |

---

## 2.3.3. Cơ chế xử lý CRUD bằng DOM (`XmlDocument`) và truy vấn XPath

Với quy mô dữ liệu cửa hàng xe máy vừa phải và nhu cầu hỗ trợ đầy đủ **Thêm – Sửa – Xóa – Tìm kiếm hai chiều**, nhóm sử dụng **DOM (`XmlDocument`)** trong lớp `XmlDataService` để thao tác nút linh hoạt, kết hợp `XmlWriter` cấu hình `Indent = true` và `UTF8Encoding(false)` để lưu tệp đẹp, không lỗi font.

### a) Truy vấn XPath an toàn và tìm kiếm tiếng Việt không phân biệt hoa/thường

Để phòng tránh lỗi cú pháp khi từ khóa chứa ký tự đặc biệt (dấu nháy đơn `'` hoặc nháy kép `"`, hay còn gọi là *XPath Injection*), mọi chuỗi tham số truyền vào XPath đều đi qua hàm `EscapeXPathLiteral`:

```csharp
public static string EscapeXPathLiteral(string value)
{
    if (!value.Contains('\'')) return $"'{value}'";
    if (!value.Contains('"'))  return $"\"{value}\"";
    var parts = value.Split('\'');
    return "concat('" + string.Join("', \"'\", '", parts) + "')";
}
```

Vì XPath 1.0 không có sẵn hàm `lower-case()` cho chữ Unicode tiếng Việt, nhóm sử dụng hàm `translate()` ánh xạ trọn bộ **67 cặp ký tự HOA/thường tiếng Việt có dấu** (kèm `A–Z`/`a–z`):

```csharp
string lit = XmlDataService.EscapeXPathLiteral(kw.ToLower(new CultureInfo("vi-VN")));
string trans = $"translate(., '{ViUpper}', '{ViLower}')";
string xpath = $"/NewDataSet/{table}[contains({trans}, {lit})]";
```

Ví dụ khi người dùng nhập từ khóa `"đặng"` trên bảng `KhachHang.xml`, biểu thức XPath tự động đối chiếu chính xác bản ghi `"Đặng Quang Huy"`.

### b) Hai cơ chế sinh mã tự động theo đúng nghiệp vụ

- **Danh mục (`XeMay`, `NhanVien`, `KhachHang`) — Cơ chế lấp khoảng trống (`GenerateNextId`):** Khóa cố định ô mã (`ReadOnly = true`). Hệ thống duyệt các mã hiện có vào tập `HashSet<int>` và tìm số nguyên dương nhỏ nhất ≥ 1 chưa sử dụng (ví dụ xóa `XE008` chưa có giao dịch thì lần thêm tiếp theo tự sinh lại `XE008`, đồng thời `InsertRecord` chèn nút `<XeMay>` vào đúng vị trí tăng dần trong cây XML).
- **Chứng từ Hóa đơn (`HoaDon`) — Cơ chế tăng liên tục (`GenerateSequentialId`):** Luôn lấy `max + 1` (`HD001`, `HD002`, `HD003`...), **không tái sử dụng mã hóa đơn đã xóa** nhằm đảm bảo tính truy vết sổ sách kế toán.

### c) Nghiệp vụ lập Hóa đơn và tự động trừ/hoàn tồn kho XML

Trong phương thức `CreateHoaDonWithDetails(HoaDon hd, List<CTHoaDon> details)`:
1. Kiểm tra lại số lượng tồn thực tế từ `XeMay.xml` ngay trước khi lưu để đảm bảo không bao giờ âm kho.
2. Ghi phần tử `<HoaDon>` mới vào `HoaDon.xml`.
3. Ghi từng phần tử `<CTHoaDon>` vào `CTHoaDon.xml`, đồng thời cập nhật giảm `SoLuongTon` tương ứng trong `XeMay.xml`.
4. Ngược lại, khi Admin hủy/xóa hóa đơn (`DeleteHoaDonWithDetails`), hệ thống tự động cộng hoàn trả số lượng xe về `XeMay.xml` rồi mới xóa chi tiết và hóa đơn.

---

## 2.3.4. Biến đổi XSLT 1.0 sang HTML5 hiển thị và in ấn trên trình duyệt

Lớp `XsltReportService` sử dụng `XslCompiledTransform` để kết hợp dữ liệu XML nguồn với tệp `.xslt` tương ứng, truyền tham số lọc `$Keyword` qua `XsltArgumentList`, xuất ra tệp `.html` (UTF-8) tại thư mục `Output/` và mở trực tiếp bằng trình duyệt mặc định:

```csharp
public string TransformToHtml(string tableName, string keyword = "")
{
    string xmlPath = XmlPaths.GetXmlPath(tableName);
    string xsltPath = XmlPaths.GetXsltPath(tableName);
    string outPath = Path.Combine(XmlPaths.OutputDir, $"{tableName}_Report.html");

    var xslt = new XslCompiledTransform();
    xslt.Load(xsltPath);

    var args = new XsltArgumentList();
    args.AddParam("Keyword", "", keyword ?? string.Empty);

    var xpathDoc = new XPathDocument(xmlPath);
    using var fs = new FileStream(outPath, FileMode.Create, FileAccess.Write, FileShare.Read);
    xslt.Transform(xpathDoc, args, fs);

    return outPath;
}
```

Các tệp XSLT (`XeMay.xslt`, `HoaDon.xslt`, `CTHoaDon.xslt`, `KhachHang.xslt`, `NhanVien.xslt`, `TaiKhoan.xslt`) đều ứng dụng đầy đủ kỹ thuật XSLT chuẩn:
- Nhận tham số `<xsl:param name="Keyword" select="''"/>` và lọc linh hoạt bằng `contains(translate(...))` hỗ trợ tiếng Việt có dấu.
- Định dạng tiền tệ VNĐ bằng hàm `format-number(GiaBan, '#,##0')`.
- Tự động tổng hợp số liệu báo cáo bằng hàm XPath `count($items)` và `sum($items/ThanhTien)` / `sum($items/SoLuongTon)`.
- Tích hợp CSS `@media print` và nút **In báo cáo (`window.print()`)** giúp in trực tiếp ra giấy hoặc xuất PDF sạch sẽ.

**Trích đoạn stylesheet tiêu biểu `Data/Xslt/XeMay.xslt`:**

```xml
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  <xsl:param name="Keyword" select="''"/>
  <xsl:variable name="lower" select="'abcdefghijklmnopqrstuvwxyzàáảãạ...ỳýỷỹỵ'"/>
  <xsl:variable name="upper" select="'ABCDEFGHIJKLMNOPQRSTUVWXYZÀÁẢÃẠ...ỲÝỶỸỴ'"/>
  <xsl:variable name="kw" select="translate($Keyword, $upper, $lower)"/>

  <xsl:template match="/NewDataSet">
    <xsl:variable name="items" select="XeMay[$kw = ''
      or contains(translate(MaXe, $upper, $lower), $kw)
      or contains(translate(TenXe, $upper, $lower), $kw)
      or contains(translate(HangSX, $upper, $lower), $kw)
      or contains(translate(LoaiXe, $upper, $lower), $kw)]"/>

    <!-- Duyệt từng bản ghi và định dạng tiền tệ VNĐ -->
    <xsl:for-each select="$items">
      <tr>
        <td><xsl:value-of select="position()"/></td>
        <td><xsl:value-of select="MaXe"/></td>
        <td><xsl:value-of select="TenXe"/></td>
        <td><xsl:value-of select="format-number(GiaBan, '#,##0')"/> ₫</td>
      </tr>
    </xsl:for-each>

    <!-- Tổng hợp số liệu tự động bằng count() và sum() -->
    <div class="summary">
      Tổng số mẫu xe hiển thị: <xsl:value-of select="count($items)"/> mẫu |
      Tổng số lượng tồn kho: <xsl:value-of select="sum($items/SoLuongTon)"/> chiếc
    </div>
  </xsl:template>
</xsl:stylesheet>
```

---

## 2.3.5. Thuật toán đồng bộ dữ liệu hai chiều SQL Server ↔ XML

Cấu hình kết nối SQL Server được lưu trữ ngay dưới dạng tệp XML tại `Data/Config/DbConfig.xml` (hỗ trợ cả Windows Authentication và SQL Authentication), giúp người dùng thay đổi tên Server trực tiếp trên giao diện mà không cần biên dịch lại mã nguồn.

### a) Phân cấp khóa ngoại 3 tầng khi đồng bộ

Do cơ sở dữ liệu gồm 6 bảng có ràng buộc khóa ngoại chéo nhau, lớp `DatabaseSyncService` quy định chặt chẽ thứ tự đồng bộ theo **phân cấp 3 tầng** (khai báo tại `XmlPaths.cs`):

| Tầng | Chiều xóa cũ (Ngược khóa ngoại) | Chiều nạp mới (Xuôi khóa ngoại) | Lý do ràng buộc |
| :-: | :--- | :--- | :--- |
| **Tầng 1 (Cha độc lập)** | *(Xóa cuối cùng)* `XeMay`, `KhachHang`, `NhanVien` | **Nạp trước:** `NhanVien`, `KhachHang`, `XeMay` | Không phụ thuộc khóa ngoại bảng nào |
| **Tầng 2 (Trung gian)** | *(Xóa thứ hai)* `HoaDon`, `TaiKhoan` | **Nạp kế tiếp:** `TaiKhoan`, `HoaDon` | Phụ thuộc `NhanVien` và `KhachHang` |
| **Tầng 3 (Chi tiết)** | **Xóa đầu tiên:** `CTHoaDon` | *(Nạp cuối cùng)* `CTHoaDon` | Phụ thuộc `HoaDon` và `XeMay` |

### b) Cơ chế bảo vệ hai lớp cho chiều XML → SQL Server (`SyncAllXmlToSqlStrict`)

1. **Lớp bảo vệ 1 — Kiểm tra XSD bắt buộc trước khi mở giao dịch:** Gọi `_validator.ValidateAllWithReport()`. Nếu bất kỳ tệp nào trong 6 tệp XML vi phạm XSD, hệ thống **dừng ngay lập tức** và báo chi tiết tên tệp + dòng/cột lỗi, tuyệt đối không đẩy dữ liệu bẩn vào SQL Server.
2. **Lớp bảo vệ 2 — Transaction & Rollback an toàn + Parameterized Query:** Toàn bộ quá trình xóa ngược và nạp xuôi 6 bảng (sử dụng `@Parameter` chống SQL Injection) được bọc trong một `SqlTransaction`. Nếu phát sinh bất kỳ lỗi nào giữa chừng (ví dụ lỗi khóa ngoại khi `CTHoaDon.xml` tham chiếu `MaXe` không tồn tại), khối `catch` gọi **`tx.Rollback()`**, khôi phục nguyên vẹn 100% dữ liệu cũ trên SQL Server.

**Trích đoạn xử lý giao dịch trong `DatabaseSyncService.cs`:**

```csharp
var (allValid, validationResults, errorReport) = _validator.ValidateAllWithReport();
if (!allValid)
    throw new InvalidOperationException("ĐÃ CHẶN ĐỒNG BỘ XML → SQL SERVER DO VI PHẠM XSD!\n" + errorReport);

using var conn = new SqlConnection(cfg.BuildConnectionString());
conn.Open();
using SqlTransaction tx = conn.BeginTransaction();
try
{
    foreach (string tbl in XmlPaths.SyncDeleteOrder) // CTHoaDon -> HoaDon -> TaiKhoan -> XeMay -> KhachHang -> NhanVien
    {
        using var delCmd = new SqlCommand($"DELETE FROM dbo.{tbl}", conn, tx);
        delCmd.ExecuteNonQuery();
    }

    // Nạp xuôi 3 tầng: Tầng 1 (Cha) -> Tầng 2 (Trung gian) -> Tầng 3 (Chi tiết)
    InsertNhanVien(conn, tx);  InsertKhachHang(conn, tx);  InsertXeMay(conn, tx);
    InsertTaiKhoan(conn, tx);  InsertHoaDon(conn, tx);     InsertCTHoaDon(conn, tx);

    tx.Commit();
}
catch (Exception ex)
{
    tx.Rollback(); // Khôi phục nguyên vẹn dữ liệu cũ trên SQL Server
    throw new InvalidOperationException("ĐỒNG BỘ THẤT BẠI — Đã tự động ROLLBACK!\n" + ex.Message, ex);
}
```

### c) Chiều SQL Server → XML (`ExportAllFromSqlToXmlWithVerify`)

Truy vấn toàn bộ 6 bảng từ SQL Server, chuẩn hóa định dạng ngày (`yyyy-MM-dd`) và số thập phân, xuất ra 6 tệp XML chuẩn UTF-8 rồi **tự động kiểm chứng lại 6/6 tệp bằng `XmlValidatorService`** ngay sau khi xuất.

---

## 2.3.6. Ứng dụng bảng tin RSS 2.0 XML (`RssFeedService`)

Nhằm mở rộng ứng dụng trao đổi thông tin theo đặc tả mở của XML, nhóm xây dựng module **RSS 2.0 XML** tự động xuất danh mục xe máy đang kinh doanh ra tệp `Data/Xml/XeMayRss.xml`, đồng thời tích hợp trình đọc và bộ kiểm chuẩn RSS 2.0 ngay trên WinForms:

- **Cấu trúc chuẩn RSS 2.0:**
  - Thẻ gốc `<rss version="2.0">` chứa thẻ `<channel>` với đầy đủ metadata kênh (`<title>`, `<link>`, `<description>`, `<language>vi-vn</language>`, `<copyright>`, `<lastBuildDate>`, `<generator>`, `<ttl>`).
  - Mỗi dòng xe là một phần tử `<item>` gồm `<title>`, `<link>`, `<guid isPermaLink="false">`, `<category>`, `<pubDate>` (định dạng **RFC 822 GMT**, ví dụ `Wed, 16 Dec 2026 12:25:00 GMT`) và `<description>` mô tả chi tiết thông số, giá bán VNĐ và tồn kho.
- **Bộ kiểm chuẩn tự động (`ValidateRss2Structure`):** Xác minh sự tồn tại của thuộc tính `version="2.0"`, các thẻ bắt buộc trong `<channel>` và từng `<item>`, đồng thời kiểm tra chuẩn thời gian **RFC 822** bằng `DateTimeOffset.TryParseExact`.
- **Trình đọc trực quan:** Hỗ trợ lọc bảng tin theo hãng xe, tìm kiếm nhanh, bấm vào từng bản tin để đọc chi tiết và mở đọc tệp RSS `.xml` bất kỳ từ bên ngoài.

**Trích đoạn tệp `Data/Xml/XeMayRss.xml`:**

```xml
<?xml version="1.0" encoding="utf-8"?>
<rss version="2.0">
  <channel>
    <title>Cửa Hàng Xe Máy Đà Nẵng - Bảng Tin Xe Mới &amp; Nổi Bật</title>
    <link>https://xemaydanang.vn/rss/xemay.xml</link>
    <description>Bảng tin cập nhật tự động danh mục xe máy đang kinh doanh...</description>
    <language>vi-vn</language>
    <lastBuildDate>Wed, 16 Dec 2026 12:25:00 GMT</lastBuildDate>
    <item>
      <title>[XE001] Honda Vision 2025 Tiêu Chuẩn (2025) - 32.500.000 ₫</title>
      <link>https://xemaydanang.vn/xe/xe001</link>
      <guid isPermaLink="false">xemay-XE001</guid>
      <category>Honda / Xe tay ga</category>
      <pubDate>Wed, 16 Dec 2026 12:25:00 GMT</pubDate>
      <description>Hãng sản xuất: Honda | Phân loại: Xe tay ga | Động cơ: 110 cc | Giá bán: 32.500.000 ₫ | Tồn kho: Còn 12 chiếc.</description>
    </item>
  </channel>
</rss>
```

---

## 2.3.7. Giao diện chương trình thực tế

*(Ghi chú đánh số hình: Mục 2.2 đã có 5 sơ đồ phân tích thiết kế `Hình 2.1` → `Hình 2.5` và Sơ đồ kiến trúc mục 2.3.1 là `Hình 2.6`; do đó ảnh chụp giao diện thực tế nối tiếp từ **`Hình 2.7`**. Khi ghép vào Word, Tín sử dụng chức năng Insert Caption để tự động đánh số thống nhất toàn chương.)*

1. **Màn hình Đăng nhập (`FrmDangNhap`)**
   - `[CHÈN ẢNH CHỤP MÀN HÌNH ĐĂNG NHẬP]`
   - *Hình 2.7: Giao diện đăng nhập xác thực trực tiếp trên `TaiKhoan.xml` và phân quyền người dùng.*

2. **Màn hình Tổng quan (`UcDashboard`)**
   - `[CHÈN ẢNH CHỤP MÀN HÌNH DASHBOARD TOÀN MÀN HÌNH]`
   - *Hình 2.8: Giao diện chính `FrmMain` và Dashboard thống kê mẫu xe, tồn kho, hóa đơn, doanh thu và trạng thái hợp lệ 6/6 XSD.*

3. **Màn hình Quản lý Xe máy (`UcQuanLyXeMay`)**
   - `[CHÈN ẢNH CHỤP MÀN HÌNH QUẢN LÝ XE MÁY]`
   - *Hình 2.9: Giao diện Quản lý Xe máy (mã tự sinh khóa cố định, ràng buộc năm sản xuất & dung tích, lọc hãng, xuất Web XSLT).*

4. **Màn hình Quản lý Khách hàng (`UcQuanLyKhachHang`)**
   - `[CHÈN ẢNH CHỤP MÀN HÌNH QUẢN LÝ KHÁCH HÀNG]`
   - *Hình 2.10: Giao diện Quản lý Khách hàng với kiểm tra định dạng & chống trùng CCCD/SĐT.*

5. **Màn hình Quản lý Nhân viên & Tài khoản phân quyền (`UcQuanLyNhanVien`, `UcQuanLyTaiKhoan`)**
   - `[CHÈN ẢNH CHỤP MÀN HÌNH QUẢN LÝ NHÂN VIÊN]`
   - *Hình 2.11: Giao diện Quản lý Nhân viên (chỉ hiển thị với quyền Admin).*
   - `[CHÈN ẢNH CHỤP MÀN HÌNH QUẢN LÝ TÀI KHOẢN]`
   - *Hình 2.12: Giao diện Quản lý Tài khoản phân quyền Admin/Nhân viên (quan hệ 1–1, ẩn mật khẩu).*

6. **Màn hình Quản lý Hóa đơn bán xe (`UcQuanLyHoaDon`)**
   - `[CHÈN ẢNH CHỤP MÀN HÌNH QUẢN LÝ HÓA ĐƠN BÁN XE]`
   - *Hình 2.13: Giao diện Lập Hóa đơn nhiều dòng xe, tự động tính tổng tiền, trừ/hoàn tồn kho và xem chi tiết hóa đơn.*

7. **Màn hình Tra cứu XPath & Biến đổi XSLT (`UcTimKiemXslt` — Tab 1)**
   - `[CHÈN ẢNH CHỤP TAB 1 TRA CỨU XPATH + CÂY XML GỐC]`
   - *Hình 2.14: Giao diện tra cứu bằng biểu thức XPath tiếng Việt kèm đối chiếu mã nguồn XML gốc.*
   - `[CHÈN ẢNH CHỤP TRANG HTML5 BÁO CÁO XE MÁY / HÓA ĐƠN MỞ TRÊN TRÌNH DUYỆT]`
   - *Hình 2.15: Kết quả biến đổi XML + XSLT sang trang web HTML5 có định dạng tiền tệ VNĐ và hỗ trợ in ấn.*

8. **Màn hình Kiểm tra hợp lệ XSD (`UcTimKiemXslt` — Tab 2)**
   - `[CHÈN ẢNH CHỤP TAB 2: 6/6 BẢNG PASS VÀ ẢNH DEMO BẮT LỖI DÒNG/CỘT FILE XeMay_Error_DataType.xml]`
   - *Hình 2.16: Kết quả kiểm tra hợp lệ XSD (6/6 bảng chuẩn PASS và minh họa bắt lỗi dòng/cột với tệp XML lỗi).*

9. **Màn hình Đồng bộ hai chiều SQL Server ↔ XML (`UcTimKiemXslt` — Tab 3)**
   - `[CHÈN ẢNH CHỤP TAB 3 ĐỒNG BỘ SQL SERVER <-> XML KÈM NHẬT KÝ THÀNH CÔNG]`
   - *Hình 2.17: Giao diện cấu hình `DbConfig.xml` và đồng bộ 2 chiều SQL Server ↔ XML theo phân cấp khóa ngoại 3 tầng.*

10. **Màn hình Ứng dụng RSS 2.0 XML (`UcTimKiemXslt` — Tab 4)**
    - `[CHÈN ẢNH CHỤP TAB 4 TRÌNH ĐỌC BẢNG TIN RSS 2.0 + MÃ NGUỒN XeMayRss.xml]`
    - *Hình 2.18: Giao diện xuất, kiểm chuẩn và đọc bảng tin RSS 2.0 XML danh mục xe máy.*

11. **Các màn hình nâng cao bổ sung (Tín cập nhật sau khi hoàn thiện PR #3 & PR #4)**
    - `[CHÈN ẢNH CHỤP FORM ĐỔI MẬT KHẨU & MẪU IN HÓA ĐƠN XSLT CHUẨN A4]` — *Hình 2.19*
    - `[CHÈN ẢNH CHỤP MÀN HÌNH THỐNG KÊ DOANH THU & TỒN KHO]` — *Hình 2.20*
