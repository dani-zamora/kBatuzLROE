Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Text


' Token: 0x02000212 RID: 530
Public Class AltaLROE
		Inherits EnvioLROE

		' Token: 0x06000A4A RID: 2634 RVA: 0x00010B61 File Offset: 0x0000ED61
		Public Sub New()
			Me._apuntes = New List(Of AltaLROE.ApunteLROE)()
		End Sub

		' Token: 0x1700048A RID: 1162
		' (get) Token: 0x06000A4B RID: 2635 RVA: 0x00010B78 File Offset: 0x0000ED78
		' (set) Token: 0x06000A4C RID: 2636 RVA: 0x00010B98 File Offset: 0x0000ED98
		Public Overrides Property TipoEnvio As Object
			Get
				Return Me._tipoEnvio
			End Get
			Set(value As Object)
				Dim flag As Boolean = TypeOf value Is AltaLROE.TipoEnvioAltaLROEEnum
				If flag Then
					Me._tipoEnvio = CType(value, AltaLROE.TipoEnvioAltaLROEEnum)
				End If
			End Set
		End Property

		' Token: 0x1700048B RID: 1163
		' (get) Token: 0x06000A4D RID: 2637 RVA: 0x00010BC4 File Offset: 0x0000EDC4
		' (set) Token: 0x06000A4E RID: 2638 RVA: 0x00010BDC File Offset: 0x0000EDDC
		Public Property Ejercicio As String
			Get
				Return Me._ejercicio
			End Get
			Set(value As String)
				Me._ejercicio = value
			End Set
		End Property

		' Token: 0x1700048C RID: 1164
		' (get) Token: 0x06000A4F RID: 2639 RVA: 0x00010BE8 File Offset: 0x0000EDE8
		' (set) Token: 0x06000A50 RID: 2640 RVA: 0x00010C00 File Offset: 0x0000EE00
		Public Property Apuntes As List(Of AltaLROE.ApunteLROE)
			Get
				Return Me._apuntes
			End Get
			Set(value As List(Of AltaLROE.ApunteLROE))
				Me._apuntes = value
			End Set
		End Property

		' Token: 0x06000A51 RID: 2641 RVA: 0x00010C0C File Offset: 0x0000EE0C
		Public Sub addApunte(factura As String, fecha As String, xml As String)
			Dim item As AltaLROE.ApunteLROE = New AltaLROE.ApunteLROE(factura, fecha, xml)
			Me.Apuntes.Add(item)
		End Sub

		' Token: 0x040015B2 RID: 5554
		Private _tipoEnvio As AltaLROE.TipoEnvioAltaLROEEnum

		' Token: 0x040015B3 RID: 5555
		Private _ejercicio As String

		' Token: 0x040015B4 RID: 5556
		Private _apuntes As List(Of AltaLROE.ApunteLROE)

		' Token: 0x0200022A RID: 554
		Public Enum TipoEnvioAltaLROEEnum
			' Token: 0x04001602 RID: 5634
			Alta
			' Token: 0x04001603 RID: 5635
			Modificacion
			' Token: 0x04001604 RID: 5636
			Correccion
		End Enum

		' Token: 0x0200022B RID: 555
		Public Class ApunteLROE
			' Token: 0x170004BD RID: 1213
			' (get) Token: 0x06000AE1 RID: 2785 RVA: 0x000149F8 File Offset: 0x00012BF8
			Public ReadOnly Property Factura As String
				Get
					Return Me._factura
				End Get
			End Property

			' Token: 0x170004BE RID: 1214
			' (get) Token: 0x06000AE2 RID: 2786 RVA: 0x00014A10 File Offset: 0x00012C10
			Public ReadOnly Property Fecha As String
				Get
					Return Me._fecha
				End Get
			End Property

			' Token: 0x170004BF RID: 1215
			' (get) Token: 0x06000AE3 RID: 2787 RVA: 0x00014A28 File Offset: 0x00012C28
			Public ReadOnly Property Xml As String
				Get
					Return Me._xml
				End Get
			End Property

			' Token: 0x170004C0 RID: 1216
			' (get) Token: 0x06000AE4 RID: 2788 RVA: 0x00014A40 File Offset: 0x00012C40
			Public ReadOnly Property XmlB64 As String
				Get
					Return Me._xmlB64
				End Get
			End Property

			' Token: 0x170004C1 RID: 1217
			' (get) Token: 0x06000AE5 RID: 2789 RVA: 0x00014A58 File Offset: 0x00012C58
			Public ReadOnly Property XmlBytes As Byte()
				Get
					Return Me._xmlBytes
				End Get
			End Property

			' Token: 0x06000AE6 RID: 2790 RVA: 0x00014A70 File Offset: 0x00012C70
			Public Sub New(factura As String, fecha As String, xml As String)
				Me._factura = factura
				Me._fecha = fecha
				Me._xml = xml
				Me.GeneraXML()
			End Sub

			' Token: 0x06000AE7 RID: 2791 RVA: 0x00014A98 File Offset: 0x00012C98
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

			' Token: 0x04001605 RID: 5637
			Private _factura As String

			' Token: 0x04001606 RID: 5638
			Private _fecha As String

			' Token: 0x04001607 RID: 5639
			Private _xml As String

			' Token: 0x04001608 RID: 5640
			Private _xmlBytes As Byte()

			' Token: 0x04001609 RID: 5641
			Private _xmlB64 As String
		End Class
	End Class


