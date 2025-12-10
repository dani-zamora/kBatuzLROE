Imports System
Imports System.IO
Imports System.IO.Compression
Imports Microsoft.VisualBasic.CompilerServices

Public Class GZip
	' Token: 0x0600001B RID: 27 RVA: 0x00002353 File Offset: 0x00000553
	Public Sub New(fiArchivo As FileInfo)
		Me._fiArchivo = fiArchivo
	End Sub

	' Token: 0x0600001C RID: 28 RVA: 0x00002364 File Offset: 0x00000564
	Public Function Comprimir() As FileInfo
		Dim result As FileInfo
		Using fileStream As FileStream = Me._fiArchivo.OpenRead()
			Dim flag As Boolean = (File.GetAttributes(Me._fiArchivo.FullName) And FileAttributes.Hidden) <> FileAttributes.Hidden And Operators.CompareString(Me._fiArchivo.Extension, ".gz", False) <> 0
			If flag Then
				Dim text As String = Me._fiArchivo.DirectoryName + Conversions.ToString(Path.DirectorySeparatorChar) + Me._fiArchivo.Name + ".gz"
				Using fileStream2 As FileStream = File.Create(text)
					Using gzipStream As GZipStream = New GZipStream(fileStream2, CompressionMode.Compress)
						fileStream.CopyTo(gzipStream)
					End Using
				End Using
				Dim fileInfo As FileInfo = New FileInfo(text)
				result = fileInfo
			End If
		End Using
		Return result
	End Function

	' Token: 0x0600001D RID: 29 RVA: 0x00002464 File Offset: 0x00000664
	Public Function DescomprimirGZIP(newFileName As String) As FileInfo
		Dim result As FileInfo
		Using fileStream As FileStream = Me._fiArchivo.OpenRead()
			Dim fullName As String = Me._fiArchivo.FullName
			Using fileStream2 As FileStream = File.Create(newFileName)
				Using gzipStream As GZipStream = New GZipStream(fileStream, CompressionMode.Decompress)
					gzipStream.CopyTo(fileStream2)
				End Using
			End Using
			Dim fileInfo As FileInfo = New FileInfo(newFileName)
			result = fileInfo
		End Using
		Return result
	End Function

	' Token: 0x0400000D RID: 13
	Private _fiArchivo As FileInfo
End Class
