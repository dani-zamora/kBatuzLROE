Imports System
Imports System.Net
Imports Microsoft.VisualBasic.CompilerServices

' Token: 0x0200020C RID: 524
Public Class WebStatus
		' Token: 0x17000475 RID: 1141
		' (get) Token: 0x06000A26 RID: 2598 RVA: 0x000105A6 File Offset: 0x0000E7A6
		' (set) Token: 0x06000A27 RID: 2599 RVA: 0x000105B0 File Offset: 0x0000E7B0
		Public Property Codigo As String

		' Token: 0x17000476 RID: 1142
		' (get) Token: 0x06000A28 RID: 2600 RVA: 0x000105B9 File Offset: 0x0000E7B9
		' (set) Token: 0x06000A29 RID: 2601 RVA: 0x000105C3 File Offset: 0x0000E7C3
		Public Property Descripcion As String

		' Token: 0x06000A2A RID: 2602 RVA: 0x000105CC File Offset: 0x0000E7CC
		Public Sub New(status As WebExceptionStatus)
			Me.Codigo = Conversions.ToString(CInt(status.GetTypeCode()))
			Me.Descripcion = status.ToString()
		End Sub
	End Class
