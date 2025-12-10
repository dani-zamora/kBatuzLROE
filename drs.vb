Imports System


' Token: 0x02000215 RID: 533
Public Class drs
		' Token: 0x17000495 RID: 1173
		' (get) Token: 0x06000A65 RID: 2661 RVA: 0x00010D68 File Offset: 0x0000EF68
		' (set) Token: 0x06000A66 RID: 2662 RVA: 0x00010D80 File Offset: 0x0000EF80
		Public Property mode As String
			Get
				Return Me._mode
			End Get
			Set(value As String)
				Me._mode = value
			End Set
		End Property

		' Token: 0x17000496 RID: 1174
		' (get) Token: 0x06000A67 RID: 2663 RVA: 0x00010D8C File Offset: 0x0000EF8C
		' (set) Token: 0x06000A68 RID: 2664 RVA: 0x00010DA4 File Offset: 0x0000EFA4
		Public Property ejer As String
			Get
				Return Me._ejer
			End Get
			Set(value As String)
				Me._ejer = value
			End Set
		End Property

		' Token: 0x040015BD RID: 5565
		Private _mode As String

		' Token: 0x040015BE RID: 5566
		Private _ejer As String
	End Class
