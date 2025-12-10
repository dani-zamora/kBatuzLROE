Imports System
Imports System.Data
Imports System.Data.Odbc
Imports System.Text.RegularExpressions
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices

Namespace DataLayer
	' Token: 0x0200021C RID: 540
	Public Class ObligadoTributarioDB
		' Token: 0x06000A9D RID: 2717 RVA: 0x000128AF File Offset: 0x00010AAF
		Public Sub New(idEmpresa As String)
			Me._emp = idEmpresa
		End Sub

		' Token: 0x06000A9E RID: 2718 RVA: 0x000128C0 File Offset: 0x00010AC0
		Public Function GetObligadoTributario() As ObligadoTributario
			Dim result As ObligadoTributario = New ObligadoTributario()
			Dim selectCommandText As String = "SELECT NIF, RAZON, NOMBRE_PF, APELLIDO1_PF, APELLIDO2_PF, NOMBRE_PF, CERT_FAC_RUTA, CERT_FAC_PASS, HACIENDA_TBAI, ENTORNO_TBAI, FINI_TBAI, FFIN_TBAI" & vbCrLf & "                                  FROM CONFI_EMP WHERE EMPRESA = '" + Me._emp + "'"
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
				result = Me.getMaquinaFromDataRow(dataTable.Rows(0))
			End If
			Return result
		End Function

		' Token: 0x06000A9F RID: 2719 RVA: 0x00012974 File Offset: 0x00010B74
		Private Function getMaquinaFromDataRow(dr As DataRow) As ObligadoTributario
			Dim obligadoTributario As ObligadoTributario = New ObligadoTributario()
			Dim obligadoTributario2 As ObligadoTributario = obligadoTributario
			obligadoTributario2.Empresa = Me._emp
			obligadoTributario2.Hacienda = Conversions.ToInteger(dr("HACIENDA_TBAI").ToString())
			obligadoTributario2.Test = Conversions.ToBoolean(Interaction.IIf(Operators.ConditionalCompareObjectEqual(dr("ENTORNO_TBAI"), 0, False), True, False))
			obligadoTributario2.Nif = Me.FormatNif(dr("NIF").ToString())
			obligadoTributario2.RutaCertificado = dr("CERT_FAC_RUTA").ToString()
			obligadoTributario2.PassCertificado = dr("CERT_FAC_PASS").ToString()
			Dim flag As Boolean = Me.EsPersonaFisica(obligadoTributario2.Nif)
			If flag Then
				obligadoTributario2.Persona = obligadoTributario.TipoPersona.personafisica
				obligadoTributario2.NombreRazon = dr("NOMBRE_PF").ToString()
				obligadoTributario2.Apellido1 = dr("APELLIDO1_PF").ToString()
				obligadoTributario2.Apellido1 = dr("APELLIDO2_PF").ToString()
				obligadoTributario2.Modelo = obligadoTributario.ModeloHacienda.modelo240
			Else
				obligadoTributario2.Persona = obligadoTributario.TipoPersona.personajuridica
				obligadoTributario2.NombreRazon = dr("RAZON").ToString()
				obligadoTributario2.Modelo = obligadoTributario.ModeloHacienda.modelo240
			End If
			Return obligadoTributario
		End Function

		' Token: 0x06000AA0 RID: 2720 RVA: 0x00012ACC File Offset: 0x00010CCC
		Private Function FormatNif(nif As String) As String
			nif = Strings.Replace(nif, " ", "", 1, -1, CompareMethod.Binary)
			nif = Strings.Replace(nif, "-", "", 1, -1, CompareMethod.Binary)
			nif = Strings.Replace(nif, ".", "", 1, -1, CompareMethod.Binary)
			nif = Strings.Replace(nif, ",", "", 1, -1, CompareMethod.Binary)
			Return nif
		End Function

		' Token: 0x06000AA1 RID: 2721 RVA: 0x00012B34 File Offset: 0x00010D34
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
