Imports System
Imports System.Collections.Generic

' Token: 0x020001FA RID: 506
Public Class Compra
		' Token: 0x1700040A RID: 1034
		' (get) Token: 0x06000936 RID: 2358 RVA: 0x0000CA24 File Offset: 0x0000AC24
		' (set) Token: 0x06000937 RID: 2359 RVA: 0x0000CA3C File Offset: 0x0000AC3C
		Public Property Bases As List(Of Compra.BaseCompra)
			Get
				Return Me._bases
			End Get
			Set(value As List(Of Compra.BaseCompra))
				Me._bases = value
			End Set
		End Property

		' Token: 0x1700040B RID: 1035
		' (get) Token: 0x06000938 RID: 2360 RVA: 0x0000CA48 File Offset: 0x0000AC48
		' (set) Token: 0x06000939 RID: 2361 RVA: 0x0000CA60 File Offset: 0x0000AC60
		Public Property ClaveRegimenEspecial As String
			Get
				Return Me._claveRegimenEspecial
			End Get
			Set(value As String)
				Me._claveRegimenEspecial = value
			End Set
		End Property

		' Token: 0x1700040C RID: 1036
		' (get) Token: 0x0600093A RID: 2362 RVA: 0x0000CA6C File Offset: 0x0000AC6C
		' (set) Token: 0x0600093B RID: 2363 RVA: 0x0000CA84 File Offset: 0x0000AC84
		Public Property FechaFactura As String
			Get
				Return Me._fechaFactura
			End Get
			Set(value As String)
				Me._fechaFactura = value
			End Set
		End Property

		' Token: 0x1700040D RID: 1037
		' (get) Token: 0x0600093C RID: 2364 RVA: 0x0000CA90 File Offset: 0x0000AC90
		' (set) Token: 0x0600093D RID: 2365 RVA: 0x0000CAA8 File Offset: 0x0000ACA8
		Public Property FechaOperacion As String
			Get
				Return Me._fechaOperacion
			End Get
			Set(value As String)
				Me._fechaOperacion = value
			End Set
		End Property

		' Token: 0x1700040E RID: 1038
		' (get) Token: 0x0600093E RID: 2366 RVA: 0x0000CAB4 File Offset: 0x0000ACB4
		' (set) Token: 0x0600093F RID: 2367 RVA: 0x0000CACC File Offset: 0x0000ACCC
		Public Property FechaAlta As String
			Get
				Return Me._fechaAlta
			End Get
			Set(value As String)
				Me._fechaAlta = value
			End Set
		End Property

		' Token: 0x1700040F RID: 1039
		' (get) Token: 0x06000940 RID: 2368 RVA: 0x0000CAD8 File Offset: 0x0000ACD8
		' (set) Token: 0x06000941 RID: 2369 RVA: 0x0000CAF0 File Offset: 0x0000ACF0
		Public Property Simplificada As Boolean
			Get
				Return Me._simplificada
			End Get
			Set(value As Boolean)
				Me._simplificada = value
			End Set
		End Property

		' Token: 0x17000410 RID: 1040
		' (get) Token: 0x06000942 RID: 2370 RVA: 0x0000CAFC File Offset: 0x0000ACFC
		' (set) Token: 0x06000943 RID: 2371 RVA: 0x0000CB14 File Offset: 0x0000AD14
		Public Property Rectificativa As Boolean
			Get
				Return Me._rectificativa
			End Get
			Set(value As Boolean)
				Me._rectificativa = value
			End Set
		End Property

		' Token: 0x17000411 RID: 1041
		' (get) Token: 0x06000944 RID: 2372 RVA: 0x0000CB20 File Offset: 0x0000AD20
		' (set) Token: 0x06000945 RID: 2373 RVA: 0x0000CB38 File Offset: 0x0000AD38
		Public Property TipoRectificacion As String
			Get
				Return Me._tipoRectificacion
			End Get
			Set(value As String)
				Me._tipoRectificacion = value
			End Set
		End Property

		' Token: 0x17000412 RID: 1042
		' (get) Token: 0x06000946 RID: 2374 RVA: 0x0000CB44 File Offset: 0x0000AD44
		' (set) Token: 0x06000947 RID: 2375 RVA: 0x0000CB5C File Offset: 0x0000AD5C
		Public Property TipoRectificativa As String
			Get
				Return Me._tipoRectificativa
			End Get
			Set(value As String)
				Me._tipoRectificativa = value
			End Set
		End Property

		' Token: 0x17000413 RID: 1043
		' (get) Token: 0x06000948 RID: 2376 RVA: 0x0000CB68 File Offset: 0x0000AD68
		' (set) Token: 0x06000949 RID: 2377 RVA: 0x0000CB80 File Offset: 0x0000AD80
		Public Property FacturaRectificada As String
			Get
				Return Me._facturaRectificada
			End Get
			Set(value As String)
				Me._facturaRectificada = value
			End Set
		End Property

		' Token: 0x17000414 RID: 1044
		' (get) Token: 0x0600094A RID: 2378 RVA: 0x0000CB8C File Offset: 0x0000AD8C
		' (set) Token: 0x0600094B RID: 2379 RVA: 0x0000CBA4 File Offset: 0x0000ADA4
		Public Property FechaRectificada As String
			Get
				Return Me._fechaRectificada
			End Get
			Set(value As String)
				Me._fechaRectificada = value
			End Set
		End Property

		' Token: 0x17000415 RID: 1045
		' (get) Token: 0x0600094C RID: 2380 RVA: 0x0000CBB0 File Offset: 0x0000ADB0
		' (set) Token: 0x0600094D RID: 2381 RVA: 0x0000CBC8 File Offset: 0x0000ADC8
		Public Property BaseRectificada As String
			Get
				Return Me._baseRectificada
			End Get
			Set(value As String)
				Me._baseRectificada = value
			End Set
		End Property

		' Token: 0x17000416 RID: 1046
		' (get) Token: 0x0600094E RID: 2382 RVA: 0x0000CBD4 File Offset: 0x0000ADD4
		' (set) Token: 0x0600094F RID: 2383 RVA: 0x0000CBEC File Offset: 0x0000ADEC
		Public Property CuotaRectificada As String
			Get
				Return Me._cuotaRectificada
			End Get
			Set(value As String)
				Me._cuotaRectificada = value
			End Set
		End Property

		' Token: 0x17000417 RID: 1047
		' (get) Token: 0x06000950 RID: 2384 RVA: 0x0000CBF8 File Offset: 0x0000ADF8
		' (set) Token: 0x06000951 RID: 2385 RVA: 0x0000CC10 File Offset: 0x0000AE10
		Public Property RetencionRectificada As String
			Get
				Return Me._retencionRectificada
			End Get
			Set(value As String)
				Me._retencionRectificada = value
			End Set
		End Property

		' Token: 0x17000418 RID: 1048
		' (get) Token: 0x06000952 RID: 2386 RVA: 0x0000CC1C File Offset: 0x0000AE1C
		' (set) Token: 0x06000953 RID: 2387 RVA: 0x0000CC34 File Offset: 0x0000AE34
		Public Property TotalRectificada As String
			Get
				Return Me._totalRectificada
			End Get
			Set(value As String)
				Me._totalRectificada = value
			End Set
		End Property

		' Token: 0x17000419 RID: 1049
		' (get) Token: 0x06000954 RID: 2388 RVA: 0x0000CC40 File Offset: 0x0000AE40
		' (set) Token: 0x06000955 RID: 2389 RVA: 0x0000CC58 File Offset: 0x0000AE58
		Public Property RazonNombre As String
			Get
				Return Me._razonNombre
			End Get
			Set(value As String)
				Me._razonNombre = value
			End Set
		End Property

		' Token: 0x1700041A RID: 1050
		' (get) Token: 0x06000956 RID: 2390 RVA: 0x0000CC64 File Offset: 0x0000AE64
		' (set) Token: 0x06000957 RID: 2391 RVA: 0x0000CC7C File Offset: 0x0000AE7C
		Public Property Nif As String
			Get
				Return Me._nif
			End Get
			Set(value As String)
				Me._nif = value
			End Set
		End Property

		' Token: 0x1700041B RID: 1051
		' (get) Token: 0x06000958 RID: 2392 RVA: 0x0000CC88 File Offset: 0x0000AE88
		' (set) Token: 0x06000959 RID: 2393 RVA: 0x0000CCA0 File Offset: 0x0000AEA0
		Public Property Pais As String
			Get
				Return Me._pais
			End Get
			Set(value As String)
				Me._pais = value
			End Set
		End Property

		' Token: 0x1700041C RID: 1052
		' (get) Token: 0x0600095A RID: 2394 RVA: 0x0000CCAC File Offset: 0x0000AEAC
		' (set) Token: 0x0600095B RID: 2395 RVA: 0x0000CCC4 File Offset: 0x0000AEC4
		Public Property Intracomunitario As Boolean
			Get
				Return Me._intracomunitario
			End Get
			Set(value As Boolean)
				Me._intracomunitario = value
			End Set
		End Property

		' Token: 0x1700041D RID: 1053
		' (get) Token: 0x0600095C RID: 2396 RVA: 0x0000CCD0 File Offset: 0x0000AED0
		' (set) Token: 0x0600095D RID: 2397 RVA: 0x0000CCE8 File Offset: 0x0000AEE8
		Public Property TercerosPaies As Boolean
			Get
				Return Me._tercerosPaies
			End Get
			Set(value As Boolean)
				Me._tercerosPaies = value
			End Set
		End Property

		' Token: 0x1700041E RID: 1054
		' (get) Token: 0x0600095E RID: 2398 RVA: 0x0000CCF4 File Offset: 0x0000AEF4
		' (set) Token: 0x0600095F RID: 2399 RVA: 0x0000CD0C File Offset: 0x0000AF0C
		Public Property Descripcion As String
			Get
				Return Me._descripcion
			End Get
			Set(value As String)
				Me._descripcion = value
			End Set
		End Property

		' Token: 0x1700041F RID: 1055
		' (get) Token: 0x06000960 RID: 2400 RVA: 0x0000CD18 File Offset: 0x0000AF18
		' (set) Token: 0x06000961 RID: 2401 RVA: 0x0000CD30 File Offset: 0x0000AF30
		Public Property TotalFactura As String
			Get
				Return Me._totalFactura
			End Get
			Set(value As String)
				Me._totalFactura = value
			End Set
		End Property

		' Token: 0x17000420 RID: 1056
		' (get) Token: 0x06000962 RID: 2402 RVA: 0x0000CD3C File Offset: 0x0000AF3C
		' (set) Token: 0x06000963 RID: 2403 RVA: 0x0000CD54 File Offset: 0x0000AF54
		Public Property TipoFactura As String
			Get
				Return Me._tipoFactura
			End Get
			Set(value As String)
				Me._tipoFactura = value
			End Set
		End Property

		' Token: 0x17000421 RID: 1057
		' (get) Token: 0x06000964 RID: 2404 RVA: 0x0000CD60 File Offset: 0x0000AF60
		' (set) Token: 0x06000965 RID: 2405 RVA: 0x0000CD78 File Offset: 0x0000AF78
		Public Property Tabla As String
			Get
				Return Me._tabla
			End Get
			Set(value As String)
				Me._tabla = value
			End Set
		End Property

		' Token: 0x17000422 RID: 1058
		' (get) Token: 0x06000966 RID: 2406 RVA: 0x0000CD84 File Offset: 0x0000AF84
		' (set) Token: 0x06000967 RID: 2407 RVA: 0x0000CD9C File Offset: 0x0000AF9C
		Public Property NumeroKarve As String
			Get
				Return Me._numeroKarve
			End Get
			Set(value As String)
				Me._numeroKarve = value
			End Set
		End Property

		' Token: 0x17000423 RID: 1059
		' (get) Token: 0x06000968 RID: 2408 RVA: 0x0000CDA8 File Offset: 0x0000AFA8
		' (set) Token: 0x06000969 RID: 2409 RVA: 0x0000CDC0 File Offset: 0x0000AFC0
		Public Property NumeroFactura As String
			Get
				Return Me._numeroFactura
			End Get
			Set(value As String)
				Me._numeroFactura = value
			End Set
		End Property

		' Token: 0x0600096A RID: 2410 RVA: 0x0000CDCA File Offset: 0x0000AFCA
		Public Sub New()
			Me._bases = New List(Of Compra.BaseCompra)()
		End Sub

		' Token: 0x04001525 RID: 5413
		Private _bases As List(Of Compra.BaseCompra)

		' Token: 0x04001526 RID: 5414
		Private _claveRegimenEspecial As String

		' Token: 0x04001527 RID: 5415
		Private _tabla As String

		' Token: 0x04001528 RID: 5416
		Private _numeroKarve As String

		' Token: 0x04001529 RID: 5417
		Private _numeroFactura As String

		' Token: 0x0400152A RID: 5418
		Private _fechaFactura As String

		' Token: 0x0400152B RID: 5419
		Private _fechaOperacion As String

		' Token: 0x0400152C RID: 5420
		Private _fechaAlta As String

		' Token: 0x0400152D RID: 5421
		Private _simplificada As Boolean

		' Token: 0x0400152E RID: 5422
		Private _rectificativa As Boolean

		' Token: 0x0400152F RID: 5423
		Private _tipoFactura As String

		' Token: 0x04001530 RID: 5424
		Private _tipoRectificacion As String

		' Token: 0x04001531 RID: 5425
		Private _tipoRectificativa As String

		' Token: 0x04001532 RID: 5426
		Private _facturaRectificada As String

		' Token: 0x04001533 RID: 5427
		Private _fechaRectificada As String

		' Token: 0x04001534 RID: 5428
		Private _baseRectificada As String

		' Token: 0x04001535 RID: 5429
		Private _cuotaRectificada As String

		' Token: 0x04001536 RID: 5430
		Private _retencionRectificada As String

		' Token: 0x04001537 RID: 5431
		Private _totalRectificada As String

		' Token: 0x04001538 RID: 5432
		Private _razonNombre As String

		' Token: 0x04001539 RID: 5433
		Private _nif As String

		' Token: 0x0400153A RID: 5434
		Private _pais As String

		' Token: 0x0400153B RID: 5435
		Private _intracomunitario As Boolean

		' Token: 0x0400153C RID: 5436
		Private _tercerosPaies As Boolean

		' Token: 0x0400153D RID: 5437
		Private _descripcion As String

		' Token: 0x0400153E RID: 5438
		Private _totalFactura As String

		' Token: 0x02000223 RID: 547
		Public Class BaseCompra
			' Token: 0x170004AC RID: 1196
			' (get) Token: 0x06000ABE RID: 2750 RVA: 0x000144DC File Offset: 0x000126DC
			' (set) Token: 0x06000ABF RID: 2751 RVA: 0x000144E6 File Offset: 0x000126E6
			Public Property Base As Double

			' Token: 0x170004AD RID: 1197
			' (get) Token: 0x06000AC0 RID: 2752 RVA: 0x000144EF File Offset: 0x000126EF
			' (set) Token: 0x06000AC1 RID: 2753 RVA: 0x000144F9 File Offset: 0x000126F9
			Public Property TipoIva As Double

			' Token: 0x170004AE RID: 1198
			' (get) Token: 0x06000AC2 RID: 2754 RVA: 0x00014502 File Offset: 0x00012702
			' (set) Token: 0x06000AC3 RID: 2755 RVA: 0x0001450C File Offset: 0x0001270C
			Public Property Cuota As Double

			' Token: 0x170004AF RID: 1199
			' (get) Token: 0x06000AC4 RID: 2756 RVA: 0x00014515 File Offset: 0x00012715
			' (set) Token: 0x06000AC5 RID: 2757 RVA: 0x0001451F File Offset: 0x0001271F
			Public Property NoDeducible As Boolean

			' Token: 0x170004B0 RID: 1200
			' (get) Token: 0x06000AC6 RID: 2758 RVA: 0x00014528 File Offset: 0x00012728
			' (set) Token: 0x06000AC7 RID: 2759 RVA: 0x00014532 File Offset: 0x00012732
			Public Property ISP As Boolean
		End Class
	End Class
