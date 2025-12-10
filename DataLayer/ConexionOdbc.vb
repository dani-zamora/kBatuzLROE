Imports System
Imports System.Data
Imports System.Data.Odbc
Imports System.Runtime.CompilerServices

Namespace DataLayer
	' Token: 0x02000219 RID: 537
	Public Class ConexionOdbc
		' Token: 0x170004A2 RID: 1186
		' (get) Token: 0x06000A87 RID: 2695 RVA: 0x000115FC File Offset: 0x0000F7FC
		Public ReadOnly Property NombreOdbc As String
			Get
				Return Me._nombreOdbc
			End Get
		End Property

		' Token: 0x170004A3 RID: 1187
		' (get) Token: 0x06000A88 RID: 2696 RVA: 0x00011614 File Offset: 0x0000F814
		Public ReadOnly Property ConnectionString As String
			Get
				Return Me._connectionString
			End Get
		End Property

		' Token: 0x170004A4 RID: 1188
		' (get) Token: 0x06000A89 RID: 2697 RVA: 0x0001162C File Offset: 0x0000F82C
		Public ReadOnly Property Conexion As OdbcConnection
			Get
				Return Me._conexion
			End Get
		End Property

		' Token: 0x06000A8A RID: 2698 RVA: 0x00011644 File Offset: 0x0000F844
		Public Sub New(odbc As String)
			Me._nombreOdbc = odbc
			Me._connectionString = "DSN=" + odbc
			Me._conexion = New OdbcConnection(Me.ConnectionString)
			Me.Test()
		End Sub

		' Token: 0x06000A8B RID: 2699 RVA: 0x00011680 File Offset: 0x0000F880
		Public Sub Abrir()
			Try
				Dim flag As Boolean = Me._conexion.State = ConnectionState.Closed
				If flag Then
					Me._conexion.Open()
				End If
			Catch innerException As Exception
				Throw New Exception(String.Format("Error cerrando conexión con {0}", Comun.odbc), innerException)
			End Try
		End Sub

		' Token: 0x06000A8C RID: 2700 RVA: 0x000116E0 File Offset: 0x0000F8E0
		Public Sub Cerrar()
			Try
				Dim flag As Boolean = Me._conexion.State > ConnectionState.Closed
				If flag Then
					Me._conexion.Close()
				End If
			Catch innerException As Exception
				Throw New Exception(String.Format("Error cerrando conexión con {0}", Comun.odbc), innerException)
			End Try
		End Sub

		' Token: 0x06000A8D RID: 2701 RVA: 0x00011740 File Offset: 0x0000F940
		Public Function Test() As Boolean
			Dim result As Boolean
			Try
				Me.Abrir()
				result = True
			Catch innerException As Exception
				result = False
				Throw New Exception("No se pudo conectar con la base de datos", innerException)
			Finally
				Me.Cerrar()
			End Try
			Return result
		End Function

		' Token: 0x06000A8E RID: 2702 RVA: 0x0001179C File Offset: 0x0000F99C
		Public Function GetValorQuery(sqlString As String) As Object
			Dim result As Object
			Using odbcCommand As OdbcCommand = New OdbcCommand(sqlString, Me._conexion)
				Try
					Me.Abrir()
					Dim objectValue As Object = RuntimeHelpers.GetObjectValue(odbcCommand.ExecuteScalar())
					Dim flag As Boolean = objectValue IsNot Nothing AndAlso Not DBNull.Value.Equals(RuntimeHelpers.GetObjectValue(objectValue))
					If flag Then
						result = objectValue
					Else
						result = DBNull.Value
					End If
				Catch ex As Exception
					Throw New Exception(ex.Message)
				Finally
					Me.Cerrar()
				End Try
			End Using
			Return result
		End Function

		' Token: 0x06000A8F RID: 2703 RVA: 0x0001184C File Offset: 0x0000FA4C
		Public Sub FillDataSet(ByRef dt As DataSet, sqlString As String, Optional nombreTabla As String = Nothing)
			Try
				Me.Abrir()
				Dim odbcDataAdapter As OdbcDataAdapter = New OdbcDataAdapter(sqlString, Me._conexion)
				Dim flag As Boolean = nombreTabla <> Nothing
				If flag Then
					odbcDataAdapter.Fill(dt, nombreTabla)
				Else
					odbcDataAdapter.Fill(dt)
				End If
			Catch ex As Exception
				Throw ex
			Finally
				Me.Cerrar()
			End Try
		End Sub

		' Token: 0x06000A90 RID: 2704 RVA: 0x000118C4 File Offset: 0x0000FAC4
		Public Function GetCommand(sqlString As String) As OdbcCommand
			Return New OdbcCommand(sqlString, Me._conexion)
		End Function

		' Token: 0x06000A91 RID: 2705 RVA: 0x000118E4 File Offset: 0x0000FAE4
		Public Sub ExecuteCommand(cmd As OdbcCommand)
			Try
				Me.Abrir()
				cmd.ExecuteNonQuery()
			Catch ex As Exception
				Throw New Exception(ex.Message)
			Finally
				Me.Cerrar()
			End Try
		End Sub

		' Token: 0x040015CC RID: 5580
		Private _nombreOdbc As String

		' Token: 0x040015CD RID: 5581
		Private _connectionString As String

		' Token: 0x040015CE RID: 5582
		Private _conexion As OdbcConnection
	End Class
End Namespace
