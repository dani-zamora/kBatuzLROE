Imports System
Imports System.Runtime.CompilerServices


' Token: 0x020001FC RID: 508
Public Class CabeceraEnvioLROE
		' Token: 0x17000429 RID: 1065
		' (get) Token: 0x06000973 RID: 2419 RVA: 0x0000CF54 File Offset: 0x0000B154
		' (set) Token: 0x06000974 RID: 2420 RVA: 0x0000CF6C File Offset: 0x0000B16C
		Public Property Modelo As String
			Get
				Return Me._modelo
			End Get
			Set(value As String)
				Me._modelo = value
			End Set
		End Property

		' Token: 0x1700042A RID: 1066
		' (get) Token: 0x06000975 RID: 2421 RVA: 0x0000CF78 File Offset: 0x0000B178
		' (set) Token: 0x06000976 RID: 2422 RVA: 0x0000CF90 File Offset: 0x0000B190
		Public Property Capitulo As String
			Get
				Return Me._capitulo
			End Get
			Set(value As String)
				Me._capitulo = value
			End Set
		End Property

		' Token: 0x1700042B RID: 1067
		' (get) Token: 0x06000977 RID: 2423 RVA: 0x0000CF9C File Offset: 0x0000B19C
		' (set) Token: 0x06000978 RID: 2424 RVA: 0x0000CFB4 File Offset: 0x0000B1B4
		Public Property Subcapitulo As String
			Get
				Return Me._subcapitulo
			End Get
			Set(value As String)
				Me._subcapitulo = value
			End Set
		End Property

		' Token: 0x1700042C RID: 1068
		' (get) Token: 0x06000979 RID: 2425 RVA: 0x0000CFC0 File Offset: 0x0000B1C0
		' (set) Token: 0x0600097A RID: 2426 RVA: 0x0000CFD8 File Offset: 0x0000B1D8
		Public Property Operacion As Object
			Get
				Return Me._operacion
			End Get
			Set(value As Object)
				Me._operacion = RuntimeHelpers.GetObjectValue(value)
			End Set
		End Property

		' Token: 0x1700042D RID: 1069
		' (get) Token: 0x0600097B RID: 2427 RVA: 0x0000CFE8 File Offset: 0x0000B1E8
		' (set) Token: 0x0600097C RID: 2428 RVA: 0x0000D000 File Offset: 0x0000B200
		Public Property Version As String
			Get
				Return Me._version
			End Get
			Set(value As String)
				Me._version = value
			End Set
		End Property

		' Token: 0x1700042E RID: 1070
		' (get) Token: 0x0600097D RID: 2429 RVA: 0x0000D00C File Offset: 0x0000B20C
		' (set) Token: 0x0600097E RID: 2430 RVA: 0x0000D024 File Offset: 0x0000B224
		Public Property Ejercicio As String
			Get
				Return Me._ejercicio
			End Get
			Set(value As String)
				Me._ejercicio = value
			End Set
		End Property

		' Token: 0x1700042F RID: 1071
		' (get) Token: 0x0600097F RID: 2431 RVA: 0x0000D030 File Offset: 0x0000B230
		' (set) Token: 0x06000980 RID: 2432 RVA: 0x0000D048 File Offset: 0x0000B248
		Public Property Ot As ObligadoTributario
			Get
				Return Me._ot
			End Get
			Set(value As ObligadoTributario)
				Me._ot = value
			End Set
		End Property

		' Token: 0x04001544 RID: 5444
		Private _modelo As String

		' Token: 0x04001545 RID: 5445
		Private _capitulo As String

		' Token: 0x04001546 RID: 5446
		Private _subcapitulo As String

		' Token: 0x04001547 RID: 5447
		Private _operacion As Object

		' Token: 0x04001548 RID: 5448
		Private _version As String

		' Token: 0x04001549 RID: 5449
		Private _ejercicio As String

		' Token: 0x0400154A RID: 5450
		Private _ot As ObligadoTributario
	End Class
