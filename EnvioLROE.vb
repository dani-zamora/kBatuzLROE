Imports System

' Token: 0x02000210 RID: 528
Public MustInherit Class EnvioLROE
		' Token: 0x17000487 RID: 1159
		' (get) Token: 0x06000A43 RID: 2627
		' (set) Token: 0x06000A44 RID: 2628
		Public MustOverride Property TipoEnvio As Object

		' Token: 0x17000488 RID: 1160
		' (get) Token: 0x06000A45 RID: 2629 RVA: 0x00010AEC File Offset: 0x0000ECEC
		' (set) Token: 0x06000A46 RID: 2630 RVA: 0x00010B04 File Offset: 0x0000ED04
		Public Property ObligadoTributario As ObligadoTributario
			Get
				Return Me._obligadoTributario
			End Get
			Set(value As ObligadoTributario)
				Me._obligadoTributario = value
			End Set
		End Property

		' Token: 0x040015B0 RID: 5552
		Private _obligadoTributario As ObligadoTributario
	End Class
