Imports System
Imports System.Text.RegularExpressions
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices

' Token: 0x0200020F RID: 527
Public Class Trimestre
		' Token: 0x17000481 RID: 1153
		' (get) Token: 0x06000A38 RID: 2616 RVA: 0x00010884 File Offset: 0x0000EA84
		Public ReadOnly Property Ejercicio As String
			Get
				Return Me._ejercicio
			End Get
		End Property

		' Token: 0x17000482 RID: 1154
		' (get) Token: 0x06000A39 RID: 2617 RVA: 0x0001089C File Offset: 0x0000EA9C
		Friend ReadOnly Property Trimestre As Trimestre.TrimestreEnum
			Get
				Return Me._trimestre
			End Get
		End Property

		' Token: 0x17000483 RID: 1155
		' (get) Token: 0x06000A3A RID: 2618 RVA: 0x000108B4 File Offset: 0x0000EAB4
		Public ReadOnly Property FechaDesde As DateTime
			Get
				Return Me._fechaDesde
			End Get
		End Property

		' Token: 0x17000484 RID: 1156
		' (get) Token: 0x06000A3B RID: 2619 RVA: 0x000108CC File Offset: 0x0000EACC
		Public ReadOnly Property FechaHasta As DateTime
			Get
				Return Me._fechaHasta
			End Get
		End Property

		' Token: 0x17000485 RID: 1157
		' (get) Token: 0x06000A3C RID: 2620 RVA: 0x000108E4 File Offset: 0x0000EAE4
		Public ReadOnly Property FormatoIncorrecto As Boolean
			Get
				Return Me._formatoIncorrecto
			End Get
		End Property

		' Token: 0x17000486 RID: 1158
		' (get) Token: 0x06000A3D RID: 2621 RVA: 0x000108FC File Offset: 0x0000EAFC
		' (set) Token: 0x06000A3E RID: 2622 RVA: 0x00010914 File Offset: 0x0000EB14
		Public Property TrimestreString As String
			Get
				Return Me._trimestreString
			End Get
			Set(value As String)
				Me._trimestreString = value
			End Set
		End Property

		' Token: 0x06000A3F RID: 2623 RVA: 0x0001091E File Offset: 0x0000EB1E
		Public Sub New()
		End Sub

		' Token: 0x06000A40 RID: 2624 RVA: 0x00010928 File Offset: 0x0000EB28
		Public Overrides Function ToString() As String
			Return Me._trimestreString
		End Function

		' Token: 0x06000A41 RID: 2625 RVA: 0x00010940 File Offset: 0x0000EB40
		Public Sub New(trimestreExpReg As String)
			Dim flag As Boolean = Regex.IsMatch(trimestreExpReg, "^\d{4}T[1-4]$")
			If flag Then
				Me._trimestreString = trimestreExpReg
				Me._ejercicio = Strings.Left(trimestreExpReg, 4)
				Dim left As String = Strings.Right(trimestreExpReg, 2)
				If Operators.CompareString(left, "T1", False) <> 0 Then
					If Operators.CompareString(left, "T2", False) <> 0 Then
						If Operators.CompareString(left, "T3", False) <> 0 Then
							If Operators.CompareString(left, "T4", False) <> 0 Then
								Me._formatoIncorrecto = True
							Else
								Me._trimestre = kBatuzLROE.Trimestre.TrimestreEnum.T4
								Me._fechaDesde = DateAndTime.DateValue(Me._ejercicio + "-10-01")
								Me._fechaHasta = DateAndTime.DateValue(Me._ejercicio + "-12-31")
							End If
						Else
							Me._trimestre = kBatuzLROE.Trimestre.TrimestreEnum.T3
							Me._fechaDesde = DateAndTime.DateValue(Me._ejercicio + "-07-01")
							Me._fechaHasta = DateAndTime.DateValue(Me._ejercicio + "-09-30")
						End If
					Else
						Me._trimestre = kBatuzLROE.Trimestre.TrimestreEnum.T2
						Me._fechaDesde = DateAndTime.DateValue(Me._ejercicio + "-04-01")
						Me._fechaHasta = DateAndTime.DateValue(Me._ejercicio + "-06-30")
					End If
				Else
					Me._trimestre = kBatuzLROE.Trimestre.TrimestreEnum.T1
					Me._fechaDesde = DateAndTime.DateValue(Me._ejercicio + "-01-01")
					Me._fechaHasta = DateAndTime.DateValue(Me._ejercicio + "-03-31")
				End If
			Else
				Me._formatoIncorrecto = True
			End If
		End Sub

		' Token: 0x040015A9 RID: 5545
		Private _ejercicio As String

		' Token: 0x040015AA RID: 5546
		Private _trimestre As Trimestre.TrimestreEnum

		' Token: 0x040015AB RID: 5547
		Private _fechaDesde As DateTime

		' Token: 0x040015AC RID: 5548
		Private _fechaHasta As DateTime

		' Token: 0x040015AD RID: 5549
		Private _formatoIncorrecto As Boolean

		' Token: 0x040015AE RID: 5550
		Private _trimestreString As String

		' Token: 0x040015AF RID: 5551
		Private Const patronExpReg As String = "^\d{4}T[1-4]$"

		' Token: 0x02000228 RID: 552
		Friend Enum TrimestreEnum
			' Token: 0x040015F9 RID: 5625
			T1
			' Token: 0x040015FA RID: 5626
			T2
			' Token: 0x040015FB RID: 5627
			T3
			' Token: 0x040015FC RID: 5628
			T4
		End Enum
	End Class
