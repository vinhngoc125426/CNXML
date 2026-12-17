<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  <xsl:decimal-format name="vn" decimal-separator="," grouping-separator="."/>
  <xsl:template match="/">
    <html lang="vi">
      <head>
        <title>Danh sách sản phẩm · Fruit Store</title>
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
        <h1>Danh sách sản phẩm</h1>
        <p>Đơn vị tiền tệ · VNĐ</p>
        <table>
          <thead>
            <tr>
              <th>Mã</th>
              <th>Tên sản phẩm</th>
              <th>Danh mục</th>
              <th>Nhà cung cấp</th>
              <th>Giá nhập</th>
              <th>Giá bán</th>
              <th>Tồn</th>
              <th>Trạng thái</th>
            </tr>
          </thead>
          <tbody>
            <xsl:for-each select="DanhSachSanPham/SanPham">
              <xsl:sort select="TenSanPham"/>
              <tr>
                <td>
                  <xsl:value-of select="MaSanPham"/>
                </td>
                <td>
                  <xsl:value-of select="TenSanPham"/>
                </td>
                <td>
                  <xsl:value-of select="MaDanhMuc"/>
                </td>
                <td>
                  <xsl:value-of select="MaNCC"/>
                </td>
                <td class="num">
                  <xsl:value-of select="format-number(GiaNhap, '#.##0,##', 'vn')"/>
                </td>
                <td class="num">
                  <xsl:value-of select="format-number(GiaBan, '#.##0,##', 'vn')"/>
                </td>
                <td>
                  <xsl:value-of select="SoLuongTon"/>
                </td>
                <td>
                  <xsl:choose>
                    <xsl:when test="TrangThai='false' or TrangThai='0'">Ngừng bán</xsl:when>
                    <xsl:otherwise>Đang bán</xsl:otherwise>
                  </xsl:choose>
                </td>
              </tr>
            </xsl:for-each>
          </tbody>
        </table>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
