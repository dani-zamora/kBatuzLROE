Imports System
Imports System.Collections
Imports System.Collections.Generic
Imports System.Data
Imports System.Runtime.CompilerServices
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices

Namespace DataLayer
	' Token: 0x0200021A RID: 538
	Public Class EnvioLROEDB
		' Token: 0x170004A5 RID: 1189
		' (get) Token: 0x06000A92 RID: 2706 RVA: 0x00011940 File Offset: 0x0000FB40
		Public ReadOnly Property Envios As List(Of EnvioLROE_)
			Get
				Return Me._envios
			End Get
		End Property

		' Token: 0x170004A6 RID: 1190
		' (get) Token: 0x06000A93 RID: 2707 RVA: 0x00011958 File Offset: 0x0000FB58
		Public ReadOnly Property Titular As ObligadoTributario
			Get
				Return Me._titular
			End Get
		End Property

		' Token: 0x170004A7 RID: 1191
		' (get) Token: 0x06000A94 RID: 2708 RVA: 0x00011970 File Offset: 0x0000FB70
		Public ReadOnly Property Trimestre As Trimestre
			Get
				Return Me._trimestre
			End Get
		End Property

		' Token: 0x170004A8 RID: 1192
		' (get) Token: 0x06000A95 RID: 2709 RVA: 0x00011988 File Offset: 0x0000FB88
		Public ReadOnly Property Factura As String
			Get
				Return Me._factura
			End Get
		End Property

		' Token: 0x06000A96 RID: 2710 RVA: 0x000119A0 File Offset: 0x0000FBA0
		Public Sub New(titular As ObligadoTributario, trimestre As Trimestre, factura As String, Optional soloFacturasEmitidas As Boolean = False, Optional soloFacturasRecibidas As Boolean = False)
			Me._envios = New List(Of EnvioLROE_)()
			Try
				Me._titular = titular
				Dim flag As Boolean = factura <> Nothing
				If flag Then
					Me._factura = factura
					Dim trimestreExpReg As String = Conversions.ToString(Comun.odbc.GetValorQuery(String.Format("SELECT YEAR(FECHA_FAC) || 'T' || QUARTER(FECHA_FAC) FROM FACTURAS WHERE NUMERO_FAC = '{0}'", Me._factura)))
					Me._trimestre = New Trimestre(trimestreExpReg)
				Else
					Me._trimestre = trimestre
				End If
				If soloFacturasEmitidas Then
					Me.CargaEnviosFacturas()
				ElseIf soloFacturasRecibidas Then
					Me.CargaEnviosCompras()
				Else
					Me.CargaEnviosFacturas()
					Me.CargaEnviosCompras()
				End If
			Catch ex As Exception
				Throw New Exception(ex.Message, ex.InnerException)
			End Try
		End Sub

		' Token: 0x06000A97 RID: 2711 RVA: 0x00011A70 File Offset: 0x0000FC70
		Private Sub CargaEnviosCompras()
			Dim dataSet As DataSet = New DataSet()
			Dim str As String = "SELECT NIF, RAZON, NUMERO AS FACTURA, FECHA_FAC, EJERCICIO, TRIMESTRE " & vbCrLf & "FROM visEnvioComprasBATUZ " & vbCrLf & "WHERE ENVIAR = 1 " & vbCrLf + String.Format("AND EMPRESA = '{0}'", Me._titular.Empresa) + vbCrLf
			str += String.Format(" AND (TRIMESTRE = '{0}') ", Me._trimestre.ToString())
			Dim sqlString As String = str + " AND (SUBCAPITULO = '2' AND ACCION = 'M00') "
			Dim text As String = "2_M00"
			Comun.odbc.FillDataSet(dataSet, sqlString, text)
			Dim flag As Boolean = dataSet.Tables(text).Rows.Count > 0
			If flag Then
				Dim obj As Object = New LROE_AltaModi_240_2(Me._titular, Me._trimestre, True)
				Try
					For Each obj2 As Object In dataSet.Tables(text).Rows
						Dim dataRow As DataRow = CType(obj2, DataRow)
						Dim instance As Object = obj
						Dim type As Type = Nothing
						Dim memberName As String = "addApunte"
						Dim array As Object() = New Object(1) {}
						Dim num As Integer = 0
						Dim dataRow2 As DataRow = dataRow
						Dim dataRow3 As DataRow = dataRow2
						array(num) = dataRow2("FACTURA")
						Dim num2 As Integer = 1
						Dim dataRow4 As DataRow = dataRow
						Dim dataRow5 As DataRow = dataRow4
						array(num2) = dataRow4("FECHA_FAC")
						Dim array2 As Object() = array
						Dim argumentNames As String() = Nothing
						Dim typeArguments As Type() = Nothing
						Dim array3 As Boolean() = New Boolean() {True, True}
						Dim array4 As Boolean() = array3
						NewLateBinding.LateCall(instance, type, memberName, array, argumentNames, typeArguments, array3, True)
						If array4(0) Then
							dataRow3("FACTURA") = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array2(0)))
						End If
						If array4(1) Then
							dataRow5("FECHA_FAC") = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array2(1)))
						End If
					Next
				Finally
					Dim enumerator As IEnumerator
					If TypeOf enumerator Is IDisposable Then
						TryCast(enumerator, IDisposable).Dispose()
					End If
				End Try
				Me._envios.Add(CType(obj, EnvioLROE_))
			End If
			text = "2_A00"
			sqlString = str + " AND (SUBCAPITULO = '2' AND ACCION = 'A00') "
			Comun.odbc.FillDataSet(dataSet, sqlString, text)
			Dim flag2 As Boolean = dataSet.Tables(text).Rows.Count > 0
			If flag2 Then
				Dim obj As Object = New LROE_AltaModi_240_2(Me._titular, Me._trimestre, False)
				Try
					For Each obj3 As Object In dataSet.Tables(text).Rows
						Dim dataRow6 As DataRow = CType(obj3, DataRow)
						Dim instance2 As Object = obj
						Dim type2 As Type = Nothing
						Dim memberName2 As String = "addApunte"
						Dim array5 As Object() = New Object(1) {}
						Dim num3 As Integer = 0
						Dim dataRow7 As DataRow = dataRow6
						Dim dataRow5 As DataRow = dataRow7
						array5(num3) = dataRow7("FACTURA")
						Dim num4 As Integer = 1
						Dim dataRow8 As DataRow = dataRow6
						Dim dataRow3 As DataRow = dataRow8
						array5(num4) = dataRow8("FECHA_FAC")
						Dim array2 As Object() = array5
						Dim argumentNames2 As String() = Nothing
						Dim typeArguments2 As Type() = Nothing
						Dim array6 As Boolean() = New Boolean() {True, True}
						Dim array4 As Boolean() = array6
						NewLateBinding.LateCall(instance2, type2, memberName2, array5, argumentNames2, typeArguments2, array6, True)
						If array4(0) Then
							dataRow5("FACTURA") = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array2(0)))
						End If
						If array4(1) Then
							dataRow3("FECHA_FAC") = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array2(1)))
						End If
					Next
				Finally
					Dim enumerator2 As IEnumerator
					If TypeOf enumerator2 Is IDisposable Then
						TryCast(enumerator2, IDisposable).Dispose()
					End If
				End Try
				Me._envios.Add(CType(obj, EnvioLROE_))
			End If
		End Sub

		' Token: 0x06000A98 RID: 2712 RVA: 0x00011D90 File Offset: 0x0000FF90
		Private Sub CargaEnviosFacturas()
			Dim dataSet As DataSet = New DataSet()
			Dim str As String = "SELECT NIF, RAZON, NUMERO AS FACTURA, FECHA_FAC, EJERCICIO, TRIMESTRE, EL_XML " & vbCrLf & "FROM visEnvioBATUZ " & vbCrLf & "WHERE ENVIAR = 1 " & vbCrLf + String.Format("AND EMPRESA = '{0}'", Me._titular.Empresa) + vbCrLf
			Dim flag As Boolean = Operators.CompareString(Me.Factura, "", False) <> 0
			If flag Then
				str += String.Format(" AND (FACTURA = '{0}' )", Me._factura)
			Else
				Dim flag2 As Boolean = Not Information.IsNothing(Me.Trimestre)
				If flag2 Then
					str += String.Format(" AND (TRIMESTRE = '{0}') ", Me._trimestre.ToString())
				End If
			End If
			Dim sqlString As String = str + " AND (SUBCAPITULO = '1.2' AND ACCION = 'M00') "
			Dim text As String = "1_2_M00"
			Comun.odbc.FillDataSet(dataSet, sqlString, text)
			Dim flag3 As Boolean = dataSet.Tables(text).Rows.Count > 0
			If flag3 Then
				Dim obj As Object = New LROE_AltaModi_240_1_2(Me._titular, Me._trimestre, True)
				Try
					For Each obj2 As Object In dataSet.Tables(text).Rows
						Dim dataRow As DataRow = CType(obj2, DataRow)
						Dim instance As Object = obj
						Dim type As Type = Nothing
						Dim memberName As String = "addApunte"
						Dim array As Object() = New Object(1) {}
						Dim num As Integer = 0
						Dim dataRow2 As DataRow = dataRow
						Dim dataRow3 As DataRow = dataRow2
						array(num) = dataRow2("FACTURA")
						Dim num2 As Integer = 1
						Dim dataRow4 As DataRow = dataRow
						Dim dataRow5 As DataRow = dataRow4
						array(num2) = dataRow4("FECHA_FAC")
						Dim array2 As Object() = array
						Dim argumentNames As String() = Nothing
						Dim typeArguments As Type() = Nothing
						Dim array3 As Boolean() = New Boolean() {True, True}
						Dim array4 As Boolean() = array3
						NewLateBinding.LateCall(instance, type, memberName, array, argumentNames, typeArguments, array3, True)
						If array4(0) Then
							dataRow3("FACTURA") = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array2(0)))
						End If
						If array4(1) Then
							dataRow5("FECHA_FAC") = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array2(1)))
						End If
					Next
				Finally
					Dim enumerator As IEnumerator
					If TypeOf enumerator Is IDisposable Then
						TryCast(enumerator, IDisposable).Dispose()
					End If
				End Try
				Me._envios.Add(CType(obj, EnvioLROE_))
			End If
			text = "1_2_A00"
			sqlString = str + " AND (SUBCAPITULO = '1.2' AND ACCION = 'A00') "
			Comun.odbc.FillDataSet(dataSet, sqlString, text)
			Dim flag4 As Boolean = dataSet.Tables(text).Rows.Count > 0
			If flag4 Then
				Dim obj As Object = New LROE_AltaModi_240_1_2(Me._titular, Me._trimestre, False)
				Try
					For Each obj3 As Object In dataSet.Tables(text).Rows
						Dim dataRow6 As DataRow = CType(obj3, DataRow)
						Dim instance2 As Object = obj
						Dim type2 As Type = Nothing
						Dim memberName2 As String = "addApunte"
						Dim array5 As Object() = New Object(1) {}
						Dim num3 As Integer = 0
						Dim dataRow7 As DataRow = dataRow6
						Dim dataRow5 As DataRow = dataRow7
						array5(num3) = dataRow7("FACTURA")
						Dim num4 As Integer = 1
						Dim dataRow8 As DataRow = dataRow6
						Dim dataRow3 As DataRow = dataRow8
						array5(num4) = dataRow8("FECHA_FAC")
						Dim array2 As Object() = array5
						Dim argumentNames2 As String() = Nothing
						Dim typeArguments2 As Type() = Nothing
						Dim array6 As Boolean() = New Boolean() {True, True}
						Dim array4 As Boolean() = array6
						NewLateBinding.LateCall(instance2, type2, memberName2, array5, argumentNames2, typeArguments2, array6, True)
						If array4(0) Then
							dataRow5("FACTURA") = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array2(0)))
						End If
						If array4(1) Then
							dataRow3("FECHA_FAC") = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array2(1)))
						End If
					Next
				Finally
					Dim enumerator2 As IEnumerator
					If TypeOf enumerator2 Is IDisposable Then
						TryCast(enumerator2, IDisposable).Dispose()
					End If
				End Try
				Me._envios.Add(CType(obj, EnvioLROE_))
			End If
			text = "1_1_A00"
			sqlString = str + " AND (SUBCAPITULO = '1.1' AND ACCION = 'A00') "
			Comun.odbc.FillDataSet(dataSet, sqlString, text)
			Dim flag5 As Boolean = dataSet.Tables(text).Rows.Count > 0
			If flag5 Then
				Dim obj As Object = New LROE_Alta_240_1_1(Me._titular, Me._trimestre)
				Try
					For Each obj4 As Object In dataSet.Tables(text).Rows
						Dim dataRow9 As DataRow = CType(obj4, DataRow)
						Dim instance3 As Object = obj
						Dim type3 As Type = Nothing
						Dim memberName3 As String = "addApunte"
						Dim array7 As Object() = New Object(2) {}
						Dim num5 As Integer = 0
						Dim dataRow10 As DataRow = dataRow9
						Dim dataRow3 As DataRow = dataRow10
						array7(num5) = dataRow10("FACTURA")
						Dim num6 As Integer = 1
						Dim dataRow11 As DataRow = dataRow9
						Dim dataRow5 As DataRow = dataRow11
						array7(num6) = dataRow11("FECHA_FAC")
						Dim num7 As Integer = 2
						Dim dataRow12 As DataRow = dataRow9
						Dim dataRow13 As DataRow = dataRow12
						array7(num7) = dataRow12("EL_XML")
						Dim array2 As Object() = array7
						Dim argumentNames3 As String() = Nothing
						Dim typeArguments3 As Type() = Nothing
						Dim array8 As Boolean() = New Boolean() {True, True, True}
						Dim array4 As Boolean() = array8
						NewLateBinding.LateCall(instance3, type3, memberName3, array7, argumentNames3, typeArguments3, array8, True)
						If array4(0) Then
							dataRow3("FACTURA") = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array2(0)))
						End If
						If array4(1) Then
							dataRow5("FECHA_FAC") = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array2(1)))
						End If
						If array4(2) Then
							dataRow13("EL_XML") = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array2(2)))
						End If
					Next
				Finally
					Dim enumerator3 As IEnumerator
					If TypeOf enumerator3 Is IDisposable Then
						TryCast(enumerator3, IDisposable).Dispose()
					End If
				End Try
				Me._envios.Add(CType(obj, EnvioLROE_))
			End If
		End Sub

		' Token: 0x040015CF RID: 5583
		Private _envios As List(Of EnvioLROE_)

		' Token: 0x040015D0 RID: 5584
		Private _titular As ObligadoTributario

		' Token: 0x040015D1 RID: 5585
		Private _trimestre As Trimestre

		' Token: 0x040015D2 RID: 5586
		Private _factura As String
	End Class
End Namespace
