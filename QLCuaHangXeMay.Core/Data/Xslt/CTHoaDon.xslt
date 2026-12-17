<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  <xsl:param name="Keyword" select="''"/>
  <xsl:variable name="lower" select="'abcdefghijklmnopqrstuvwxyzàáảãạăằắẳẵặâầấẩẫậđèéẻẽẹêềếểễệìíỉĩịòóỏõọôồốổỗộơờớởỡợùúủũụưừứửữựỳýỷỹỵ'"/>
  <xsl:variable name="upper" select="'ABCDEFGHIJKLMNOPQRSTUVWXYZÀÁẢÃẠĂẰẮẲẴẶÂẦẤẨẪẬĐÈÉẺẼẸÊỀẾỂỄỆÌÍỈĨỊÒÓỎÕỌÔỒỐỔỖỘƠỜỚỞỠỢÙÚỦŨỤƯỪỨỬỮỰỲÝỶỸỴ'"/>
  <xsl:variable name="kw" select="translate($Keyword, $upper, $lower)"/>

  <!-- Định dạng tiền Việt Nam: dấu chấm ngăn cách hàng nghìn -->
  <xsl:decimal-format name="vn" grouping-separator="." decimal-separator=","/>

  <!-- Từ khóa trùng đúng 1 mã hóa đơn: in Hóa đơn A4. Ngược lại: liệt kê chi tiết như cũ. -->
  <xsl:template match="/NewDataSet">
    <xsl:variable name="hd" select="document('../Xml/HoaDon.xml')/NewDataSet/HoaDon[translate(MaHD, $upper, $lower) = $kw]"/>
    <xsl:choose>
      <xsl:when test="$hd">
        <xsl:call-template name="invoice">
          <xsl:with-param name="hd" select="$hd"/>
          <xsl:with-param name="lines" select="CTHoaDon[MaHD = $hd/MaHD]"/>
        </xsl:call-template>
      </xsl:when>
      <xsl:otherwise>
        <xsl:call-template name="list"/>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <xsl:template name="invoice">
    <xsl:param name="hd"/>
    <xsl:param name="lines"/>
    <xsl:variable name="kh" select="document('../Xml/KhachHang.xml')/NewDataSet/KhachHang[MaKH = $hd/MaKH]"/>
    <xsl:variable name="nv" select="document('../Xml/NhanVien.xml')/NewDataSet/NhanVien[MaNV = $hd/MaNV]"/>
    <xsl:variable name="bikes" select="document('../Xml/XeMay.xml')/NewDataSet/XeMay"/>
    <html lang="vi">
      <head>
        <meta charset="utf-8"/>
        <title>Hóa đơn <xsl:value-of select="$hd/MaHD"/></title>
        <style>
          @page { size: A4; margin: 14mm; }
          * { box-sizing: border-box; }
          body { font-family: 'Segoe UI', Arial, sans-serif; font-size: 13px; color: #111; background: #e5e7eb; margin: 0; padding: 20px; }
          .sheet { width: 210mm; min-height: 297mm; margin: 0 auto; padding: 14mm; background: #fff; box-shadow: 0 2px 14px rgba(0,0,0,.15); }
          .toolbar { width: 210mm; margin: 0 auto 10px; text-align: right; }
          .toolbar button { background: #2563eb; color: #fff; border: 0; border-radius: 6px; padding: 8px 18px; font-weight: 600; cursor: pointer; }
          .shop { display: flex; justify-content: space-between; border-bottom: 2px solid #111; padding-bottom: 8px; }
          .shop-name { font-size: 20px; font-weight: 700; }
          .meta { text-align: right; line-height: 1.6; }
          h1 { text-align: center; font-size: 22px; margin: 18px 0 14px; }
          .info { display: grid; grid-template-columns: 1fr 1fr; gap: 4px 24px; line-height: 1.6; }
          .info .wide { grid-column: 1 / -1; }
          table { width: 100%; border-collapse: collapse; margin-top: 14px; table-layout: fixed; }
          thead { display: table-header-group; }
          tr { break-inside: avoid; page-break-inside: avoid; }
          th, td { border: 1px solid #444; padding: 7px 6px; vertical-align: top; overflow-wrap: break-word; }
          th { background: #f1f5f9; text-align: center; }
          .num { text-align: right; white-space: nowrap; }
          .center { text-align: center; }
          .small { color: #555; font-size: 12px; }
          .total td { font-weight: 700; font-size: 15px; }
          .signs { display: flex; justify-content: space-between; margin-top: 28px; text-align: center; break-inside: avoid; page-break-inside: avoid; }
          .sign { width: 45%; height: 130px; display: flex; flex-direction: column; justify-content: space-between; }
          @media print {
            body { background: #fff; padding: 0; }
            .sheet { width: auto; min-height: 0; margin: 0; padding: 0; box-shadow: none; }
            .toolbar { display: none; }
            th { -webkit-print-color-adjust: exact; print-color-adjust: exact; }
          }
        </style>
      </head>
      <body>
        <div class="toolbar"><button onclick="window.print()">In hóa đơn (A4)</button></div>
        <div class="sheet">
          <div class="shop">
            <div>
              <div class="shop-name">CỬA HÀNG XE MÁY ĐÀ NẴNG</div>
              <div class="small">Mua bán xe gắn máy</div>
            </div>
            <div class="meta">
              <div>Số: <strong><xsl:value-of select="$hd/MaHD"/></strong></div>
              <div>Ngày lập: <xsl:value-of select="concat(substring($hd/NgayLap, 9, 2), '/', substring($hd/NgayLap, 6, 2), '/', substring($hd/NgayLap, 1, 4))"/></div>
            </div>
          </div>

          <h1>HÓA ĐƠN BÁN XE</h1>

          <div class="info">
            <div>Khách hàng: <strong><xsl:value-of select="$kh/HoTen"/></strong></div>
            <div>Điện thoại: <xsl:value-of select="$kh/SDT"/></div>
            <div>CCCD: <xsl:value-of select="$kh/CCCD"/></div>
            <div>Mã khách hàng: <xsl:value-of select="$hd/MaKH"/></div>
            <div class="wide">Địa chỉ: <xsl:value-of select="$kh/DiaChi"/></div>
            <div class="wide">Nhân viên bán hàng: <xsl:value-of select="$nv/HoTen"/> (<xsl:value-of select="$hd/MaNV"/>)</div>
            <xsl:if test="string-length($hd/GhiChu) &gt; 0">
              <div class="wide">Ghi chú: <xsl:value-of select="$hd/GhiChu"/></div>
            </xsl:if>
          </div>

          <table>
            <colgroup>
              <col style="width:7%"/><col style="width:11%"/><col style="width:39%"/><col style="width:8%"/><col style="width:17%"/><col style="width:18%"/>
            </colgroup>
            <thead>
              <tr><th>STT</th><th>Mã xe</th><th>Tên xe</th><th>SL</th><th>Đơn giá</th><th>Thành tiền</th></tr>
            </thead>
            <tbody>
              <xsl:for-each select="$lines">
                <xsl:variable name="bike" select="$bikes[MaXe = current()/MaXe]"/>
                <tr>
                  <td class="center"><xsl:value-of select="position()"/></td>
                  <td class="center"><xsl:value-of select="MaXe"/></td>
                  <td>
                    <xsl:value-of select="$bike/TenXe"/>
                    <xsl:if test="$bike">
                      <div class="small">
                        <xsl:value-of select="concat($bike/HangSX, ' · ', $bike/MauSac, ' · ', $bike/DungTichCC, ' cc · ', $bike/NamSX)"/>
                      </div>
                    </xsl:if>
                  </td>
                  <td class="center"><xsl:value-of select="SoLuong"/></td>
                  <td class="num"><xsl:value-of select="format-number(DonGia, '#.##0', 'vn')"/></td>
                  <td class="num"><xsl:value-of select="format-number(ThanhTien, '#.##0', 'vn')"/></td>
                </tr>
              </xsl:for-each>
              <tr class="total">
                <td colspan="3" class="num">TỔNG CỘNG</td>
                <td class="center"><xsl:value-of select="sum($lines/SoLuong)"/></td>
                <td colspan="2" class="num"><xsl:value-of select="format-number($hd/TongTien, '#.##0', 'vn')"/> VNĐ</td>
              </tr>
            </tbody>
          </table>

          <div class="signs">
            <div class="sign">
              <div><strong>Khách hàng</strong><div class="small">(Ký, ghi rõ họ tên)</div></div>
              <div><xsl:value-of select="$kh/HoTen"/></div>
            </div>
            <div class="sign">
              <div><strong>Người lập hóa đơn</strong><div class="small">(Ký, ghi rõ họ tên)</div></div>
              <div><xsl:value-of select="$nv/HoTen"/></div>
            </div>
          </div>
        </div>
      </body>
    </html>
  </xsl:template>

  <xsl:template name="list">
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
