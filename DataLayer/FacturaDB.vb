Imports System
Imports System.Collections
Imports System.Collections.Generic
Imports System.Data
Imports System.Data.Odbc
Imports Microsoft.VisualBasic.CompilerServices

Namespace DataLayer
	' Token: 0x0200021B RID: 539
	Public Class FacturaDB
		' Token: 0x06000A99 RID: 2713 RVA: 0x000122B8 File Offset: 0x000104B8
		Public Sub New(factura As String)
			Me._factura = factura
		End Sub

		' Token: 0x06000A9A RID: 2714 RVA: 0x000122CC File Offset: 0x000104CC
		Public Function GetFactura() As Factura
			Dim factura As Factura = New Factura()
			Dim text As String = "SELECT  * " & vbCrLf & "FROM    visFacTBAI " & vbCrLf & "WHERE   NUMERO =  '" + Me._factura + "'"
			Dim dataTable As DataTable = New DataTable()
			Dim dataSet As DataSet = New DataSet()
			Try
				Dim odbcDataAdapter As OdbcDataAdapter = New OdbcDataAdapter(text, Comun.odbc.Conexion)
				odbcDataAdapter.Fill(dataSet, "FAC")
				Dim flag As Boolean = Operators.ConditionalCompareObjectEqual(dataSet.Tables("FAC").Rows(0)("TABLA"), "ATIPICOS", False)
				If flag Then
					text = String.Format("spBasesFac('{0}', 1)", Me._factura)
				Else
					text = String.Format("spBasesFac('{0}')", Me._factura)
				End If
				text = "SELECT ISNULL(BASE,0.00) AS BASE, ISNULL(IVA,0.00) AS IVA, ISNULL(CUOTA,0.00) AS CUOTA, ISNULL(TIPORECA,0.00) AS TIPORECA, ISNULL(CUORECA,0.00) AS CUORECA FROM " + text
				odbcDataAdapter = New OdbcDataAdapter(text, Comun.odbc.Conexion)
				odbcDataAdapter.Fill(dataSet, "BASES")
			Catch ex As Exception
				Console.WriteLine(ex.Message)
				Return Nothing
			End Try
			Dim flag2 As Boolean = dataSet.Tables("FAC").Rows.Count >= 1
			If flag2 Then
				factura = Me.getFacturaFromDataRow(dataSet.Tables("FAC").Rows(0))
				factura.Bases = Me.getBasesFromDataTable(dataSet.Tables("BASES"))
			End If
			Return factura
		End Function

		' Token: 0x06000A9B RID: 2715 RVA: 0x00012450 File Offset: 0x00010650
		Private Function getBasesFromDataTable(dt As DataTable) As List(Of Factura.BaseFactura)
			Dim list As List(Of Factura.BaseFactura) = New List(Of Factura.BaseFactura)()
			Try
				For Each obj As Object In dt.Rows
					Dim dataRow As DataRow = CType(obj, DataRow)
					list.Add(New Factura.BaseFactura() With {.Base = Conversions.ToDouble(dataRow("BASE").ToString()), .TipoIva = Conversions.ToDouble(dataRow("IVA").ToString()), .Cuota = Conversions.ToDouble(dataRow("CUOTA").ToString()), .TipoRecargo = Conversions.ToDouble(dataRow("TIPORECA").ToString()), .CuotaRecargo = Conversions.ToDouble(dataRow("CUORECA").ToString())})
				Next
			Finally
				Dim enumerator As IEnumerator
				If TypeOf enumerator Is IDisposable Then
					TryCast(enumerator, IDisposable).Dispose()
				End If
			End Try
			Return list
		End Function

		' Token: 0x06000A9C RID: 2716 RVA: 0x00012560 File Offset: 0x00010760
		Private Function getFacturaFromDataRow(dr As DataRow) As Factura
			Dim factura As Factura = New Factura()
			Dim factura2 As Factura = factura
			factura2.ClaveRegimenEspecial = dr("REGESPECIAL").ToString()
			factura2.Numero = dr("NUMERO").ToString()
			factura2.Serie = dr("SERIE").ToString()
			factura2.Fecha = dr("FECHA").ToString()
			factura2.Simplificada = Operators.ConditionalCompareObjectEqual(dr("SIMPLIFICADA"), 1, False)
			factura2.Rectificativa = Operators.ConditionalCompareObjectEqual(dr("RECTIFICATIVA"), 1, False)
			factura2.TipoRectificacion = dr("TIPO_RETIFICACION").ToString()
			factura2.TipoRectificativa = dr("TIPO_RECTIFICA").ToString()
			factura2.FacturaRectificada = dr("FACTURA_RECTIFICA").ToString()
			factura2.FechaRectificada = dr("FECHA_RECTIFICA").ToString()
			factura2.BaseRectificada = dr("BASE_RECTIFICA").ToString()
			factura2.CuotaRectificada = dr("CUOTA_RECTIFICA").ToString()
			factura2.RetencionRectificada = dr("RETEN_RECTIFICA").ToString()
			factura2.TotalRectificada = dr("TOTAL_RETIFICA").ToString()
			factura2.RazonNombre = dr("RAZONCONTRA").ToString()
			factura2.Cp = dr("CONTRACP").ToString()
			factura2.Nif = dr("ID_DOCUMENTO").ToString()
			factura2.TipoOtroDocu = dr("TIPO_OTRO_DOCU").ToString()
			factura2.Pais = dr("IDCONTRAPAIS").ToString()
			factura2.Intracomunitario = Operators.ConditionalCompareObjectEqual(dr("OPE_INTRACO"), 1, False)
			factura2.TercerosPaies = Operators.ConditionalCompareObjectEqual(dr("TERCEROS_PAISES"), 1, False)
			factura2.Descripcion = dr("DESCRIPCION").ToString()
			factura2.FechaOperacion = dr("FECHA_OPERACION").ToString()
			factura2.Base = dr("BASE").ToString()
			factura2.TotalFactura = dr("TOTAL").ToString()
			factura2.Retencion = dr("RETEN").ToString()
			factura2.CausaExencion = dr("CAUSAEXENCION").ToString()
			factura2.TipoNoExenta = dr("TIPONOEXENTA").ToString()
			factura2.Sujeta = Operators.ConditionalCompareObjectEqual(dr("SUJETA"), 1, False)
			Dim sujeta As Boolean = factura2.Sujeta
			If sujeta Then
				factura2.Exenta = Operators.ConditionalCompareObjectEqual(dr("EXENTA"), 1, False)
				factura2.Servicio = Operators.ConditionalCompareObjectEqual(dr("SERVICIO"), 1, False)
			End If
			Return factura
		End Function

		' Token: 0x040015D3 RID: 5587
		Private _factura As String
	End Class
End Namespace
