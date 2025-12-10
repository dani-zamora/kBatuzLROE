Imports System
Imports System.Collections
Imports System.IO
Imports System.Net.Mime.MediaTypeNames
Imports System.Reflection
Imports kBatuzLROE.DataLayer
Imports kBatuzLROE.My
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices

' Token: 0x02000217 RID: 535
Public Module Comun
	' Token: 0x06000A80 RID: 2688 RVA: 0x00010F44 File Offset: 0x0000F144
	Public Function GetDirectorioTemporales() As String
		Dim directoryName As String = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)
		Dim text As String = Path.Combine(directoryName, "Temp")
		Dim flag As Boolean = Not Directory.Exists(text)
		If flag Then
			Directory.CreateDirectory(text)
		End If
		Return text
	End Function

	' Token: 0x06000A81 RID: 2689 RVA: 0x00010F8C File Offset: 0x0000F18C
	Public Function GetEnumVal(sValor As String, oTipo As Type) As Object
		Dim values As Array = [Enum].GetValues(oTipo)
		Try
			For Each value As Object In values
				Dim text As String = Conversions.ToString(value)
				Dim flag As Boolean = Operators.CompareString(sValor, NewLateBinding.LateIndexGet(values, New Object() {text}, Nothing).ToString(), False) = 0
				If flag Then
					Return Strings.Replace(NewLateBinding.LateIndexGet(values, New Object() {text}, Nothing).ToString(), "Item", "", 1, -1, CompareMethod.Binary)
				End If
			Next
		Finally
			Dim enumerator As IEnumerator
			If TypeOf enumerator Is IDisposable Then
				TryCast(enumerator, IDisposable).Dispose()
			End If
		End Try
		Return Nothing
	End Function

	' Token: 0x06000A82 RID: 2690 RVA: 0x00011040 File Offset: 0x0000F240
	Public Function GetEnum(sValor As String, oTipo As Type) As Object
		Dim values As Array = [Enum].GetValues(oTipo)
		Try
			For Each value As Object In values
				Dim text As String = Conversions.ToString(value)
				Dim flag As Boolean = Operators.CompareString(sValor, NewLateBinding.LateIndexGet(values, New Object() {text}, Nothing).ToString(), False) = 0
				If flag Then
					Return text
				End If
			Next
		Finally
			Dim enumerator As IEnumerator
			If TypeOf enumerator Is IDisposable Then
				TryCast(enumerator, IDisposable).Dispose()
			End If
		End Try
		Return Nothing
	End Function

	' Token: 0x040015CA RID: 5578
	Public odbc As ConexionOdbc

	' Token: 0x0200022E RID: 558
	Public Class Log
		' Token: 0x170004C2 RID: 1218
		' (get) Token: 0x06000AE8 RID: 2792 RVA: 0x00014B50 File Offset: 0x00012D50
		Public ReadOnly Property LogPath As String
			Get
				Return Me._logPath
			End Get
		End Property

		' Token: 0x170004C3 RID: 1219
		' (get) Token: 0x06000AE9 RID: 2793 RVA: 0x00014B68 File Offset: 0x00012D68
		Public ReadOnly Property LogFileName As String
			Get
				Return Me._logFileName
			End Get
		End Property

		' Token: 0x170004C4 RID: 1220
		' (get) Token: 0x06000AEA RID: 2794 RVA: 0x00014B80 File Offset: 0x00012D80
		Public ReadOnly Property LogText As String
			Get
				Return Me._logText
			End Get
		End Property

		' Token: 0x06000AEB RID: 2795 RVA: 0x00014B98 File Offset: 0x00012D98
		Public Sub New()
			Me.SetLogPath("")
			Me.SetLogFileName("")
		End Sub

		' Token: 0x06000AEC RID: 2796 RVA: 0x00014BBA File Offset: 0x00012DBA
		Public Sub New(path As String)
			Me.SetLogPath(path)
			Me.SetLogFileName("")
		End Sub

		' Token: 0x06000AED RID: 2797 RVA: 0x00014BD8 File Offset: 0x00012DD8
		Public Sub New(path As String, fileName As String)
			Me.SetLogPath(path)
			Me.SetLogFileName(fileName)
		End Sub

		' Token: 0x06000AEE RID: 2798 RVA: 0x00014BF4 File Offset: 0x00012DF4
		Private Sub SetLogPath(Optional path As String = "")
			Dim flag As Boolean = Operators.CompareString(path, "", False) <> 0
			If flag Then
				Dim flag2 As Boolean = Not Directory.Exists(path)
				If flag2 Then
					Throw New Exception(String.Format("La carpeta {0} no existe o no es accesible", path))
				End If
				Me._logPath = path
			Else
				'Me._logPath = Application.Info.DirectoryPath
				Me._logPath = IO.Path.GetDirectoryName(Environment.ProcessPath)
			End If
			End Sub

			' Token: 0x06000AEF RID: 2799 RVA: 0x00014C58 File Offset: 0x00012E58
			Private Sub SetLogFileName(Optional logFileName As String = "")
				Dim flag As Boolean = Operators.CompareString(logFileName, "", False) <> 0
				If flag Then
					Me._logFileName = String.Format("{0}", logFileName)
				Else
					Me._logFileName = "LROE_Log"
				End If
				Me._logFileName = String.Format("{0}_{1} - {2}.log", Me._logFileName, DateTime.Now.ToString("yyyyMMdd"), DateTime.Now.ToString("hhmmss"))
			End Sub

			' Token: 0x06000AF0 RID: 2800 RVA: 0x00014CD4 File Offset: 0x00012ED4
			Public Sub NewLine(text As String)
				text = String.Format("{0} {1}: {2}", DateTime.Now.ToString("dd/MM/yyyy"), DateTime.Now.ToString("hh:mm:ss"), text)
				Dim flag As Boolean = Operators.CompareString(Me._logText, "", False) <> 0
				If flag Then
					Me._logText += vbCrLf
				End If
				Me._logText += text
				Console.Out.WriteLine(text)
			End Sub

			' Token: 0x04001610 RID: 5648
			Private _logPath As String

			' Token: 0x04001611 RID: 5649
			Private _logFileName As String

			' Token: 0x04001612 RID: 5650
			Private _logText As String
		End Class
	End Module
