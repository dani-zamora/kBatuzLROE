Imports System

' Token: 0x02000211 RID: 529
Public Class ConsultaLROE
		Inherits EnvioLROE

		' Token: 0x17000489 RID: 1161
		' (get) Token: 0x06000A48 RID: 2632 RVA: 0x00010B18 File Offset: 0x0000ED18
		' (set) Token: 0x06000A49 RID: 2633 RVA: 0x00010B38 File Offset: 0x0000ED38
		Public Overrides Property TipoEnvio As Object
			Get
				Return Me._tipoEnvio
			End Get
			Set(value As Object)
				Dim flag As Boolean = TypeOf value Is ConsultaLROE.TipoEnvioConsultaLROEEnum
				If flag Then
					Me._tipoEnvio = CType(value, ConsultaLROE.TipoEnvioConsultaLROEEnum)
				End If
			End Set
		End Property

		' Token: 0x040015B1 RID: 5553
		Private _tipoEnvio As ConsultaLROE.TipoEnvioConsultaLROEEnum

		' Token: 0x02000229 RID: 553
		Public Enum TipoEnvioConsultaLROEEnum
			' Token: 0x040015FE RID: 5630
			Alta
			' Token: 0x040015FF RID: 5631
			Modificacion
			' Token: 0x04001600 RID: 5632
			Correccion
		End Enum
	End Class
