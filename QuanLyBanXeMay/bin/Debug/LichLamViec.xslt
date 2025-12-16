<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
    <!-- Định dạng đầu ra là HTML -->
    <xsl:output method="html" encoding="UTF-8" indent="yes" />

    <!-- Mẫu chính áp dụng cho toàn bộ tài liệu -->
    <xsl:template match="/">
        <html>
            <head>
                <title>Lịch Làm Việc</title>
                <style>
                    table {
                        border-collapse: collapse;
                        width: 100%;
                    }
                    th, td {
                        border: 1px solid black;
                        padding: 8px;
                        text-align: left;
                    }
                    th {
                        background-color: #f2f2f2;
                    }
                </style>
            </head>
            <body>
                <h1>Lịch Làm Việc</h1>
                <table>
                    <tr>
                        <th>Mã Nhân Viên</th>
                        <th>Ngày Làm Việc</th>
                        <th>Giờ Bắt Đầu</th>
                        <th>Giờ Kết Thúc</th>
                    </tr>
                    <!-- Lặp qua từng phần tử LichLamViec -->
                    <xsl:for-each select="NewDataSet/LichLamViec">
                        <tr>
                            <td><xsl:value-of select="MaNhanVien" /></td>
                            <td><xsl:value-of select="NgayLamViec" /></td>
                            <td><xsl:value-of select="GioBatDau" /></td>
                            <td><xsl:value-of select="GioKetThuc" /></td>
                        </tr>
                    </xsl:for-each>
                </table>
            </body>
        </html>
    </xsl:template>
</xsl:stylesheet>
