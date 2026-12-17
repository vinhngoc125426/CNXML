<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  <xsl:decimal-format name="vn" decimal-separator="," grouping-separator="."/>
  <xsl:template match="/">
    <html lang="vi">
      <head>
        <title>Hóa đơn bán hàng · Fruit Store</title>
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
        <xsl:for-each select="DanhSachDonHang/DonHang">
          <div class="sheet">
            <div class="brand">FRUIT STORE · CỬA HÀNG TRÁI CÂY</div>
            <h1>Hóa đơn bán hàng</h1>
            <h2>
              <xsl:value-of select="MaDonHang"/>
               ·
              <xsl:value-of select="translate(substring(NgayDat,1,19),'T',' ')"/>
               ·
              <xsl:choose>
                <xsl:when test="TrangThai='DA_GIAO'">Đã giao</xsl:when>
                <xsl:when test="TrangThai='DANG_GIAO'">Đang giao</xsl:when>
                <xsl:when test="TrangThai='DA_HUY'">Đã hủy</xsl:when>
                <xsl:otherwise>Chờ xử lý</xsl:otherwise>
              </xsl:choose>
            </h2>
            <p>
              Khách hàng ·
              <xsl:value-of select="HoTen"/>
               (
              <xsl:value-of select="MaKhachHang"/>
              )
              <br/>
              Điện thoại ·
              <xsl:value-of select="SoDienThoai"/>
              <br/>
              <xsl:value-of select="DiaChi"/>
            </p>
            <table>
              <thead>
                <tr>
                  <th>Mã</th>
                  <th>Sản phẩm</th>
                  <th>Số lượng</th>
                  <th>Đơn giá</th>
                  <th>Thành tiền</th>
                </tr>
              </thead>
              <tbody>
                <xsl:for-each select="ChiTiet/ChiTietDonHang">
                  <tr>
                    <td>
                      <xsl:value-of select="MaSanPham"/>
                    </td>
                    <td>
                      <xsl:value-of select="TenSanPham"/>
                    </td>
                    <td>
                      <xsl:value-of select="SoLuong"/>
                    </td>
                    <td class="num">
                      <xsl:value-of select="format-number(DonGia, '#.##0,##', 'vn')"/>
                    </td>
                    <td class="num">
                      <xsl:value-of select="format-number(ThanhTien, '#.##0,##', 'vn')"/>
                    </td>
                  </tr>
                </xsl:for-each>
              </tbody>
            </table>
            <div class="total">
              Tổng thanh toán ·
              <xsl:value-of select="format-number(TongTien, '#.##0,##', 'vn')"/>
               VNĐ
            </div>
            <xsl:if test="GhiChu">
              <p>
                Ghi chú ·
                <xsl:value-of select="GhiChu"/>
              </p>
            </xsl:if>
          </div>
        </xsl:for-each>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
