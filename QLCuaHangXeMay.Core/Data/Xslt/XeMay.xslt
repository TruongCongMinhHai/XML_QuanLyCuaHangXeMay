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
        <title>Danh sách Xe Máy - Cửa Hàng Xe Máy Đà Nẵng</title>
        <style>
          body { font-family: 'Segoe UI', Arial, sans-serif; margin: 28px; color: #0f172a; background: #f8fafc; }
          .container { max-width: 1120px; margin: 0 auto; background: #fff; padding: 28px 32px; border-radius: 10px; box-shadow: 0 2px 12px rgba(15,23,42,.08); }
          .header { display: flex; justify-content: space-between; align-items: flex-start; border-bottom: 2px solid #2563eb; padding-bottom: 14px; margin-bottom: 20px; }
          h1 { margin: 0; font-size: 22px; color: #1e3a8a; text-transform: uppercase; }
          .sub { color: #64748b; font-size: 13px; margin-top: 4px; }
          .btn-print { background: #2563eb; color: #fff; border: none; padding: 8px 16px; border-radius: 6px; cursor: pointer; font-weight: 600; }
          table { width: 100%; border-collapse: collapse; margin-top: 12px; font-size: 13.5px; }
          th { background: #1e293b; color: #fff; padding: 10px 8px; text-align: left; }
          td { padding: 9px 8px; border-bottom: 1px solid #e2e8f0; }
          tr:nth-child(even) { background: #f8fafc; }
          .num { text-align: right; font-variant-numeric: tabular-nums; }
          .center { text-align: center; }
          .price { font-weight: 700; color: #dc2626; }
          .summary { margin-top: 16px; padding: 12px 16px; background: #eff6ff; border-left: 4px solid #2563eb; font-weight: 600; }
          @media print { body { background: #fff; margin: 0; } .container { box-shadow: none; } .btn-print { display: none; } }
        </style>
      </head>
      <body>
        <div class="container">
          <div class="header">
            <div>
              <h1>Báo Cáo Danh Sách Xe Máy</h1>
              <div class="sub">
                Cửa hàng Xe máy Đà Nẵng — Xuất từ <strong>XeMay.xml</strong> qua <strong>XSLT</strong>
                <xsl:if test="string-length($Keyword) &gt; 0">
                  | Từ khóa lọc: "<strong><xsl:value-of select="$Keyword"/></strong>"
                </xsl:if>
              </div>
            </div>
            <button class="btn-print" onclick="window.print()">In báo cáo</button>
          </div>

          <xsl:variable name="items" select="XeMay[$kw = '' or contains(translate(MaXe, $upper, $lower), $kw) or contains(translate(TenXe, $upper, $lower), $kw) or contains(translate(HangSX, $upper, $lower), $kw) or contains(translate(LoaiXe, $upper, $lower), $kw)]"/>

          <table>
            <thead>
              <tr>
                <th class="center">STT</th>
                <th>Mã xe</th>
                <th>Tên xe</th>
                <th>Hãng SX</th>
                <th>Loại xe</th>
                <th>Màu sắc</th>
                <th class="center">CC</th>
                <th class="center">Năm</th>
                <th class="num">Tồn kho</th>
                <th class="num">Giá bán (VNĐ)</th>
              </tr>
            </thead>
            <tbody>
              <xsl:for-each select="$items">
                <tr>
                  <td class="center"><xsl:value-of select="position()"/></td>
                  <td><strong><xsl:value-of select="MaXe"/></strong></td>
                  <td><xsl:value-of select="TenXe"/></td>
                  <td><xsl:value-of select="HangSX"/></td>
                  <td><xsl:value-of select="LoaiXe"/></td>
                  <td><xsl:value-of select="MauSac"/></td>
                  <td class="center"><xsl:value-of select="DungTichCC"/></td>
                  <td class="center"><xsl:value-of select="NamSX"/></td>
                  <td class="num"><xsl:value-of select="SoLuongTon"/></td>
                  <td class="num price"><xsl:value-of select="format-number(GiaBan, '#,##0')"/> ₫</td>
                </tr>
              </xsl:for-each>
              <xsl:if test="count($items) = 0">
                <tr>
                  <td colspan="10" class="center">Không tìm thấy xe máy nào phù hợp với từ khóa.</td>
                </tr>
              </xsl:if>
            </tbody>
          </table>

          <div class="summary">
            Tổng số mẫu xe hiển thị: <xsl:value-of select="count($items)"/> mẫu |
            Tổng số lượng tồn kho: <xsl:value-of select="sum($items/SoLuongTon)"/> chiếc
          </div>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
