Imports System
Imports System.IO
Imports System.Text


' Token: 0x020001FB RID: 507
Public Class ApunteEnvioLROE
		' Token: 0x17000424 RID: 1060
		' (get) Token: 0x0600096B RID: 2411 RVA: 0x0000CDE0 File Offset: 0x0000AFE0
		Public ReadOnly Property Factura As String
			Get
				Return Me._factura
			End Get
		End Property

		' Token: 0x17000425 RID: 1061
		' (get) Token: 0x0600096C RID: 2412 RVA: 0x0000CDF8 File Offset: 0x0000AFF8
		Public ReadOnly Property Fecha As String
			Get
				Return Me._fecha
			End Get
		End Property

		' Token: 0x17000426 RID: 1062
		' (get) Token: 0x0600096D RID: 2413 RVA: 0x0000CE10 File Offset: 0x0000B010
		Public ReadOnly Property Xml As String
			Get
				Return Me._xml
			End Get
		End Property

		' Token: 0x17000427 RID: 1063
		' (get) Token: 0x0600096E RID: 2414 RVA: 0x0000CE28 File Offset: 0x0000B028
		Public ReadOnly Property XmlB64 As String
			Get
				Return Me._xmlB64
			End Get
		End Property

		' Token: 0x17000428 RID: 1064
		' (get) Token: 0x0600096F RID: 2415 RVA: 0x0000CE40 File Offset: 0x0000B040
		Public ReadOnly Property XmlBytes As Byte()
			Get
				Return Me._xmlBytes
			End Get
		End Property

		' Token: 0x06000970 RID: 2416 RVA: 0x0000CE58 File Offset: 0x0000B058
		Public Sub New(factura As String, fecha As String, Optional xml As String = Nothing)
			Me._factura = factura
			Me._fecha = fecha
			Dim flag As Boolean = xml <> Nothing
			If flag Then
				Me._xml = xml
				Me.GeneraXML()
			End If
		End Sub

		' Token: 0x06000971 RID: 2417 RVA: 0x0000CE94 File Offset: 0x0000B094
		Private Sub GeneraXML()
		Dim path As String = "TicketBaiXml" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xml"
		Dim path2 As String = System.IO.Path.Combine(Comun.GetDirectorioTemporales(), path)
		Try
				Me._xmlBytes = Encoding.UTF8.GetBytes(Me._xml)
				Me._xmlB64 = Convert.ToBase64String(Me.XmlBytes)
			Catch ex As Exception
				Me._xmlB64 = Nothing
			Finally
				Dim flag As Boolean = File.Exists(path2)
				If flag Then
					File.Delete(path2)
				End If
			End Try
		End Sub

		' Token: 0x0400153F RID: 5439
		Private _factura As String

		' Token: 0x04001540 RID: 5440
		Private _fecha As String

		' Token: 0x04001541 RID: 5441
		Private _xml As String

		' Token: 0x04001542 RID: 5442
		Private _xmlBytes As Byte()

		' Token: 0x04001543 RID: 5443
		Private _xmlB64 As String
	End Class
