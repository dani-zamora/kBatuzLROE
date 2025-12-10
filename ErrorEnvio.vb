Imports System
Imports System.Net
Imports Microsoft.VisualBasic.CompilerServices

' Token: 0x0200020D RID: 525
Public Class ErrorEnvio
		' Token: 0x17000477 RID: 1143
		' (get) Token: 0x06000A2B RID: 2603 RVA: 0x00010604 File Offset: 0x0000E804
		Public ReadOnly Property Status As String
			Get
				Return Me._status
			End Get
		End Property

		' Token: 0x17000478 RID: 1144
		' (get) Token: 0x06000A2C RID: 2604 RVA: 0x0001061C File Offset: 0x0000E81C
		Public ReadOnly Property StatusDescripcion As String
			Get
				Return Me._statusDescripcion
			End Get
		End Property

		' Token: 0x17000479 RID: 1145
		' (get) Token: 0x06000A2D RID: 2605 RVA: 0x00010634 File Offset: 0x0000E834
		Public ReadOnly Property [Error] As String
			Get
				Return Me._error
			End Get
		End Property

		' Token: 0x1700047A RID: 1146
		' (get) Token: 0x06000A2E RID: 2606 RVA: 0x0001064C File Offset: 0x0000E84C
		Public ReadOnly Property Descripcion As String
			Get
				Return Me._descripcion
			End Get
		End Property

		' Token: 0x1700047B RID: 1147
		' (get) Token: 0x06000A2F RID: 2607 RVA: 0x00010664 File Offset: 0x0000E864
		Public ReadOnly Property Datos As String
			Get
				Return Me._datos
			End Get
		End Property

		' Token: 0x06000A30 RID: 2608 RVA: 0x0001067C File Offset: 0x0000E87C
		Public Sub New(ex As Exception)
			Me._descripcion = ex.Message
			Dim flag As Boolean = TypeOf ex Is WebException
			If flag Then
				Dim flag2 As Boolean = CType(ex, WebException).Response IsNot Nothing
				If flag2 Then
					Me._status = Conversions.ToString(CInt(CType(CType(ex, WebException).Response, HttpWebResponse).StatusCode))
					Me._statusDescripcion = CType(CType(ex, WebException).Response, HttpWebResponse).StatusDescription
				Else
					Dim webStatus As WebStatus = New WebStatus(CType(ex, WebException).Status)
					Me._status = webStatus.Codigo
					Me._statusDescripcion = webStatus.Descripcion
				End If
			End If
			Dim flag3 As Boolean = ex.InnerException IsNot Nothing
			If flag3 Then
				Me._datos = ex.InnerException.Message
			End If
		End Sub

		' Token: 0x0400159F RID: 5535
		Private _status As String

		' Token: 0x040015A0 RID: 5536
		Private _statusDescripcion As String

		' Token: 0x040015A1 RID: 5537
		Private _error As String

		' Token: 0x040015A2 RID: 5538
		Private _descripcion As String

		' Token: 0x040015A3 RID: 5539
		Private _datos As String
	End Class
