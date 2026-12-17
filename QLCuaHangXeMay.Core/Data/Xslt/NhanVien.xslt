<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  <xsl:param name="Keyword" select="''"/>
  <xsl:variable name="lower" select="'abcdefghijklmnopqrstuvwxyzàáảãạăằắẳẵặâầấẩẫậđèéẻẽẹêềếểễệìíỉĩịòóỏõọôồốổỗộơờớởỡợùúủũụưừứửữựỳýỷỹỵ'"/>
  <xsl:variable name="upper" select="'ABCDEFGHIJKLMNOPQRSTUVWXYZÀÁẢÃẠĂẰẮẲẴẶÂẦẤẨẪẬĐÈÉẺẼẸÊỀẾỂỄỆÌÍỈĨỊÒÓỎÕỌÔỒỐỔỖỘƠỜỚỞỠỢÙÚỦŨỤƯỪỨỬỮỰỲÝỶỸỴ'"/>
  <xsl:variable name="kw" select="translate($Keyword, $upper, $lower)"/>

  <xsl:template match="/NewDataSet">
    <html lang="vi">
      <head>
        <meta charset="utf-8"/>
        <title>Danh sách Nhân Viên</title>
        <style>
          body { font-family: 'Segoe UI', Arial, sans-serif; margin: 28px; color: #0f172a; background: #f8fafc; }
          .container { max-width: 980px; margin: 0 auto; background: #fff; padding: 28px 32px; border-radius: 10px; box-shadow: 0 2px 12px rgba(15,23,42,.08); }
          .header { display: flex; justify-content: space-between; border-bottom: 2px solid #2563eb; padding-bottom: 14px; margin-bottom: 20px; }
          h1 { margin: 0; font-size: 22px; color: #1e3a8a; text-transform: uppercase; }
          .sub { color: #64748b; font-size: 13px; margin-top: 4px; }
          .btn-print { background: #2563eb; color: #fff; border: none; padding: 8px 16px; border-radius: 6px; cursor: pointer; font-weight: 600; }
          table { width: 100%; border-collapse: collapse; font-size: 14px; }
          th { background: #1e293b; color: #fff; padding: 10px 8px; text-align: left; }
          td { padding: 9px 8px; border-bottom: 1px solid #e2e8f0; }
          tr:nth-child(even) { background: #f8fafc; }
          .center { text-align: center; }
          .summary { margin-top: 16px; padding: 12px 16px; background: #eff6ff; border-left: 4px solid #2563eb; font-weight: 600; }
          @media print { .btn-print { display: none; } }
        </style>
      </head>
      <body>
        <div class="container">
          <div class="header">
            <div>
              <h1>Danh Sách Nhân Viên Cửa Hàng</h1>
              <div class="sub">Xuất từ <strong>NhanVien.xml</strong> qua <strong>XSLT</strong></div>
            </div>
            <button class="btn-print" onclick="window.print()">In danh sách</button>
          </div>
          <xsl:variable name="items" select="NhanVien[$kw = '' or contains(translate(MaNV, $upper, $lower), $kw) or contains(translate(HoTen, $upper, $lower), $kw) or contains(SDT, $kw)]"/>
          <table>
            <thead>
              <tr>
                <th class="center">STT</th>
                <th>Mã NV</th>
                <th>Họ và tên</th>
                <th>Chức vụ</th>
                <th>Số điện thoại</th>
                <th>Email</th>
                <th>Địa chỉ</th>
              </tr>
            </thead>
            <tbody>
              <xsl:for-each select="$items">
                <tr>
                  <td class="center"><xsl:value-of select="position()"/></td>
                  <td><strong><xsl:value-of select="MaNV"/></strong></td>
                  <td><xsl:value-of select="HoTen"/></td>
                  <td><xsl:value-of select="ChucVu"/></td>
                  <td><xsl:value-of select="SDT"/></td>
                  <td><xsl:value-of select="Email"/></td>
                  <td><xsl:value-of select="DiaChi"/></td>
                </tr>
              </xsl:for-each>
            </tbody>
          </table>
          <div class="summary">Tổng số nhân viên: <xsl:value-of select="count($items)"/></div>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
