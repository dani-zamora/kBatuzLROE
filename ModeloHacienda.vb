Imports System

' Token: 0x0200020B RID: 523
Public MustInherit Class ModeloHacienda
		' Token: 0x17000474 RID: 1140
		' (get) Token: 0x06000A24 RID: 2596 RVA: 0x00010584 File Offset: 0x0000E784
		' (set) Token: 0x06000A25 RID: 2597 RVA: 0x0001059C File Offset: 0x0000E79C
		Public Property RespuestaEnvio As CabeceraRespuestaLROE
			Get
				Return Me._respuestaEnvio
			End Get
			Set(value As CabeceraRespuestaLROE)
				Me._respuestaEnvio = value
			End Set
		End Property

		' Token: 0x0400159C RID: 5532
		Private _respuestaEnvio As CabeceraRespuestaLROE
	End Class

