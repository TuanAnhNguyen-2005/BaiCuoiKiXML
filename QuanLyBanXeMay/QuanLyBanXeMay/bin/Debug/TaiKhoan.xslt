<?xml version="1.0" encoding="UTF-8" ?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
    <xsl:output method="html" encoding="UTF-8" />

    <!-- Template để tạo cấu trúc HTML -->
    <xsl:template match="/">
        <html>
            <head>
                <style>
                    table {border: solid 1px red; border-collapse: collapse;}
                    td {border: solid 1px silver;}
                </style>
            </head>
            <body>
                <h2>Danh sách Tài Khoản</h2>
                <table>
                    <tr>
                        <td>Mã Tài Khoản</td>
                        <td>Tên Đăng Nhập</td>
                        <td>Mật Khẩu</td>
                        <td>Mã Vai Trò</td>
                    </tr>
                    <xsl:for-each select="NewDataSet/TaiKhoan">
                        <tr>
                            <td><xsl:value-of select="MaTaiKhoan" /></td>
                            <td><xsl:value-of select="TenDangNhap" /></td>
                            <td><xsl:value-of select="MatKhau" /></td>
                            <td><xsl:value-of select="MaVaiTro" /></td>
                        </tr>
                    </xsl:for-each>
                </table>
            </body>
        </html>
    </xsl:template>

</xsl:stylesheet>
