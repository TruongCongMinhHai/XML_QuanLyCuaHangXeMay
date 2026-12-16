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
        <title>Danh sách Hóa Đơn Bán Xe</title>
        <style>
          body { font-family: 'Segoe UI', Arial, sans-serif; margin: 28px; color: #0f172a; background: #f8fafc; }
          .container { max-width: 1020px; margin: 0 auto; background: #fff; padding: 28px 32px; border-radius: 10px; box-shadow: 0 2px 12px rgba(15,23,42,.08); }
          .header { display: flex; justify-content: space-between; align-items: flex-start; border-bottom: 2px solid #2563eb; padding-bottom: 14px; margin-bottom: 20px; }
          h1 { margin: 0; font-size: 22px; color: #1e3a8a; text-transform: uppercase; }
          .sub { color: #64748b; font-size: 13px; margin-top: 4px; }
          .btn-print { background: #2563eb; color: #fff; border: none; padding: 8px 16px; border-radius: 6px; cursor: pointer; font-weight: 600; }
          table { width: 100%; border-collapse: collapse; margin-top: 12px; font-size: 14px; }
          th { background: #1e293b; color: #fff; padding: 10px 8px; text-align: left; }
          td { padding: 9px 8px; border-bottom: 1px solid #e2e8f0; }
          tr:nth-child(even) { background: #f8fafc; }
          .num { text-align: right; font-variant-numeric: tabular-nums; font-weight: 700; color: #dc2626; }
          .center { text-align: center; }
          .summary { margin-top: 16px; padding: 12px 16px; background: #f0fdf4; border-left: 4px solid #16a34a; font-weight: 700; font-size: 15px; }
          @media print { body { background: #fff; margin: 0; } .container { box-shadow: none; } .btn-print { display: none; } }
        </style>
      </head>
      <body>
        <div class="container">
          <div class="header">
            <div>
              <h1>Báo Cáo Danh Sách Hóa Đơn Bán Xe</h1>
              <div class="sub">
                Cửa hàng Xe máy Đà Nẵng — Xuất từ <strong>HoaDon.xml</strong> qua <strong>XSLT</strong>
                <xsl:if test="string-length($Keyword) &gt; 0">
                  | Từ khóa lọc: "<strong><xsl:value-of select="$Keyword"/></strong>"
                </xsl:if>
              </div>
            </div>
            <button class="btn-print" onclick="window.print()">In báo cáo</button>
          </div>

          <xsl:variable name="items" select="HoaDon[$kw = '' or contains(translate(MaHD, $upper, $lower), $kw) or contains(translate(MaKH, $upper, $lower), $kw) or contains(translate(MaNV, $upper, $lower), $kw) or contains(NgayLap, $kw)]"/>

          <table>
            <thead>
              <tr>
                <th class="center">STT</th>
                <th>Mã HĐ</th>
                <th>Mã NV</th>
                <th>Mã KH</th>
                <th class="center">Ngày lập</th>
                <th class="num">Tổng tiền (VNĐ)</th>
                <th>Ghi chú</th>
              </tr>
            </thead>
            <tbody>
              <xsl:for-each select="$items">
                <tr>
                  <td class="center"><xsl:value-of select="position()"/></td>
                  <td><strong><xsl:value-of select="MaHD"/></strong></td>
                  <td><xsl:value-of select="MaNV"/></td>
                  <td><xsl:value-of select="MaKH"/></td>
                  <td class="center"><xsl:value-of select="NgayLap"/></td>
                  <td class="num"><xsl:value-of select="format-number(TongTien, '#,##0')"/> ₫</td>
                  <td><xsl:value-of select="GhiChu"/></td>
                </tr>
              </xsl:for-each>
              <xsl:if test="count($items) = 0">
                <tr>
                  <td colspan="7" class="center">Không tìm thấy hóa đơn phù hợp.</td>
                </tr>
              </xsl:if>
            </tbody>
          </table>

          <div class="summary">
            Tổng số hóa đơn: <xsl:value-of select="count($items)"/> |
            Tổng doanh thu: <xsl:value-of select="format-number(sum($items/TongTien), '#,##0')"/> ₫
          </div>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
