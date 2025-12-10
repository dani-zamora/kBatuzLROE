Imports System
Imports System.Data
Imports System.Data.Odbc
Imports System.Text.RegularExpressions
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices

Namespace DataLayer

	Public Class ObligadoTributarioDB

		Public Sub New(idEmpresa As String)
			Me._emp = idEmpresa
		End Sub

		Public Function GetObligadoTributario() As ObligadoTributario
			Dim result As ObligadoTributario = New ObligadoTributario()
			Dim selectCommandText As String = "SELECT NIF, RAZON, NOMBRE_PF, APELLIDO1_PF, APELLIDO2_PF, NOMBRE_PF, CERT_FAC_RUTA, CERT_FAC_PASS, HACIENDA_TBAI, ENTORNO_TBAI, FINI_TBAI, FFIN_TBAI, ID_CERT_TICKETBAI, CERT_PEM, CLAVE_PRIVADA_PEM" & vbCrLf &
											  "FROM CONFI_EMP CE LEFT OUTER JOIN CLAVES_CERT CC ON CE.ID_CERT_TICKETBAI = CC.ID " & vbCrLf &
											  "WHERE EMPRESA = '" + Me._emp + "'"
			Dim odbcDataAdapter As OdbcDataAdapter = New OdbcDataAdapter(selectCommandText, Comun.odbc.Conexion)
			Dim dataTable As DataTable = New DataTable()
			Try
				odbcDataAdapter.Fill(dataTable)
			Catch ex As Exception
				Console.WriteLine(ex.Message)
				Return Nothing
			End Try
			Dim flag As Boolean = dataTable.Rows.Count >= 1
			If flag Then
				result = Me.getObligadoTributarioFromDataRow(dataTable.Rows(0))
			End If
			Return result
		End Function

		Private Function getObligadoTributarioFromDataRow(dr As DataRow) As ObligadoTributario
			Dim obligadoTributario As ObligadoTributario = New ObligadoTributario()

			With obligadoTributario
				.Empresa = Me._emp
				.Hacienda = Conversions.ToInteger(dr("HACIENDA_TBAI").ToString())
				.Test = Conversions.ToBoolean(Interaction.IIf(Operators.ConditionalCompareObjectEqual(dr("ENTORNO_TBAI"), 0, False), True, False))
				.Nif = Me.FormatNif(dr("NIF").ToString())
				.RutaCertificado = dr("CERT_FAC_RUTA").ToString()
				.PassCertificado = dr("CERT_FAC_PASS").ToString()

				.CertificadoPem = dr("CERT_PEM").ToString()
				.ClavePrivadaPem = dr("CLAVE_PRIVADA_PEM").ToString()

				If EsPersonaFisica(.Nif) Then
					.Persona = ObligadoTributario.TipoPersona.personafisica
					.NombreRazon = dr("NOMBRE_PF").ToString()
					.Apellido1 = dr("APELLIDO1_PF").ToString()
					.Apellido1 = dr("APELLIDO2_PF").ToString()
					.Modelo = ObligadoTributario.ModeloHacienda.modelo240
				Else
					.Persona = ObligadoTributario.TipoPersona.personajuridica
					.NombreRazon = dr("RAZON").ToString()
					.Modelo = ObligadoTributario.ModeloHacienda.modelo240
				End If
			End With
			Return obligadoTributario
		End Function

		Private Function FormatNif(nif As String) As String
			nif = Strings.Replace(nif, " ", "", 1, -1, CompareMethod.Binary)
			nif = Strings.Replace(nif, "-", "", 1, -1, CompareMethod.Binary)
			nif = Strings.Replace(nif, ".", "", 1, -1, CompareMethod.Binary)
			nif = Strings.Replace(nif, ",", "", 1, -1, CompareMethod.Binary)
			Return nif
		End Function

		Private Function EsPersonaFisica(nif As String) As Boolean
			Dim text As String = "TRWAGMYFPDXBNJZSQVHLCKE"
			Dim c As Char = nif(0)
			Dim flag As Boolean = Not Regex.IsMatch(nif, "^[XYZ0-9][0-9]{7}[TRWAGMYFPDXBNJZSQVHLCKE]$")
			If flag Then
			End If
			Dim flag2 As Boolean = Char.IsLetter(c)
			Dim result As Boolean
			If flag2 Then
				Dim num As Integer = Integer.Parse(nif.Substring(1, 7))
				Dim c2 As Char = text(num Mod 23)
				Dim c3 As Char = nif(8)
				result = (c2 = c3)
			Else
				result = True
			End If
			Return result
		End Function

		' Token: 0x040015D4 RID: 5588
		Private _emp As String
	End Class
End Namespace
