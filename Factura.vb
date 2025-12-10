Imports System
Imports System.Collections.Generic

' Token: 0x02000205 RID: 517
Public Class Factura
		' Token: 0x17000451 RID: 1105
		' (get) Token: 0x060009D8 RID: 2520 RVA: 0x0000FBE4 File Offset: 0x0000DDE4
		' (set) Token: 0x060009D9 RID: 2521 RVA: 0x0000FBFC File Offset: 0x0000DDFC
		Public Property ClaveRegimenEspecial As String
			Get
				Return Me._claveRegimenEspecial
			End Get
			Set(value As String)
				Me._claveRegimenEspecial = value
			End Set
		End Property

		' Token: 0x17000452 RID: 1106
		' (get) Token: 0x060009DA RID: 2522 RVA: 0x0000FC08 File Offset: 0x0000DE08
		' (set) Token: 0x060009DB RID: 2523 RVA: 0x0000FC20 File Offset: 0x0000DE20
		Public Property Numero As String
			Get
				Return Me._numero
			End Get
			Set(value As String)
				Me._numero = value
			End Set
		End Property

		' Token: 0x17000453 RID: 1107
		' (get) Token: 0x060009DC RID: 2524 RVA: 0x0000FC2C File Offset: 0x0000DE2C
		' (set) Token: 0x060009DD RID: 2525 RVA: 0x0000FC44 File Offset: 0x0000DE44
		Public Property Serie As String
			Get
				Return Me._serie
			End Get
			Set(value As String)
				Me._serie = value
			End Set
		End Property

		' Token: 0x17000454 RID: 1108
		' (get) Token: 0x060009DE RID: 2526 RVA: 0x0000FC50 File Offset: 0x0000DE50
		' (set) Token: 0x060009DF RID: 2527 RVA: 0x0000FC68 File Offset: 0x0000DE68
		Public Property Fecha As String
			Get
				Return Me._fecha
			End Get
			Set(value As String)
				Me._fecha = value
			End Set
		End Property

		' Token: 0x17000455 RID: 1109
		' (get) Token: 0x060009E0 RID: 2528 RVA: 0x0000FC74 File Offset: 0x0000DE74
		' (set) Token: 0x060009E1 RID: 2529 RVA: 0x0000FC8C File Offset: 0x0000DE8C
		Public Property Simplificada As Boolean
			Get
				Return Me._simplificada
			End Get
			Set(value As Boolean)
				Me._simplificada = value
			End Set
		End Property

		' Token: 0x17000456 RID: 1110
		' (get) Token: 0x060009E2 RID: 2530 RVA: 0x0000FC98 File Offset: 0x0000DE98
		' (set) Token: 0x060009E3 RID: 2531 RVA: 0x0000FCB0 File Offset: 0x0000DEB0
		Public Property Rectificativa As Boolean
			Get
				Return Me._rectificativa
			End Get
			Set(value As Boolean)
				Me._rectificativa = value
			End Set
		End Property

		' Token: 0x17000457 RID: 1111
		' (get) Token: 0x060009E4 RID: 2532 RVA: 0x0000FCBC File Offset: 0x0000DEBC
		' (set) Token: 0x060009E5 RID: 2533 RVA: 0x0000FCD4 File Offset: 0x0000DED4
		Public Property TipoRectificacion As String
			Get
				Return Me._tipoRectificacion
			End Get
			Set(value As String)
				Me._tipoRectificacion = value
			End Set
		End Property

		' Token: 0x17000458 RID: 1112
		' (get) Token: 0x060009E6 RID: 2534 RVA: 0x0000FCE0 File Offset: 0x0000DEE0
		' (set) Token: 0x060009E7 RID: 2535 RVA: 0x0000FCF8 File Offset: 0x0000DEF8
		Public Property TipoRectificativa As String
			Get
				Return Me._tipoRectificativa
			End Get
			Set(value As String)
				Me._tipoRectificativa = value
			End Set
		End Property

		' Token: 0x17000459 RID: 1113
		' (get) Token: 0x060009E8 RID: 2536 RVA: 0x0000FD04 File Offset: 0x0000DF04
		' (set) Token: 0x060009E9 RID: 2537 RVA: 0x0000FD1C File Offset: 0x0000DF1C
		Public Property FacturaRectificada As String
			Get
				Return Me._facturaRectificada
			End Get
			Set(value As String)
				Me._facturaRectificada = value
			End Set
		End Property

		' Token: 0x1700045A RID: 1114
		' (get) Token: 0x060009EA RID: 2538 RVA: 0x0000FD28 File Offset: 0x0000DF28
		' (set) Token: 0x060009EB RID: 2539 RVA: 0x0000FD40 File Offset: 0x0000DF40
		Public Property FechaRectificada As String
			Get
				Return Me._fechaRectificada
			End Get
			Set(value As String)
				Me._fechaRectificada = value
			End Set
		End Property

		' Token: 0x1700045B RID: 1115
		' (get) Token: 0x060009EC RID: 2540 RVA: 0x0000FD4C File Offset: 0x0000DF4C
		' (set) Token: 0x060009ED RID: 2541 RVA: 0x0000FD64 File Offset: 0x0000DF64
		Public Property BaseRectificada As String
			Get
				Return Me._baseRectificada
			End Get
			Set(value As String)
				Me._baseRectificada = value
			End Set
		End Property

		' Token: 0x1700045C RID: 1116
		' (get) Token: 0x060009EE RID: 2542 RVA: 0x0000FD70 File Offset: 0x0000DF70
		' (set) Token: 0x060009EF RID: 2543 RVA: 0x0000FD88 File Offset: 0x0000DF88
		Public Property CuotaRectificada As String
			Get
				Return Me._cuotaRectificada
			End Get
			Set(value As String)
				Me._cuotaRectificada = value
			End Set
		End Property

		' Token: 0x1700045D RID: 1117
		' (get) Token: 0x060009F0 RID: 2544 RVA: 0x0000FD94 File Offset: 0x0000DF94
		' (set) Token: 0x060009F1 RID: 2545 RVA: 0x0000FDAC File Offset: 0x0000DFAC
		Public Property RetencionRectificada As String
			Get
				Return Me._retencionRectificada
			End Get
			Set(value As String)
				Me._retencionRectificada = value
			End Set
		End Property

		' Token: 0x1700045E RID: 1118
		' (get) Token: 0x060009F2 RID: 2546 RVA: 0x0000FDB8 File Offset: 0x0000DFB8
		' (set) Token: 0x060009F3 RID: 2547 RVA: 0x0000FDD0 File Offset: 0x0000DFD0
		Public Property TotalRectificada As String
			Get
				Return Me._totalRectificada
			End Get
			Set(value As String)
				Me._totalRectificada = value
			End Set
		End Property

		' Token: 0x1700045F RID: 1119
		' (get) Token: 0x060009F4 RID: 2548 RVA: 0x0000FDDC File Offset: 0x0000DFDC
		' (set) Token: 0x060009F5 RID: 2549 RVA: 0x0000FDF4 File Offset: 0x0000DFF4
		Public Property RazonNombre As String
			Get
				Return Me._razonNombre
			End Get
			Set(value As String)
				Me._razonNombre = value
			End Set
		End Property

		' Token: 0x17000460 RID: 1120
		' (get) Token: 0x060009F6 RID: 2550 RVA: 0x0000FE00 File Offset: 0x0000E000
		' (set) Token: 0x060009F7 RID: 2551 RVA: 0x0000FE18 File Offset: 0x0000E018
		Public Property Cp As String
			Get
				Return Me._cp
			End Get
			Set(value As String)
				Me._cp = value
			End Set
		End Property

		' Token: 0x17000461 RID: 1121
		' (get) Token: 0x060009F8 RID: 2552 RVA: 0x0000FE24 File Offset: 0x0000E024
		' (set) Token: 0x060009F9 RID: 2553 RVA: 0x0000FE3C File Offset: 0x0000E03C
		Public Property Nif As String
			Get
				Return Me._nif
			End Get
			Set(value As String)
				Me._nif = value
			End Set
		End Property

		' Token: 0x17000462 RID: 1122
		' (get) Token: 0x060009FA RID: 2554 RVA: 0x0000FE48 File Offset: 0x0000E048
		' (set) Token: 0x060009FB RID: 2555 RVA: 0x0000FE60 File Offset: 0x0000E060
		Public Property TipoOtroDocu As String
			Get
				Return Me._tipoOtroDocu
			End Get
			Set(value As String)
				Me._tipoOtroDocu = value
			End Set
		End Property

		' Token: 0x17000463 RID: 1123
		' (get) Token: 0x060009FC RID: 2556 RVA: 0x0000FE6C File Offset: 0x0000E06C
		' (set) Token: 0x060009FD RID: 2557 RVA: 0x0000FE84 File Offset: 0x0000E084
		Public Property Pais As String
			Get
				Return Me._pais
			End Get
			Set(value As String)
				Me._pais = value
			End Set
		End Property

		' Token: 0x17000464 RID: 1124
		' (get) Token: 0x060009FE RID: 2558 RVA: 0x0000FE90 File Offset: 0x0000E090
		' (set) Token: 0x060009FF RID: 2559 RVA: 0x0000FEA8 File Offset: 0x0000E0A8
		Public Property Intracomunitario As Boolean
			Get
				Return Me._intracomunitario
			End Get
			Set(value As Boolean)
				Me._intracomunitario = value
			End Set
		End Property

		' Token: 0x17000465 RID: 1125
		' (get) Token: 0x06000A00 RID: 2560 RVA: 0x0000FEB4 File Offset: 0x0000E0B4
		' (set) Token: 0x06000A01 RID: 2561 RVA: 0x0000FECC File Offset: 0x0000E0CC
		Public Property TercerosPaies As Boolean
			Get
				Return Me._tercerosPaies
			End Get
			Set(value As Boolean)
				Me._tercerosPaies = value
			End Set
		End Property

		' Token: 0x17000466 RID: 1126
		' (get) Token: 0x06000A02 RID: 2562 RVA: 0x0000FED8 File Offset: 0x0000E0D8
		' (set) Token: 0x06000A03 RID: 2563 RVA: 0x0000FEF0 File Offset: 0x0000E0F0
		Public Property Descripcion As String
			Get
				Return Me._descripcion
			End Get
			Set(value As String)
				Me._descripcion = value
			End Set
		End Property

		' Token: 0x17000467 RID: 1127
		' (get) Token: 0x06000A04 RID: 2564 RVA: 0x0000FEFC File Offset: 0x0000E0FC
		' (set) Token: 0x06000A05 RID: 2565 RVA: 0x0000FF14 File Offset: 0x0000E114
		Public Property FechaOperacion As String
			Get
				Return Me._fechaOperacion
			End Get
			Set(value As String)
				Me._fechaOperacion = value
			End Set
		End Property

		' Token: 0x17000468 RID: 1128
		' (get) Token: 0x06000A06 RID: 2566 RVA: 0x0000FF20 File Offset: 0x0000E120
		' (set) Token: 0x06000A07 RID: 2567 RVA: 0x0000FF38 File Offset: 0x0000E138
		Public Property Base As String
			Get
				Return Me._base
			End Get
			Set(value As String)
				Me._base = value
			End Set
		End Property

		' Token: 0x17000469 RID: 1129
		' (get) Token: 0x06000A08 RID: 2568 RVA: 0x0000FF44 File Offset: 0x0000E144
		' (set) Token: 0x06000A09 RID: 2569 RVA: 0x0000FF5C File Offset: 0x0000E15C
		Public Property TotalFactura As String
			Get
				Return Me._totalFactura
			End Get
			Set(value As String)
				Me._totalFactura = value
			End Set
		End Property

		' Token: 0x1700046A RID: 1130
		' (get) Token: 0x06000A0A RID: 2570 RVA: 0x0000FF68 File Offset: 0x0000E168
		' (set) Token: 0x06000A0B RID: 2571 RVA: 0x0000FF80 File Offset: 0x0000E180
		Public Property Retencion As String
			Get
				Return Me._retencion
			End Get
			Set(value As String)
				Me._retencion = value
			End Set
		End Property

		' Token: 0x1700046B RID: 1131
		' (get) Token: 0x06000A0C RID: 2572 RVA: 0x0000FF8C File Offset: 0x0000E18C
		' (set) Token: 0x06000A0D RID: 2573 RVA: 0x0000FFA4 File Offset: 0x0000E1A4
		Public Property Sujeta As Boolean
			Get
				Return Me._sujeta
			End Get
			Set(value As Boolean)
				Me._sujeta = value
			End Set
		End Property

		' Token: 0x1700046C RID: 1132
		' (get) Token: 0x06000A0E RID: 2574 RVA: 0x0000FFB0 File Offset: 0x0000E1B0
		' (set) Token: 0x06000A0F RID: 2575 RVA: 0x0000FFC8 File Offset: 0x0000E1C8
		Public Property Exenta As Boolean
			Get
				Return Me._exenta
			End Get
			Set(value As Boolean)
				Me._exenta = value
			End Set
		End Property

		' Token: 0x1700046D RID: 1133
		' (get) Token: 0x06000A10 RID: 2576 RVA: 0x0000FFD4 File Offset: 0x0000E1D4
		' (set) Token: 0x06000A11 RID: 2577 RVA: 0x0000FFEC File Offset: 0x0000E1EC
		Public Property Servicio As Boolean
			Get
				Return Me._servicio
			End Get
			Set(value As Boolean)
				Me._servicio = value
			End Set
		End Property

		' Token: 0x1700046E RID: 1134
		' (get) Token: 0x06000A12 RID: 2578 RVA: 0x0000FFF8 File Offset: 0x0000E1F8
		' (set) Token: 0x06000A13 RID: 2579 RVA: 0x00010010 File Offset: 0x0000E210
		Public Property CausaExencion As String
			Get
				Return Me._causaExencion
			End Get
			Set(value As String)
				Me._causaExencion = value
			End Set
		End Property

		' Token: 0x1700046F RID: 1135
		' (get) Token: 0x06000A14 RID: 2580 RVA: 0x0001001C File Offset: 0x0000E21C
		' (set) Token: 0x06000A15 RID: 2581 RVA: 0x00010034 File Offset: 0x0000E234
		Public Property TipoNoExenta As String
			Get
				Return Me._tipoNoExenta
			End Get
			Set(value As String)
				Me._tipoNoExenta = value
			End Set
		End Property

		' Token: 0x17000470 RID: 1136
		' (get) Token: 0x06000A16 RID: 2582 RVA: 0x00010040 File Offset: 0x0000E240
		' (set) Token: 0x06000A17 RID: 2583 RVA: 0x00010058 File Offset: 0x0000E258
		Public Property Bases As List(Of Factura.BaseFactura)
			Get
				Return Me._bases
			End Get
			Set(value As List(Of Factura.BaseFactura))
				Me._bases = value
			End Set
		End Property

		' Token: 0x06000A18 RID: 2584 RVA: 0x00010062 File Offset: 0x0000E262
		Public Sub New()
			Me._bases = New List(Of Factura.BaseFactura)()
		End Sub

		' Token: 0x0400156D RID: 5485
		Private _bases As List(Of Factura.BaseFactura)

		' Token: 0x0400156E RID: 5486
		Private _claveRegimenEspecial As String

		' Token: 0x0400156F RID: 5487
		Private _numero As String

		' Token: 0x04001570 RID: 5488
		Private _serie As String

		' Token: 0x04001571 RID: 5489
		Private _fecha As String

		' Token: 0x04001572 RID: 5490
		Private _simplificada As Boolean

		' Token: 0x04001573 RID: 5491
		Private _rectificativa As Boolean

		' Token: 0x04001574 RID: 5492
		Private _tipoRectificacion As String

		' Token: 0x04001575 RID: 5493
		Private _tipoRectificativa As String

		' Token: 0x04001576 RID: 5494
		Private _facturaRectificada As String

		' Token: 0x04001577 RID: 5495
		Private _fechaRectificada As String

		' Token: 0x04001578 RID: 5496
		Private _baseRectificada As String

		' Token: 0x04001579 RID: 5497
		Private _cuotaRectificada As String

		' Token: 0x0400157A RID: 5498
		Private _retencionRectificada As String

		' Token: 0x0400157B RID: 5499
		Private _totalRectificada As String

		' Token: 0x0400157C RID: 5500
		Private _razonNombre As String

		' Token: 0x0400157D RID: 5501
		Private _cp As String

		' Token: 0x0400157E RID: 5502
		Private _nif As String

		' Token: 0x0400157F RID: 5503
		Private _pais As String

		' Token: 0x04001580 RID: 5504
		Private _tipoOtroDocu As String

		' Token: 0x04001581 RID: 5505
		Private _intracomunitario As Boolean

		' Token: 0x04001582 RID: 5506
		Private _tercerosPaies As Boolean

		' Token: 0x04001583 RID: 5507
		Private _descripcion As String

		' Token: 0x04001584 RID: 5508
		Private _fechaOperacion As String

		' Token: 0x04001585 RID: 5509
		Private _base As String

		' Token: 0x04001586 RID: 5510
		Private _totalFactura As String

		' Token: 0x04001587 RID: 5511
		Private _retencion As String

		' Token: 0x04001588 RID: 5512
		Private _sujeta As Boolean

		' Token: 0x04001589 RID: 5513
		Private _exenta As Boolean

		' Token: 0x0400158A RID: 5514
		Private _servicio As Boolean

		' Token: 0x0400158B RID: 5515
		Private _causaExencion As String

		' Token: 0x0400158C RID: 5516
		Private _tipoNoExenta As String

		' Token: 0x02000224 RID: 548
		Public Class BaseFactura
			' Token: 0x170004B1 RID: 1201
			' (get) Token: 0x06000AC9 RID: 2761 RVA: 0x00014543 File Offset: 0x00012743
			' (set) Token: 0x06000ACA RID: 2762 RVA: 0x0001454D File Offset: 0x0001274D
			Public Property Base As Double

			' Token: 0x170004B2 RID: 1202
			' (get) Token: 0x06000ACB RID: 2763 RVA: 0x00014556 File Offset: 0x00012756
			' (set) Token: 0x06000ACC RID: 2764 RVA: 0x00014560 File Offset: 0x00012760
			Public Property TipoIva As Double

			' Token: 0x170004B3 RID: 1203
			' (get) Token: 0x06000ACD RID: 2765 RVA: 0x00014569 File Offset: 0x00012769
			' (set) Token: 0x06000ACE RID: 2766 RVA: 0x00014573 File Offset: 0x00012773
			Public Property Cuota As Double

			' Token: 0x170004B4 RID: 1204
			' (get) Token: 0x06000ACF RID: 2767 RVA: 0x0001457C File Offset: 0x0001277C
			' (set) Token: 0x06000AD0 RID: 2768 RVA: 0x00014586 File Offset: 0x00012786
			Public Property TipoRecargo As Double

			' Token: 0x170004B5 RID: 1205
			' (get) Token: 0x06000AD1 RID: 2769 RVA: 0x0001458F File Offset: 0x0001278F
			' (set) Token: 0x06000AD2 RID: 2770 RVA: 0x00014599 File Offset: 0x00012799
			Public Property CuotaRecargo As Double
		End Class
	End Class
