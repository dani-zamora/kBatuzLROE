Imports System
Imports System.Collections
Imports System.Collections.Generic
Imports System.Data
Imports System.Data.Odbc
Imports Microsoft.VisualBasic.CompilerServices

Namespace DataLayer
	' Token: 0x02000218 RID: 536
	Public Class CompraDB
		' Token: 0x06000A83 RID: 2691 RVA: 0x000110CC File Offset: 0x0000F2CC
		Public Sub New(compra As String)
			Me._compra = compra
		End Sub

		' Token: 0x06000A84 RID: 2692 RVA: 0x000110E0 File Offset: 0x0000F2E0
		Public Function GetCompra() As Compra
			Dim compra As Compra = New Compra()
			Dim selectCommandText As String = "SELECT  TABLA, NUMERO, NUMERO_FACTURA, FECHA_FACTURA, RECTIFICATIVA," & vbCrLf & "        SIMPLIFICADA, CLAVE_REG, DESCRIP_CLAVE_REG, DESCRIPCION, TOTAL_COMP," & vbCrLf & "        TIPO_FACTURA, TIPO_RETIFICATIVA, " & vbCrLf & "        FACTURA_RECTIFICADA, FECHA_FACTURA_RECTIFICADA, FACTURA_RECTIFICADA_SIMPLIFICADA," & vbCrLf & "        FEC_OPERACION, FECHA_RECEP," & vbCrLf & "        PROVEEDOR, NOM_PROVEE, NIF_PROVEE, PAIS_PROVEE, TERCEROS_PAISES, INTRACOMUNITARIO," & vbCrLf & "        OFICINA,EMPRESA " & vbCrLf & "FROM    visCompTBAI " & vbCrLf & "WHERE   NUMERO =  '" + Me._compra + "'"
			Dim dataTable As DataTable = New DataTable()
			Dim dataSet As DataSet = New DataSet()
			Try
				Dim odbcDataAdapter As OdbcDataAdapter = New OdbcDataAdapter(selectCommandText, Comun.odbc.Conexion)
				odbcDataAdapter.Fill(dataSet, "COMP")
				Dim left As String = dataSet.Tables("COMP").Rows(0)("TABLA").ToString()
				Dim selectCommandText2 As String
				If Operators.CompareString(left, "COMPRAS", False) <> 0 Then
					If Operators.CompareString(left, "I_COMPRAS", False) <> 0 Then
						If Operators.CompareString(left, "T_COMPRAS", False) = 0 Then
							selectCommandText2 = String.Format("SELECT ISNULL(BASE, 0.00) AS BASE, ISNULL(IVA,0.00) AS IVA, ISNULL(CUOTA,0.00) AS CUOTA, ISNULL(NODEDUCIBLE,0) as NODEDUCIBLE, ISNULL(ISP,0) as ISP FROM spBasesComp(@importacion='{0}')", Me._compra)
						End If
					Else
						selectCommandText2 = String.Format("SELECT ISNULL(BASE, 0.00) AS BASE, ISNULL(IVA,0.00) AS IVA, ISNULL(CUOTA,0.00) AS CUOTA, ISNULL(NODEDUCIBLE,0) as NODEDUCIBLE, ISNULL(ISP,0) as ISP FROM spBasesComp(@intracomunitaria='{0}')", Me._compra)
					End If
				Else
					selectCommandText2 = String.Format("SELECT ISNULL(BASE, 0.00) AS BASE, ISNULL(IVA,0.00) AS IVA, ISNULL(CUOTA,0.00) AS CUOTA, ISNULL(NODEDUCIBLE,0) as NODEDUCIBLE, ISNULL(ISP,0) as ISP FROM spBasesComp(@nacional='{0}')", Me._compra)
				End If
				odbcDataAdapter = New OdbcDataAdapter(selectCommandText2, Comun.odbc.Conexion)
				odbcDataAdapter.Fill(dataSet, "BASES")
			Catch innerException As Exception
				Throw New Exception("Error recuperando datos", innerException)
			End Try
			Dim flag As Boolean = dataSet.Tables("COMP").Rows.Count >= 1
			If flag Then
				compra = Me.getFacturaFromDataRow(dataSet.Tables("COMP").Rows(0))
				compra.Bases = Me.getBasesFromDataTable(dataSet.Tables("BASES"))
			End If
			Return compra
		End Function

		' Token: 0x06000A85 RID: 2693 RVA: 0x00011290 File Offset: 0x0000F490
		Private Function getBasesFromDataTable(dt As DataTable) As List(Of Compra.BaseCompra)
			Dim list As List(Of Compra.BaseCompra) = New List(Of Compra.BaseCompra)()
			Try
				For Each obj As Object In dt.Rows
					Dim dataRow As DataRow = CType(obj, DataRow)
					Dim baseCompra As Compra.BaseCompra = New Compra.BaseCompra()
					baseCompra.Base = Conversions.ToDouble(dataRow("BASE").ToString())
					baseCompra.TipoIva = Conversions.ToDouble(dataRow("IVA").ToString())
					baseCompra.Cuota = Conversions.ToDouble(dataRow("CUOTA").ToString())
					Dim flag As Boolean = Operators.CompareString(dataRow("NODEDUCIBLE").ToString(), "1", False) = 0
					If flag Then
						baseCompra.NoDeducible = True
					End If
					Dim flag2 As Boolean = Operators.CompareString(dataRow("ISP").ToString(), "1", False) = 0
					If flag2 Then
						baseCompra.ISP = True
					End If
					list.Add(baseCompra)
				Next
			Finally
				Dim enumerator As IEnumerator
				If TypeOf enumerator Is IDisposable Then
					TryCast(enumerator, IDisposable).Dispose()
				End If
			End Try
			Return list
		End Function

		' Token: 0x06000A86 RID: 2694 RVA: 0x000113C4 File Offset: 0x0000F5C4
		Private Function getFacturaFromDataRow(dr As DataRow) As Compra
			Dim compra As Compra = New Compra()
			Dim compra2 As Compra = compra
			compra2.ClaveRegimenEspecial = dr("CLAVE_REG").ToString()
			compra2.Tabla = dr("TABLA").ToString()
			compra2.NumeroKarve = dr("NUMERO").ToString()
			compra2.NumeroFactura = dr("NUMERO_FACTURA").ToString()
			compra2.FechaFactura = dr("FECHA_FACTURA").ToString()
			compra2.FechaOperacion = dr("FEC_OPERACION").ToString()
			compra2.FechaAlta = dr("FECHA_RECEP").ToString()
			compra2.TipoFactura = dr("TIPO_FACTURA").ToString()
			compra2.Simplificada = Operators.ConditionalCompareObjectEqual(dr("SIMPLIFICADA"), 1, False)
			compra2.Rectificativa = Operators.ConditionalCompareObjectEqual(dr("RECTIFICATIVA"), 1, False)
			compra2.TipoRectificativa = dr("TIPO_RETIFICATIVA").ToString()
			compra2.FacturaRectificada = dr("FACTURA_RECTIFICADA").ToString()
			compra2.FechaRectificada = dr("FECHA_FACTURA_RECTIFICADA").ToString()
			compra2.RazonNombre = dr("NOM_PROVEE").ToString()
			compra2.Nif = dr("NIF_PROVEE").ToString()
			compra2.Pais = dr("PAIS_PROVEE").ToString()
			compra2.Intracomunitario = Operators.ConditionalCompareObjectEqual(dr("INTRACOMUNITARIO"), 1, False)
			compra2.TercerosPaies = Operators.ConditionalCompareObjectEqual(dr("TERCEROS_PAISES"), 1, False)
			compra2.Descripcion = dr("DESCRIPCION").ToString()
			compra2.FechaOperacion = dr("FEC_OPERACION").ToString()
			compra2.TotalFactura = dr("TOTAL_COMP").ToString()
			Return compra
		End Function

		' Token: 0x040015CB RID: 5579
		Private _compra As String
	End Class
End Namespace
