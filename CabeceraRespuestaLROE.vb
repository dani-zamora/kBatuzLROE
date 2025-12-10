Imports System
Imports System.Collections.Generic
Imports Microsoft.VisualBasic.CompilerServices

' Token: 0x02000008 RID: 8
Public Class CabeceraRespuestaLROE
		' Token: 0x1700000A RID: 10
		' (get) Token: 0x06000010 RID: 16 RVA: 0x000021D7 File Offset: 0x000003D7
		' (set) Token: 0x06000011 RID: 17 RVA: 0x000021E1 File Offset: 0x000003E1
		Public Property Identificativo As String

		' Token: 0x1700000B RID: 11
		' (get) Token: 0x06000012 RID: 18 RVA: 0x000021EA File Offset: 0x000003EA
		' (set) Token: 0x06000013 RID: 19 RVA: 0x000021F4 File Offset: 0x000003F4
		Public Property MensajeRespuesta As String

		' Token: 0x1700000C RID: 12
		' (get) Token: 0x06000014 RID: 20 RVA: 0x000021FD File Offset: 0x000003FD
		' (set) Token: 0x06000015 RID: 21 RVA: 0x00002207 File Offset: 0x00000407
		Public Property CodigoRespuesta As String

		' Token: 0x1700000D RID: 13
		' (get) Token: 0x06000016 RID: 22 RVA: 0x00002210 File Offset: 0x00000410
		' (set) Token: 0x06000017 RID: 23 RVA: 0x0000221A File Offset: 0x0000041A
		Public Property NumeroRegistro As String

		' Token: 0x1700000E RID: 14
		' (get) Token: 0x06000018 RID: 24 RVA: 0x00002223 File Offset: 0x00000423
		' (set) Token: 0x06000019 RID: 25 RVA: 0x0000222D File Offset: 0x0000042D
		Public Property TipoRespuesta As String

		' Token: 0x0600001A RID: 26 RVA: 0x00002238 File Offset: 0x00000438
		Public Sub New(headersString As String)
			Dim list As List(Of KeyValuePair(Of String, String)) = New List(Of KeyValuePair(Of String, String))()
			Dim array As String() = headersString.Split(New Char() {vbCr})
			For Each text As String In array
				Dim num As Integer = text.IndexOf(":"c)
				Dim flag As Boolean = num >= 0
				If flag Then
					Dim left As String = text.Substring(0, num).Trim()
					Dim text2 As String = text.Substring(num + 1).Trim()
					If Operators.CompareString(left, "eus-bizkaia-n3-identificativo", False) <> 0 Then
						If Operators.CompareString(left, "eus-bizkaia-n3-mensaje-respuesta", False) <> 0 Then
							If Operators.CompareString(left, "eus-bizkaia-n3-codigo-respuesta", False) <> 0 Then
								If Operators.CompareString(left, "eus-bizkaia-n3-numero-registro", False) <> 0 Then
									If Operators.CompareString(left, "eus-bizkaia-n3-tipo-respuesta", False) = 0 Then
										Me.TipoRespuesta = text2
									End If
								Else
									Me.NumeroRegistro = text2
								End If
							Else
								Me.CodigoRespuesta = text2
							End If
						Else
							Me.MensajeRespuesta = text2
						End If
					Else
						Me.Identificativo = text2
					End If
				End If
			Next
		End Sub
	End Class
