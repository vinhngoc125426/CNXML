<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  <xsl:decimal-format name="vn" decimal-separator="," grouping-separator="."/>
  <xsl:key name="ngay" match="DonHang[TrangThai!='DA_HUY']" use="substring(NgayDat,1,10)"/>
  <xsl:template match="/">
    <html lang="vi">
      <head>
        <title>Báo cáo doanh thu · Fruit Store</title>
        <style>body{margin:28px auto;padding:0 24px;max-width:1100px;font:15px 'Segoe UI',Arial;color:#173456;background:#fff}
.brand{font-size:13px;color:#08785b;letter-spacing:3px;font-weight:bold;border-top:5px solid #146898;padding-top:15px}
h1{font-size:26px;margin:8px 0} h2{font-size:18px;color:#146898} table{width:100%;border-collapse:collapse;margin:18px 0}
th,td{text-align:left;padding:10px 7px;border-bottom:1px solid #dbe6ee} th{background:#e7f2f9;color:#10557c}
tr:nth-child(even){background:#f5f9fc} .num{text-align:right;white-space:nowrap}
.total{color:#08785b;text-align:right;font-weight:bold;font-size:19px;padding:10px;background:#eaf7f3}
p{line-height:1.6} .sheet{page-break-after:always}.sheet:last-child{page-break-after:auto}
@media print{body{margin:0;padding:0;font-size:10pt}tr{page-break-inside:avoid}thead{display:table-header-group}}</style>
      </head>
      <body>
        <div class="brand">FRUIT STORE · CỬA HÀNG TRÁI CÂY</div>
        <h1>Báo cáo doanh thu</h1>
        <xsl:variable name="don" select="DanhSachDonHang/DonHang[TrangThai!='DA_HUY']"/>
        <p>
          Ngày đặt ·
          <xsl:choose>
            <xsl:when test="DanhSachDonHang/@tuNgay">
              <xsl:value-of select="DanhSachDonHang/@tuNgay"/>
            </xsl:when>
            <xsl:otherwise><xsl:for-each select="DanhSachDonHang/DonHang">
                <xsl:sort select="NgayDat" order="ascending"/>
                <xsl:if test="position() = 1"><xsl:value-of select="substring(NgayDat,1,10)"/></xsl:if>
              </xsl:for-each></xsl:otherwise>
          </xsl:choose>
           đến
          <xsl:choose>
            <xsl:when test="DanhSachDonHang/@denNgay">
              <xsl:value-of select="DanhSachDonHang/@denNgay"/>
            </xsl:when>
            <xsl:otherwise><xsl:for-each select="DanhSachDonHang/DonHang">
                <xsl:sort select="NgayDat" order="descending"/>
                <xsl:if test="position() = 1"><xsl:value-of select="substring(NgayDat,1,10)"/></xsl:if>
              </xsl:for-each></xsl:otherwise>
          </xsl:choose>
        </p>
        <p>
          Tính mọi đơn chưa hủy, gồm cả đơn chờ xử lý và đang giao. Số đơn ·
          <xsl:value-of select="count($don)"/>
        </p>
        <div class="total">
          Doanh thu ·
          <xsl:value-of select="format-number(sum($don/TongTien), '#.##0,##', 'vn')"/>
           VNĐ
        </div>
        <h2>Theo ngày đặt</h2>
        <table>
          <thead>
            <tr>
              <th>Ngày</th>
              <th>Số đơn</th>
              <th>Doanh thu (VNĐ)</th>
            </tr>
          </thead>
          <tbody>
            <xsl:for-each select="$don[generate-id() = generate-id(key('ngay',substring(NgayDat,1,10))[1])]">
              <xsl:sort select="NgayDat"/>
              <tr>
                <td>
                  <xsl:value-of select="substring(NgayDat,1,10)"/>
                </td>
                <td>
                  <xsl:value-of select="count(key('ngay',substring(NgayDat,1,10)))"/>
                </td>
                <td class="num">
                  <xsl:value-of select="format-number(sum(key('ngay',substring(NgayDat,1,10))/TongTien), '#.##0,##', 'vn')"/>
                </td>
              </tr>
            </xsl:for-each>
          </tbody>
        </table>
        <h2>Chi tiết đơn</h2>
        <table>
          <thead>
            <tr>
              <th>Mã</th>
              <th>Khách hàng</th>
              <th>Ngày đặt</th>
              <th>Trạng thái</th>
              <th>Tổng (VNĐ)</th>
            </tr>
          </thead>
          <tbody>
            <xsl:for-each select="$don">
              <xsl:sort select="NgayDat"/>
              <tr>
                <td>
                  <xsl:value-of select="MaDonHang"/>
                </td>
                <td>
                  <xsl:value-of select="HoTen"/>
                </td>
                <td>
                  <xsl:value-of select="translate(substring(NgayDat,1,19),'T',' ')"/>
                </td>
                <td>
                  <xsl:choose>
                    <xsl:when test="TrangThai='DA_GIAO'">Đã giao</xsl:when>
                    <xsl:when test="TrangThai='DANG_GIAO'">Đang giao</xsl:when>
                    <xsl:when test="TrangThai='DA_HUY'">Đã hủy</xsl:when>
                    <xsl:otherwise>Chờ xử lý</xsl:otherwise>
                  </xsl:choose>
                </td>
                <td class="num">
                  <xsl:value-of select="format-number(TongTien, '#.##0,##', 'vn')"/>
                </td>
              </tr>
            </xsl:for-each>
          </tbody>
        </table>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
