Imports System
Imports kBatuzLROE.ApiLROE

' Token: 0x0200020E RID: 526
Public Class RegistroLROE
		' Token: 0x1700047C RID: 1148
		' (get) Token: 0x06000A31 RID: 2609 RVA: 0x00010748 File Offset: 0x0000E948
		Public ReadOnly Property Request As HttpWebRequestLROE
			Get
				Return Me._request
			End Get
		End Property

		' Token: 0x1700047D RID: 1149
		' (get) Token: 0x06000A32 RID: 2610 RVA: 0x00010760 File Offset: 0x0000E960
		Public ReadOnly Property Response As HttpWebResponseLROE
			Get
				Return Me._response
			End Get
		End Property

		' Token: 0x1700047E RID: 1150
		' (get) Token: 0x06000A33 RID: 2611 RVA: 0x00010778 File Offset: 0x0000E978
		Public ReadOnly Property RespuestaLROE As CabeceraRespuestaLROE
			Get
				Return Me._respuestaLROE
			End Get
		End Property

		' Token: 0x1700047F RID: 1151
		' (get) Token: 0x06000A34 RID: 2612 RVA: 0x00010790 File Offset: 0x0000E990
		Public ReadOnly Property ErrorEnvio As Boolean
			Get
				Return Me._errorEnvio
			End Get
		End Property

		' Token: 0x17000480 RID: 1152
		' (get) Token: 0x06000A35 RID: 2613 RVA: 0x000107A8 File Offset: 0x0000E9A8
		Public ReadOnly Property DatosErrorEnvio As ErrorEnvio
			Get
				Return Me._datosErrorEnvio
			End Get
		End Property

		' Token: 0x06000A36 RID: 2614 RVA: 0x000107C0 File Offset: 0x0000E9C0
		Public Sub New(ex As Exception)
			Me._request = Nothing
			Me._response = Nothing
			Me._respuestaLROE = Nothing
			Me._errorEnvio = False
			Me._datosErrorEnvio = Nothing
		End Sub

		' Token: 0x06000A37 RID: 2615 RVA: 0x000107F0 File Offset: 0x0000E9F0
		Public Sub New(request As HttpWebRequestLROE, response As HttpWebResponseLROE)
			Me._request = Nothing
			Me._response = Nothing
			Me._respuestaLROE = Nothing
			Me._errorEnvio = False
			Me._datosErrorEnvio = Nothing
			Me._request = request
			Me._response = response
			Dim flag As Boolean = Me._response.Excepcion IsNot Nothing
			If flag Then
				Me._errorEnvio = True
				Me._datosErrorEnvio = New ErrorEnvio(Me._response.Excepcion)
			Else
				Me._errorEnvio = False
				Me._respuestaLROE = Me._response.CabeceraLROE
			End If
		End Sub

		' Token: 0x040015A4 RID: 5540
		Private _request As HttpWebRequestLROE

		' Token: 0x040015A5 RID: 5541
		Private _response As HttpWebResponseLROE

		' Token: 0x040015A6 RID: 5542
		Private _respuestaLROE As CabeceraRespuestaLROE

		' Token: 0x040015A7 RID: 5543
		Private _errorEnvio As Boolean

		' Token: 0x040015A8 RID: 5544
		Private _datosErrorEnvio As ErrorEnvio
	End Class
