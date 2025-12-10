Imports System
Imports System.Collections
Imports System.Data.Odbc
Imports System.Runtime.CompilerServices
Imports System.Text
Imports System.Text.RegularExpressions
Imports kBatuzLROE.LROE_240_1_1_FE_CSG_AltaRes
Imports kBatuzLROE.LROE_240_1_2_FE_SSG_AltaModiRes
Imports kBatuzLROE.LROE_240_1_2_FE_SSG_AnuRes
Imports kBatuzLROE.LROE_240_2_FR_AltaModiRes
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices

Namespace DataLayer
	' Token: 0x0200021E RID: 542
	Public Class RegistroLROEDB
		' Token: 0x06000AA7 RID: 2727 RVA: 0x00012BD2 File Offset: 0x00010DD2
		Public Sub New(registro As RegistroLROE)
			Me._registro = registro
		End Sub

		' Token: 0x06000AA8 RID: 2728 RVA: 0x00012BE4 File Offset: 0x00010DE4
		Public Sub GuardaRegistro()
			Dim errorEnvio As Boolean = Me._registro.ErrorEnvio
			If errorEnvio Then
				Me.GuardaExcepcion()
			Else
				Me.GuardaRespuesta()
			End If
		End Sub

		' Token: 0x06000AA9 RID: 2729 RVA: 0x00012C14 File Offset: 0x00010E14
		Private Sub ResultadoConsulta()
		End Sub

		' Token: 0x06000AAA RID: 2730 RVA: 0x00012C18 File Offset: 0x00010E18
		Private Sub GuardaExcepcion()
			Try
				Dim sqlString As String = "INSERT INTO ENVIOS_LROE (EMPRESA, RAZON, HACIENDA, TEST, ERROR, STATUS, STATUS_DESC, EXCEP_MENSA)" & vbCrLf & "VALUES (?, ?, ?, ?, ?, ?, ?, ?)"
				Using command As OdbcCommand = Comun.odbc.GetCommand(sqlString)
					command.Parameters.AddWithValue("EMPRESA", RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(Me._registro.Request.Envio, Nothing, "ObligadoTributario", New Object(-1) {}, Nothing, Nothing, Nothing), Nothing, "Empresa", New Object(-1) {}, Nothing, Nothing, Nothing)))
					command.Parameters.AddWithValue("RAZON", RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(Me._registro.Request.Envio, Nothing, "ObligadoTributario", New Object(-1) {}, Nothing, Nothing, Nothing), Nothing, "NombreRazon", New Object(-1) {}, Nothing, Nothing, Nothing)))
					command.Parameters.AddWithValue("HACIENDA", "BIZ")
					command.Parameters.AddWithValue("TEST", RuntimeHelpers.GetObjectValue(Interaction.IIf(Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(Me._registro.Request.Envio, Nothing, "ObligadoTributario", New Object(-1) {}, Nothing, Nothing, Nothing), Nothing, "test", New Object(-1) {}, Nothing, Nothing, Nothing)), "1", "0")))
					command.Parameters.AddWithValue("ERROR", "1")
					command.Parameters.AddWithValue("STATUS", RuntimeHelpers.GetObjectValue(If(Me._registro.DatosErrorEnvio.Status, DBNull.Value)))
					command.Parameters.AddWithValue("STATUS_DESC", RuntimeHelpers.GetObjectValue(If(Me._registro.DatosErrorEnvio.StatusDescripcion, DBNull.Value)))
					command.Parameters.AddWithValue("EXCEP_MENSA", RuntimeHelpers.GetObjectValue(If(Me._registro.DatosErrorEnvio.Descripcion, DBNull.Value)))
					Comun.odbc.ExecuteCommand(command)
				End Using
			Catch innerException As Exception
				Throw New Exception("Error guardando datos", innerException)
			End Try
		End Sub

		' Token: 0x06000AAB RID: 2731 RVA: 0x00012E58 File Offset: 0x00011058
		Private Sub GuardaRespuesta()
			Try
				Dim sqlString As String = "INSERT INTO ENVIOS_LROE (EMPRESA, RAZON, HACIENDA, TEST, ERROR, STATUS, STATUS_DESC, IDBATUZ, RESPUESTA, CODIGO_RESP, MENSA_RESP)" & vbCrLf & "VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)"
				Using command As OdbcCommand = Comun.odbc.GetCommand(sqlString)
					command.Parameters.AddWithValue("EMPRESA", RuntimeHelpers.GetObjectValue(If(NewLateBinding.LateGet(NewLateBinding.LateGet(Me._registro.Request.Envio, Nothing, "ObligadoTributario", New Object(-1) {}, Nothing, Nothing, Nothing), Nothing, "Empresa", New Object(-1) {}, Nothing, Nothing, Nothing), DBNull.Value)))
					command.Parameters.AddWithValue("RAZON", RuntimeHelpers.GetObjectValue(If(NewLateBinding.LateGet(NewLateBinding.LateGet(Me._registro.Request.Envio, Nothing, "ObligadoTributario", New Object(-1) {}, Nothing, Nothing, Nothing), Nothing, "NombreRazon", New Object(-1) {}, Nothing, Nothing, Nothing), DBNull.Value)))
					command.Parameters.AddWithValue("HACIENDA", "BIZ")
					command.Parameters.AddWithValue("TEST", RuntimeHelpers.GetObjectValue(Interaction.IIf(Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(Me._registro.Request.Envio, Nothing, "ObligadoTributario", New Object(-1) {}, Nothing, Nothing, Nothing), Nothing, "test", New Object(-1) {}, Nothing, Nothing, Nothing)), "1", "0")))
					command.Parameters.AddWithValue("ERROR", "0")
					command.Parameters.AddWithValue("STATUS", Me._registro.Response.Response.StatusCode)
					'command.Parameters.AddWithValue("STATUS_DESC", RuntimeHelpers.GetObjectValue(If(Me._registro.Response.Response.StatusDescription, DBNull.Value)))
					command.Parameters.AddWithValue("STATUS_DESC", RuntimeHelpers.GetObjectValue(If(Me._registro.Response.Response.ReasonPhrase, DBNull.Value)))

					Dim flag As Boolean = Me._registro.RespuestaLROE IsNot Nothing
					If flag Then
						command.Parameters.AddWithValue("IDBATUZ", RuntimeHelpers.GetObjectValue(If(Me._registro.RespuestaLROE.Identificativo, DBNull.Value)))
						command.Parameters.AddWithValue("RESPUESTA", RuntimeHelpers.GetObjectValue(If(Me._registro.RespuestaLROE.TipoRespuesta, DBNull.Value)))
						command.Parameters.AddWithValue("CODIGO_RESP", RuntimeHelpers.GetObjectValue(If(Me._registro.RespuestaLROE.CodigoRespuesta, DBNull.Value)))
						command.Parameters.AddWithValue("MENSA_RESP", RuntimeHelpers.GetObjectValue(If(Me._registro.RespuestaLROE.MensajeRespuesta, DBNull.Value)))
					Else
						command.Parameters.AddWithValue("IDBATUZ", DBNull.Value)
						command.Parameters.AddWithValue("RESPUESTA", DBNull.Value)
						command.Parameters.AddWithValue("CODIGO_RESP", DBNull.Value)
						command.Parameters.AddWithValue("MENSA_RESP", DBNull.Value)
					End If
					Comun.odbc.ExecuteCommand(command)
				End Using
				Dim idLROE As Integer = Conversions.ToInteger(Comun.odbc.GetValorQuery(String.Format("SELECT TOP 1 ID FROM ENVIOS_LROE WHERE IDBATUZ = '{0}'", Me._registro.RespuestaLROE.Identificativo)))
				Dim flag2 As Boolean = Not Me._registro.Request.Consulta
				If flag2 Then
					Dim flag3 As Boolean = Me._registro.Response.Detalle IsNot Nothing
					If flag3 Then
						Try
							For Each obj As Object In CType(NewLateBinding.LateGet(Me._registro.Response.Detalle, Nothing, "Registros", New Object(-1) {}, Nothing, Nothing, Nothing), IEnumerable)
								Dim objectValue As Object = RuntimeHelpers.GetObjectValue(obj)
								Me.ActualizaEstadoTicketBAI(RuntimeHelpers.GetObjectValue(objectValue), idLROE)
							Next
						Finally
							Dim enumerator As IEnumerator
							If TypeOf enumerator Is IDisposable Then
								TryCast(enumerator, IDisposable).Dispose()
							End If
						End Try
					End If
				End If
			Catch innerException As Exception
				Throw New Exception("Error guardando datos", innerException)
			End Try
		End Sub

		' Token: 0x06000AAC RID: 2732 RVA: 0x0001329C File Offset: 0x0001149C
		Private Sub ActualizaFactura(registro As Object, factura As String, capitulo_1_2 As Boolean, anulacion As Boolean, idLROE As Integer)
			Dim text As String = NewLateBinding.LateGet(NewLateBinding.LateGet(registro, Nothing, "SituacionRegistro", New Object(-1) {}, Nothing, Nothing, Nothing), Nothing, "EstadoRegistro", New Object(-1) {}, Nothing, Nothing, Nothing).ToString()
			Dim value As String = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(registro, Nothing, "SituacionRegistro", New Object(-1) {}, Nothing, Nothing, Nothing), Nothing, "CodigoErrorRegistro", New Object(-1) {}, Nothing, Nothing, Nothing))
			Dim value2 As String = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(registro, Nothing, "SituacionRegistro", New Object(-1) {}, Nothing, Nothing, Nothing), Nothing, "DescripcionErrorRegistroES", New Object(-1) {}, Nothing, Nothing, Nothing))
			Dim text2 As String = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(registro, Nothing, "SituacionRegistro", New Object(-1) {}, Nothing, Nothing, Nothing), Nothing, "DescripcionErrorRegistroEU", New Object(-1) {}, Nothing, Nothing, Nothing))
			Dim num As Long = Conversions.ToLong(Comun.odbc.GetValorQuery(String.Format("SELECT ISNULL((SELECT TOP 1 ID FROM LOG_TBAI WHERE FACTURA = '{0}' /*AND FECHARESP_LROE IS NULL*/ ORDER BY FECHA_XML),0)", factura)))
			Try
				Dim text3 As String = "ID_LROE"
				Dim text4 As String = "FECHARESP_LROE"
				Dim text5 As String = "ESTADO_LROE"
				Dim text6 As String = "ERROR_LROE"
				Dim text7 As String = "CODERROR_LROE"
				Dim text8 As String = "DESCERROR_LROE"
				Dim text9 As String = "AVISOS_VALIDACION"
				Dim flag As Boolean = Not capitulo_1_2 And Not anulacion
				If flag Then
					text3 = "ID_LROE"
					text4 = "FECHARESP_LROE"
					text5 = "ESTADO_LROE"
					text6 = "ERROR_LROE"
					text7 = "CODERROR_LROE"
					text8 = "DESCERROR_LROE"
					text9 = "AVISOS_VALIDACION"
				Else
					Dim flag2 As Boolean = capitulo_1_2 And Not anulacion
					If flag2 Then
						text3 = "ID_LROE_1_2"
						text4 = "FECHARESP_LROE_1_2"
						text5 = "ESTADO_LROE_1_2"
						text6 = "ERROR_LROE_1_2"
						text7 = "CODERROR_LROE_1_2"
						text8 = "DESCERROR_LROE_1_2"
						text9 = "AVISOS_VALIDACION_1_2"
					Else
						Dim flag3 As Boolean = Not capitulo_1_2 AndAlso anulacion
						If flag3 Then
							text3 = "ID_ANULA_LROE"
							text4 = "FECHARESP_ANULA_LROE"
							text5 = "ESTADO_ANULA_LROE"
							text6 = "ERROR_ANULA_LROE"
							text7 = "CODERROR_ANULA_LROE"
							text8 = "DESCERROR_ANULA_LROE"
							text9 = "AVISOS_VALIDACION"
						Else
							Dim flag4 As Boolean = capitulo_1_2 AndAlso anulacion
							If flag4 Then
								text3 = "ID_ANULA_LROE_1_2"
								text4 = "FECHARESP_ANULA_LROE_1_2"
								text5 = "ESTADO_ANULA_LROE_1_2"
								text6 = "ERROR_ANULA_LROE_1_2"
								text7 = "CODERROR_ANULA_LROE_1_2"
								text8 = "DESCERROR_ANULA_LROE_1_2"
								text9 = "AVISOS_VALIDACION_1_2"
							End If
						End If
					End If
				End If
				Dim sqlString As String = "UPDATE  LOG_TBAI " & vbCrLf + String.Format("SET     PRUEBAS = ?, {0} = ?, {1} = ?, {2} = ?, {3} = ?, {4} = ?, {5} = ?, {6} = ? ", New Object() {text3, text4, text5, text6, text7, text8, text9}) + vbCrLf & "WHERE   ID = " + num.ToString()
				Using command As OdbcCommand = Comun.odbc.GetCommand(sqlString)
					command.Parameters.AddWithValue("PRUEBAS", RuntimeHelpers.GetObjectValue(Interaction.IIf(Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(Me._registro.Request.Envio, Nothing, "ObligadoTributario", New Object(-1) {}, Nothing, Nothing, Nothing), Nothing, "test", New Object(-1) {}, Nothing, Nothing, Nothing)), "1", "0")))
					command.Parameters.AddWithValue(text3, idLROE)
					command.Parameters.AddWithValue(text4, DateAndTime.Now)
					command.Parameters.AddWithValue(text5, text)
					If Operators.CompareString(text, "Correcto", False) <> 0 Then
						If Operators.CompareString(text, "Incorrecto", False) <> 0 Then
							If Operators.CompareString(text, "Aceptado con errores", False) = 0 Then
								command.Parameters.AddWithValue(text6, "2")
								command.Parameters.AddWithValue(text7, DBNull.Value)
								command.Parameters.AddWithValue(text8, DBNull.Value)
								command.Parameters.AddWithValue(text9, "")
							End If
						Else
							command.Parameters.AddWithValue(text6, "1")
							command.Parameters.AddWithValue(text7, value)
							command.Parameters.AddWithValue(text8, value2)
							command.Parameters.AddWithValue(text9, DBNull.Value)
						End If
					Else
						command.Parameters.AddWithValue(text6, "0")
						command.Parameters.AddWithValue(text7, DBNull.Value)
						command.Parameters.AddWithValue(text8, DBNull.Value)
						command.Parameters.AddWithValue(text9, DBNull.Value)
					End If
					Comun.odbc.ExecuteCommand(command)
				End Using
			Catch innerException As Exception
				Throw New Exception("Error guardando datos", innerException)
			End Try
		End Sub

		' Token: 0x06000AAD RID: 2733 RVA: 0x00013748 File Offset: 0x00011948
		Private Sub ActualizaCompra(registro As Object, anulacion As Boolean, idLROE As Integer)
			Dim compraKarve As CompraKarve = New CompraKarve()
			compraKarve = Me.BuscaNumeroCompra(RuntimeHelpers.GetObjectValue(registro))
			Dim text As String = NewLateBinding.LateGet(NewLateBinding.LateGet(registro, Nothing, "SituacionRegistro", New Object(-1) {}, Nothing, Nothing, Nothing), Nothing, "EstadoRegistro", New Object(-1) {}, Nothing, Nothing, Nothing).ToString()
			Dim value As String = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(registro, Nothing, "SituacionRegistro", New Object(-1) {}, Nothing, Nothing, Nothing), Nothing, "CodigoErrorRegistro", New Object(-1) {}, Nothing, Nothing, Nothing))
			Dim value2 As String = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(registro, Nothing, "SituacionRegistro", New Object(-1) {}, Nothing, Nothing, Nothing), Nothing, "DescripcionErrorRegistroES", New Object(-1) {}, Nothing, Nothing, Nothing))
			Dim text2 As String = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(registro, Nothing, "SituacionRegistro", New Object(-1) {}, Nothing, Nothing, Nothing), Nothing, "DescripcionErrorRegistroEU", New Object(-1) {}, Nothing, Nothing, Nothing))
			Try
				Dim text3 As String = "ID_LROE"
				Dim text4 As String = "FECHARESP_LROE"
				Dim text5 As String = "ESTADO_LROE"
				Dim text6 As String = "ERROR_LROE"
				Dim text7 As String = "CODERROR_LROE"
				Dim text8 As String = "DESCERROR_LROE"
				Dim text9 As String = "AVISOS_VALIDACION"
				If anulacion Then
					text3 = "ID_ANULA_LROE"
					text4 = "FECHARESP_ANULA_LROE"
					text5 = "ESTADO_ANULA_LROE"
					text6 = "ERROR_ANULA_LROE"
					text7 = "CODERROR_ANULA_LROE"
					text8 = "DESCERROR_ANULA_LROE"
					text9 = "AVISOS_VALIDACION"
				End If
				Dim sqlString As String = String.Concat(New String() {String.Format("UPDATE  {0} ", compraKarve.Tabla), vbCrLf, String.Format("SET     PRUEBAS_LROE = ?, {0} = ?, {1} = ?, {2} = ?, {3} = ?, {4} = ?, {5} = ?, {6} = ? ", New Object() {text3, text4, text5, text6, text7, text8, text9}), vbCrLf, String.Format("WHERE   NUMCOMP = '{0}'", compraKarve.Numero)})
				Using command As OdbcCommand = Comun.odbc.GetCommand(sqlString)
					command.Parameters.AddWithValue("PRUEBAS", RuntimeHelpers.GetObjectValue(Interaction.IIf(Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(Me._registro.Request.Envio, Nothing, "ObligadoTributario", New Object(-1) {}, Nothing, Nothing, Nothing), Nothing, "test", New Object(-1) {}, Nothing, Nothing, Nothing)), "1", "0")))
					command.Parameters.AddWithValue(text3, idLROE)
					command.Parameters.AddWithValue(text4, DateAndTime.Now)
					command.Parameters.AddWithValue(text5, text)
					If Operators.CompareString(text, "Correcto", False) <> 0 Then
						If Operators.CompareString(text, "Incorrecto", False) <> 0 Then
							If Operators.CompareString(text, "Aceptado con errores", False) = 0 Then
								command.Parameters.AddWithValue(text6, "2")
								command.Parameters.AddWithValue(text7, DBNull.Value)
								command.Parameters.AddWithValue(text8, DBNull.Value)
								command.Parameters.AddWithValue(text9, "")
							End If
						Else
							command.Parameters.AddWithValue(text6, "1")
							command.Parameters.AddWithValue(text7, value)
							command.Parameters.AddWithValue(text8, value2)
							command.Parameters.AddWithValue(text9, DBNull.Value)
						End If
					Else
						command.Parameters.AddWithValue(text6, "0")
						command.Parameters.AddWithValue(text7, DBNull.Value)
						command.Parameters.AddWithValue(text8, DBNull.Value)
						command.Parameters.AddWithValue(text9, DBNull.Value)
					End If
					Comun.odbc.ExecuteCommand(command)
				End Using
			Catch ex As Exception
				Throw New Exception(ex.Message)
			End Try
		End Sub

		' Token: 0x06000AAE RID: 2734 RVA: 0x00013B50 File Offset: 0x00011D50
		Private Sub ActualizaEstadoTicketBAI(registro As Object, idLROE As Integer)
			Dim flag As Boolean = TypeOf registro Is kBatuzLROE.LROE_240_1_2_FE_SSG_AltaModiRes.RegistroFacturaSinSGType
			If flag Then
				Dim capitulo_1_ As Boolean = True
				Dim anulacion As Boolean = False
				Dim factura As String = CType(registro, kBatuzLROE.LROE_240_1_2_FE_SSG_AltaModiRes.RegistroFacturaSinSGType).IDFactura.NumFactura
				Me.ActualizaFactura(RuntimeHelpers.GetObjectValue(registro), factura, capitulo_1_, anulacion, idLROE)
			Else
				Dim flag2 As Boolean = TypeOf registro Is kBatuzLROE.LROE_240_1_2_FE_SSG_AnuRes.RegistroFacturaSinSGType
				If flag2 Then
					Dim capitulo_1_ As Boolean = True
					Dim anulacion As Boolean = True
					Dim factura As String = CType(registro, kBatuzLROE.LROE_240_1_2_FE_SSG_AnuRes.RegistroFacturaSinSGType).IDFactura.NumFactura
					Me.ActualizaFactura(RuntimeHelpers.GetObjectValue(registro), factura, capitulo_1_, anulacion, idLROE)
				Else
					Dim flag3 As Boolean = TypeOf registro Is RegistroFacturaConSGType
					If flag3 Then
						Dim capitulo_1_ As Boolean = False
						Dim anulacion As Boolean = False
						Dim flag4 As Boolean = TypeOf NewLateBinding.LateGet(NewLateBinding.LateGet(registro, Nothing, "Identificador", New Object(-1) {}, Nothing, Nothing, Nothing), Nothing, "Item", New Object(-1) {}, Nothing, Nothing, Nothing) Is Byte()
						Dim factura As String
						If flag4 Then
							Dim [string] As String = Encoding.UTF8.GetString(CType(NewLateBinding.LateGet(NewLateBinding.LateGet(registro, Nothing, "Identificador", New Object(-1) {}, Nothing, Nothing, Nothing), Nothing, "item", New Object(-1) {}, Nothing, Nothing, Nothing), Byte()))
							factura = Me.BuscaNumeroFactura([string])
						Else
							factura = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(registro, Nothing, "Identificador", New Object(-1) {}, Nothing, Nothing, Nothing), Nothing, "Item", New Object(-1) {}, Nothing, Nothing, Nothing), Nothing, "NumFactura", New Object(-1) {}, Nothing, Nothing, Nothing))
						End If
						Me.ActualizaFactura(RuntimeHelpers.GetObjectValue(registro), factura, capitulo_1_, anulacion, idLROE)
					Else
						Dim flag5 As Boolean = TypeOf registro Is RegistroFacturaRecibidaType
						If flag5 Then
							Dim anulacion As Boolean = False
							Me.ActualizaCompra(RuntimeHelpers.GetObjectValue(registro), anulacion, idLROE)
						End If
					End If
				End If
			End If
		End Sub

		' Token: 0x06000AAF RID: 2735 RVA: 0x00013CE0 File Offset: 0x00011EE0
		Private Function BuscaNumeroCompra(registro As Object) As CompraKarve
			Dim arg As String = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(registro, Nothing, "IDRecibida", New Object(-1) {}, Nothing, Nothing, Nothing), Nothing, "NumFactura", New Object(-1) {}, Nothing, Nothing, Nothing))
			Dim arg2 As String = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(registro, Nothing, "IDRecibida", New Object(-1) {}, Nothing, Nothing, Nothing), Nothing, "FechaExpedicionFactura", New Object(-1) {}, Nothing, Nothing, Nothing))
			Dim tabla As String = Conversions.ToString(Comun.odbc.GetValorQuery(String.Format("SELECT TABLA FROM visCompTBAI WHERE NUMERO_FACTURA = '{0}' AND DateFormat(FECHA_FACTURA, 'dd-MM-yyyy') = '{1}'", arg, arg2)))
			Dim numero As String = Conversions.ToString(Comun.odbc.GetValorQuery(String.Format("SELECT NUMERO FROM visCompTBAI WHERE NUMERO_FACTURA = '{0}' AND DateFormat(FECHA_FACTURA, 'dd-MM-yyyy') = '{1}'", arg, arg2)))
			Return New CompraKarve() With {.Numero = numero, .Tabla = tabla}
		End Function

		' Token: 0x06000AB0 RID: 2736 RVA: 0x00013DA8 File Offset: 0x00011FA8
		Private Function BuscaNumeroFactura(xmlString As String) As String
			Dim pattern As String = "<NumFactura>(.*?)</NumFactura>"
			Dim matchCollection As MatchCollection = Regex.Matches(xmlString, pattern)
			Dim value As String
			Try
				For Each obj As Object In matchCollection
					Dim match As Match = CType(obj, Match)
					value = match.Groups(1).Value
					Dim flag As Boolean = Operators.CompareString(value, "", False) <> 0
					If flag Then
						Exit For
					End If
				Next
			Finally
				Dim enumerator As IEnumerator
				If TypeOf enumerator Is IDisposable Then
					TryCast(enumerator, IDisposable).Dispose()
				End If
			End Try
			Return value
		End Function

		' Token: 0x040015D7 RID: 5591
		Private _registro As RegistroLROE
	End Class
End Namespace
