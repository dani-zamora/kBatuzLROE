Imports System

' Token: 0x02000216 RID: 534
Public Class ObligadoTributario
		' Token: 0x17000497 RID: 1175
		' (get) Token: 0x06000A6A RID: 2666 RVA: 0x00010DB8 File Offset: 0x0000EFB8
		' (set) Token: 0x06000A6B RID: 2667 RVA: 0x00010DD0 File Offset: 0x0000EFD0
		Public Property Empresa As String
			Get
				Return Me._empresa
			End Get
			Set(value As String)
				Me._empresa = value
			End Set
		End Property

		' Token: 0x17000498 RID: 1176
		' (get) Token: 0x06000A6C RID: 2668 RVA: 0x00010DDC File Offset: 0x0000EFDC
		' (set) Token: 0x06000A6D RID: 2669 RVA: 0x00010DF4 File Offset: 0x0000EFF4
		Public Property Nif As String
			Get
				Return Me._nif
			End Get
			Set(value As String)
				Me._nif = value
			End Set
		End Property

		' Token: 0x17000499 RID: 1177
		' (get) Token: 0x06000A6E RID: 2670 RVA: 0x00010E00 File Offset: 0x0000F000
		' (set) Token: 0x06000A6F RID: 2671 RVA: 0x00010E18 File Offset: 0x0000F018
		Public Property NombreRazon As String
			Get
				Return Me._nombreRazon
			End Get
			Set(value As String)
				Me._nombreRazon = value
			End Set
		End Property

		' Token: 0x1700049A RID: 1178
		' (get) Token: 0x06000A70 RID: 2672 RVA: 0x00010E24 File Offset: 0x0000F024
		' (set) Token: 0x06000A71 RID: 2673 RVA: 0x00010E3C File Offset: 0x0000F03C
		Public Property Apellido1 As String
			Get
				Return Me._apellido1
			End Get
			Set(value As String)
				Me._apellido1 = value
			End Set
		End Property

		' Token: 0x1700049B RID: 1179
		' (get) Token: 0x06000A72 RID: 2674 RVA: 0x00010E48 File Offset: 0x0000F048
		' (set) Token: 0x06000A73 RID: 2675 RVA: 0x00010E60 File Offset: 0x0000F060
		Public Property Apellido2 As String
			Get
				Return Me._apellido2
			End Get
			Set(value As String)
				Me._apellido2 = value
			End Set
		End Property

		' Token: 0x1700049C RID: 1180
		' (get) Token: 0x06000A74 RID: 2676 RVA: 0x00010E6C File Offset: 0x0000F06C
		' (set) Token: 0x06000A75 RID: 2677 RVA: 0x00010E84 File Offset: 0x0000F084
		Public Property RutaCertificado As String
			Get
				Return Me._rutaCertificado
			End Get
			Set(value As String)
				Me._rutaCertificado = value
			End Set
		End Property

		' Token: 0x1700049D RID: 1181
		' (get) Token: 0x06000A76 RID: 2678 RVA: 0x00010E90 File Offset: 0x0000F090
		' (set) Token: 0x06000A77 RID: 2679 RVA: 0x00010EA8 File Offset: 0x0000F0A8
		Public Property PassCertificado As String
			Get
				Return Me._passCertificado
			End Get
			Set(value As String)
				Me._passCertificado = value
			End Set
		End Property

		' Token: 0x1700049E RID: 1182
		' (get) Token: 0x06000A78 RID: 2680 RVA: 0x00010EB4 File Offset: 0x0000F0B4
		' (set) Token: 0x06000A79 RID: 2681 RVA: 0x00010ECC File Offset: 0x0000F0CC
		Public Property Test As Boolean
			Get
				Return Me._test
			End Get
			Set(value As Boolean)
				Me._test = value
			End Set
		End Property

		' Token: 0x1700049F RID: 1183
		' (get) Token: 0x06000A7A RID: 2682 RVA: 0x00010ED8 File Offset: 0x0000F0D8
		' (set) Token: 0x06000A7B RID: 2683 RVA: 0x00010EF0 File Offset: 0x0000F0F0
		Public Property Hacienda As Integer
			Get
				Return Me._hacienda
			End Get
			Set(value As Integer)
				Me._hacienda = value
			End Set
		End Property

		' Token: 0x170004A0 RID: 1184
		' (get) Token: 0x06000A7C RID: 2684 RVA: 0x00010EFC File Offset: 0x0000F0FC
		' (set) Token: 0x06000A7D RID: 2685 RVA: 0x00010F14 File Offset: 0x0000F114
		Friend Property Persona As ObligadoTributario.TipoPersona
			Get
				Return Me._persona
			End Get
			Set(value As ObligadoTributario.TipoPersona)
				Me._persona = value
			End Set
		End Property

		' Token: 0x170004A1 RID: 1185
		' (get) Token: 0x06000A7E RID: 2686 RVA: 0x00010F20 File Offset: 0x0000F120
		' (set) Token: 0x06000A7F RID: 2687 RVA: 0x00010F38 File Offset: 0x0000F138
		Friend Property Modelo As ObligadoTributario.ModeloHacienda
			Get
				Return Me._modelo
			End Get
			Set(value As ObligadoTributario.ModeloHacienda)
				Me._modelo = value
			End Set
		End Property

		' Token: 0x040015BF RID: 5567
		Private _empresa As String

		' Token: 0x040015C0 RID: 5568
		Private _nif As String

		' Token: 0x040015C1 RID: 5569
		Private _nombreRazon As String

		' Token: 0x040015C2 RID: 5570
		Private _apellido1 As String

		' Token: 0x040015C3 RID: 5571
		Private _apellido2 As String

		' Token: 0x040015C4 RID: 5572
		Private _persona As ObligadoTributario.TipoPersona

		' Token: 0x040015C5 RID: 5573
		Private _modelo As ObligadoTributario.ModeloHacienda

		' Token: 0x040015C6 RID: 5574
		Private _rutaCertificado As String

		' Token: 0x040015C7 RID: 5575
		Private _passCertificado As String

		' Token: 0x040015C8 RID: 5576
		Private _test As Boolean

		' Token: 0x040015C9 RID: 5577
		Private _hacienda As Integer

		' Token: 0x0200022C RID: 556
		Friend Enum TipoPersona
			' Token: 0x0400160B RID: 5643
			personajuridica
			' Token: 0x0400160C RID: 5644
			personafisica
		End Enum

		' Token: 0x0200022D RID: 557
		Friend Enum ModeloHacienda
			' Token: 0x0400160E RID: 5646
			modelo140
			' Token: 0x0400160F RID: 5647
			modelo240
		End Enum
	End Class
