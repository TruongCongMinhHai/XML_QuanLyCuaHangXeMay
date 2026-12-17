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
        <title>Chi Tiết Hóa Đơn Bán Xe</title>
        <style>
          body { font-family: 'Segoe UI', Arial, sans-serif; margin: 28px; color: #0f172a; background: #f8fafc; }
          .container { max-width: 920px; margin: 0 auto; background: #fff; padding: 28px 32px; border-radius: 10px; box-shadow: 0 2px 12px rgba(15,23,42,.08); }
          .header { display: flex; justify-content: space-between; align-items: flex-start; border-bottom: 2px solid #2563eb; padding-bottom: 14px; margin-bottom: 20px; }
          h1 { margin: 0; font-size: 22px; color: #1e3a8a; text-transform: uppercase; }
          .sub { color: #64748b; font-size: 13px; margin-top: 4px; }
          .btn-print { background: #2563eb; color: #fff; border: none; padding: 8px 16px; border-radius: 6px; cursor: pointer; font-weight: 600; }
          table { width: 100%; border-collapse: collapse; margin-top: 12px; font-size: 14px; }
          th { background: #1e293b; color: #fff; padding: 10px 8px; text-align: left; }
          td { padding: 9px 8px; border-bottom: 1px solid #e2e8f0; }
          tr:nth-child(even) { background: #f8fafc; }
          .num { text-align: right; font-variant-numeric: tabular-nums; }
          .center { text-align: center; }
          .total { font-weight: 700; color: #dc2626; }
          .summary { margin-top: 16px; padding: 14px 16px; background: #fef2f2; border-left: 4px solid #dc2626; font-weight: 700; font-size: 15px; }
          @media print { body { background: #fff; margin: 0; } .container { box-shadow: none; } .btn-print { display: none; } }
        </style>
      </head>
      <body>
        <div class="container">
          <div class="header">
            <div>
              <h1>Phiếu Chi Tiết Hóa Đơn Bán Xe</h1>
              <div class="sub">
                Cửa hàng Xe máy Đà Nẵng — Xuất từ <strong>CTHoaDon.xml</strong> qua <strong>XSLT</strong>
                <xsl:if test="string-length($Keyword) &gt; 0">
                  | Mã hóa đơn / Từ khóa: "<strong><xsl:value-of select="$Keyword"/></strong>"
                </xsl:if>
              </div>
            </div>
            <button class="btn-print" onclick="window.print()">In phiếu</button>
          </div>

          <xsl:variable name="items" select="CTHoaDon[$kw = '' or contains(translate(MaHD, $upper, $lower), $kw) or contains(translate(MaXe, $upper, $lower), $kw)]"/>

          <table>
            <thead>
              <tr>
                <th class="center">STT</th>
                <th>Mã hóa đơn</th>
                <th>Mã xe máy</th>
                <th class="center">Số lượng</th>
                <th class="num">Đơn giá (VNĐ)</th>
                <th class="num">Thành tiền (VNĐ)</th>
              </tr>
            </thead>
            <tbody>
              <xsl:for-each select="$items">
                <tr>
                  <td class="center"><xsl:value-of select="position()"/></td>
                  <td><strong><xsl:value-of select="MaHD"/></strong></td>
                  <td><xsl:value-of select="MaXe"/></td>
                  <td class="center"><xsl:value-of select="SoLuong"/></td>
                  <td class="num"><xsl:value-of select="format-number(DonGia, '#,##0')"/> ₫</td>
                  <td class="num total"><xsl:value-of select="format-number(ThanhTien, '#,##0')"/> ₫</td>
                </tr>
              </xsl:for-each>
              <xsl:if test="count($items) = 0">
                <tr>
                  <td colspan="6" class="center">Không tìm thấy dòng chi tiết hóa đơn phù hợp.</td>
                </tr>
              </xsl:if>
            </tbody>
          </table>

          <div class="summary">
            Tổng số lượng xe: <xsl:value-of select="sum($items/SoLuong)"/> chiếc |
            Tổng cộng thanh toán: <xsl:value-of select="format-number(sum($items/ThanhTien), '#,##0')"/> ₫
          </div>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
