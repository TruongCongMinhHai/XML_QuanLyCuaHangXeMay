<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  <xsl:decimal-format name="vn" grouping-separator="." decimal-separator=","/>

  <xsl:template match="/BaoCaoThongKe">
    <xsl:text disable-output-escaping="yes">&lt;!DOCTYPE html&gt;</xsl:text>
    <html lang="vi">
      <head>
        <meta charset="utf-8"/>
        <title>Báo cáo Doanh thu và Tồn kho</title>
        <style>
          @page { size: A4; margin: 14mm; }
          * { box-sizing: border-box; }
          body { font-family: 'Segoe UI', Arial, sans-serif; font-size: 13px; color: #0f172a; background: #f1f5f9; margin: 0; padding: 24px; }
          main { max-width: 960px; margin: 0 auto; background: #fff; padding: 28px 32px; border-radius: 10px; }
          header { display: flex; justify-content: space-between; align-items: flex-start; border-bottom: 2px solid #2563eb; padding-bottom: 12px; }
          h1 { margin: 0; font-size: 21px; text-transform: uppercase; color: #1e3a8a; }
          h2 { font-size: 15px; margin: 24px 0 8px; }
          .sub { color: #64748b; margin-top: 4px; }
          button { background: #2563eb; color: #fff; border: 0; border-radius: 6px; padding: 8px 16px; font-weight: 600; cursor: pointer; }
          .cards { display: grid; grid-template-columns: repeat(4, 1fr); gap: 10px; margin-top: 16px; }
          .card { border: 1px solid #e2e8f0; border-radius: 8px; padding: 10px 12px; color: #64748b; }
          .card strong { display: block; color: #0f172a; font-size: 17px; margin-top: 4px; }
          table { width: 100%; border-collapse: collapse; }
          thead { display: table-header-group; }
          tr { break-inside: avoid; page-break-inside: avoid; }
          th, td { border: 1px solid #cbd5e1; padding: 6px 8px; }
          th { background: #f1f5f9; text-align: left; }
          .num { text-align: right; white-space: nowrap; }
          .low { color: #dc2626; font-weight: 600; }
          tfoot td { font-weight: 700; }
          @media print {
            body { background: #fff; padding: 0; }
            main { max-width: none; padding: 0; }
            button { display: none; }
          }
        </style>
      </head>
      <body>
        <main>
          <header>
            <div>
              <h1>Báo cáo Doanh thu và Tồn kho</h1>
              <div class="sub">Cửa hàng Xe máy Đà Nẵng · Doanh thu: <xsl:value-of select="@KyBaoCao"/> · Xuất lúc <xsl:value-of select="@NgayXuat"/></div>
            </div>
            <button onclick="window.print()">In báo cáo</button>
          </header>

          <section class="cards">
            <div class="card">Số hóa đơn<strong><xsl:value-of select="@TongHoaDon"/></strong></div>
            <div class="card">Số xe đã bán<strong><xsl:value-of select="@TongXeBan"/></strong></div>
            <div class="card">Doanh thu<strong><xsl:value-of select="format-number(@TongDoanhThu, '#.##0', 'vn')"/> ₫</strong></div>
            <div class="card">Giá trị tồn kho<strong><xsl:value-of select="format-number(@TongGiaTriTon, '#.##0', 'vn')"/> ₫</strong></div>
          </section>

          <h2>1. Doanh thu theo tháng</h2>
          <table>
            <thead><tr><th>Tháng</th><th class="num">Số hóa đơn</th><th class="num">Số xe bán</th><th class="num">Doanh thu (₫)</th></tr></thead>
            <tbody>
              <xsl:for-each select="Thang">
                <tr>
                  <td><xsl:value-of select="Ten"/></td>
                  <td class="num"><xsl:value-of select="SoHoaDon"/></td>
                  <td class="num"><xsl:value-of select="SoXe"/></td>
                  <td class="num"><xsl:value-of select="format-number(DoanhThu, '#.##0', 'vn')"/></td>
                </tr>
              </xsl:for-each>
              <xsl:if test="not(Thang)"><tr><td colspan="4">Không có hóa đơn trong kỳ.</td></tr></xsl:if>
            </tbody>
          </table>

          <h2>2. Doanh thu theo xe</h2>
          <table>
            <thead><tr><th>Mã xe</th><th>Tên xe</th><th>Hãng</th><th class="num">Đã bán</th><th class="num">Doanh thu (₫)</th></tr></thead>
            <tbody>
              <xsl:for-each select="BanChay">
                <tr>
                  <td><xsl:value-of select="MaXe"/></td>
                  <td><xsl:value-of select="TenXe"/></td>
                  <td><xsl:value-of select="HangSX"/></td>
                  <td class="num"><xsl:value-of select="SoLuongBan"/></td>
                  <td class="num"><xsl:value-of select="format-number(DoanhThu, '#.##0', 'vn')"/></td>
                </tr>
              </xsl:for-each>
              <xsl:if test="not(BanChay)"><tr><td colspan="5">Chưa bán xe nào trong kỳ.</td></tr></xsl:if>
            </tbody>
          </table>

          <h2>3. Tồn kho hiện tại</h2>
          <table>
            <thead><tr><th>Mã xe</th><th>Tên xe</th><th class="num">Tồn</th><th class="num">Giá bán (₫)</th><th class="num">Giá trị tồn (₫)</th><th>Tình trạng</th></tr></thead>
            <tbody>
              <xsl:for-each select="TonKho">
                <tr>
                  <td><xsl:value-of select="MaXe"/></td>
                  <td><xsl:value-of select="TenXe"/></td>
                  <td class="num"><xsl:value-of select="SoLuongTon"/></td>
                  <td class="num"><xsl:value-of select="format-number(GiaBan, '#.##0', 'vn')"/></td>
                  <td class="num"><xsl:value-of select="format-number(GiaTriTon, '#.##0', 'vn')"/></td>
                  <td>
                    <xsl:if test="TinhTrang != 'Còn hàng'"><xsl:attribute name="class">low</xsl:attribute></xsl:if>
                    <xsl:value-of select="TinhTrang"/>
                  </td>
                </tr>
              </xsl:for-each>
            </tbody>
            <tfoot>
              <tr>
                <td colspan="2">TỔNG CỘNG</td>
                <td class="num"><xsl:value-of select="@TongTon"/></td>
                <td></td>
                <td class="num"><xsl:value-of select="format-number(@TongGiaTriTon, '#.##0', 'vn')"/></td>
                <td></td>
              </tr>
            </tfoot>
          </table>
        </main>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
