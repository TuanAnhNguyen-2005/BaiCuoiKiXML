<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
	<xsl:output method="html" encoding="UTF-8" />

	<xsl:template match="/">
		<html>
			<head>
				<title>Danh sách Hóa Đơn</title>
				<style>
					table {border-collapse: collapse; width: 100%;}
					th, td {border: 1px solid black; padding: 8px; text-align: left;}
				</style>
			</head>
			<body>
				<h1>Danh sách Hóa Đơn</h1>
				<table>
					<tr>
						<th>ID</th>
						<th>Ngày Tạo Hóa Đơn</th>
						<th>Ngày Xuất Hóa Đơn</th>
						<th>Bàn</th>
					</tr>
					<xsl:for-each select="NewDataSet/HoaDon">
						<tr>
							<td>
								<xsl:value-of select="MaHoaDon" />
							</td>
							<td>
								<xsl:value-of select="NgayTaoHoaDon" />
							</td>
							<td>
								<xsl:value-of select="NgayXuatHoaDon" />
							</td>
							<td>
								<xsl:value-of select="MaBan" />
							</td>
						</tr>
					</xsl:for-each>
				</table>
			</body>
		</html>
	</xsl:template>
</xsl:stylesheet>
