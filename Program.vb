Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Runtime.CompilerServices
Imports System.Threading
Imports kBatuzLROE.DataLayer
Imports kBatuzLROE.My
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices

Module Program
	Private nombreOdbc As String
	Private empresa As String
	Private factura As String
	Private ejercicio As String
	Private trimestreConsulta As Trimestre
	Private fechaDesde As DateTime
	Private fechaHasta As DateTime
	Private param3 As String
	Private consultaLROE As Boolean
	Private soloFacturasEmitidas As Boolean
	Private soloFacturasRecibidas As Boolean


	' Token: 0x06000AB1 RID: 2737 RVA: 0x00013E44 File Offset: 0x00012044
	Private Sub getArgumentos(args As String())
		Try
			Dim flag As Boolean = args.Count <> 3 And args.Count <> 4
			If flag Then
				Throw New Exception("Número de parámetros incorrecto. Se esperaban 3: ODBC, EMPRESA, {TRIMESTRE o FACTURA}")
			End If
			nombreOdbc = args(0)
			empresa = args(1)
			param3 = args(2)
			Dim flag2 As Boolean = args.Count = 4
			If flag2 Then
				consultaLROE = (Operators.CompareString(args(3).ToString(), "/C", False) = 0)
				soloFacturasEmitidas = (Operators.CompareString(args(3).ToString(), "/FE", False) = 0)
				soloFacturasRecibidas = (Operators.CompareString(args(3).ToString(), "/FR", False) = 0)
			End If
			Dim count As Integer = args.Count
			If count - 3 <= 1 Then
				trimestreConsulta = New Trimestre(param3)
				Dim formatoIncorrecto As Boolean = trimestreConsulta.FormatoIncorrecto
				If formatoIncorrecto Then
					factura = param3
				End If
			End If
		Catch innerException As Exception
			Throw New Exception("Error en parámetros", innerException)
		End Try
	End Sub

	' Token: 0x06000AB2 RID: 2738 RVA: 0x00013FDC File Offset: 0x000121DC
	<MethodImpl(MethodImplOptions.NoInlining Or MethodImplOptions.NoOptimization)>
	Private Sub Consulta(ot As ObligadoTributario)
		Dim instance As Object = New LROE_Consulta_240_1_2(ot, trimestreConsulta)
		NewLateBinding.LateCall(instance, Nothing, "EnviarLROE", New Object(-1) {}, Nothing, Nothing, Nothing, True)
		Interaction.MsgBox(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance, Nothing, "TextoResultado", New Object(-1) {}, Nothing, Nothing, Nothing)), MsgBoxStyle.Information, Nothing)
		instance = New LROE_Consulta_240_1_1(ot, trimestreConsulta)
		NewLateBinding.LateCall(instance, Nothing, "EnviarLROE", New Object(-1) {}, Nothing, Nothing, Nothing, True)
		Interaction.MsgBox(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance, Nothing, "TextoResultado", New Object(-1) {}, Nothing, Nothing, Nothing)), MsgBoxStyle.Information, Nothing)
		ProjectData.EndApp()
	End Sub

	' Token: 0x06000AB3 RID: 2739 RVA: 0x0001407C File Offset: 0x0001227C
	<STAThread()>
	<MethodImpl(MethodImplOptions.NoInlining Or MethodImplOptions.NoOptimization)>
	Sub Main(args As String())
		Dim cultureInfo As CultureInfo = New CultureInfo("es-ES")
		cultureInfo.NumberFormat.CurrencyDecimalSeparator = "."
		cultureInfo.NumberFormat.NumberDecimalSeparator = "."
		Thread.CurrentThread.CurrentCulture = cultureInfo
		Try
			Dim log As Comun.Log = New Comun.Log()
			getArgumentos(args)
			Comun.odbc = New ConexionOdbc(nombreOdbc)
			log.NewLine(String.Format("Conexión con base de datos {0}: OK", nombreOdbc))
			Dim obligadoTributarioDB As ObligadoTributarioDB = New ObligadoTributarioDB(empresa)
			Dim obligadoTributario As ObligadoTributario = obligadoTributarioDB.GetObligadoTributario()
			Dim flag As Boolean = CDbl(obligadoTributario.Hacienda) <> Conversions.ToDouble("1")
			If flag Then
				Throw New Exception("El Campo Hacienda en Configuración tiene que ser ""Vizcaya"" ")
			End If
			log.NewLine(String.Format("Carga de datos de {0}: OK", obligadoTributario.NombreRazon))
			Dim flag2 As Boolean = consultaLROE
			Dim envios As List(Of EnvioLROE_)
			If flag2 Then
				Consulta(obligadoTributario)
			Else
				Dim envioLROEDB As EnvioLROEDB = New EnvioLROEDB(obligadoTributario, trimestreConsulta, factura, soloFacturasEmitidas, soloFacturasRecibidas)
				envios = envioLROEDB.Envios
				Dim flag3 As Boolean = envios.Count = 0
				If flag3 Then
					log.NewLine("No hay datos para envío")
					Return
				End If
				log.NewLine("Carga de datos de envíos al LROE: OK")
			End If
			Try
				For Each obj As Object In envios
					CType(obj, EnvioLROE_).EnviarLROE()
					Dim flag4 As Boolean = CType(obj, EnvioLROE_).ErrorEnvio
					Dim flag5 As Boolean = Not flag4
					If flag5 Then
						Dim flag6 As Boolean = CType(obj, EnvioLROE_).Registro.RespuestaLROE IsNot Nothing
						If flag6 Then
							Dim flag7 As Boolean = Operators.CompareString(CType(obj, EnvioLROE_).Registro.RespuestaLROE.TipoRespuesta, "Incorrecto", False) = 0 And Operators.CompareString(CType(obj, EnvioLROE_).Registro.RespuestaLROE.CodigoRespuesta, "B4_1000002", False) <> 0
							flag4 = flag7
						End If
					End If
					Dim flag8 As Boolean = flag4
					If flag8 Then
						Dim innerException As Exception = New Exception(CType(obj, EnvioLROE_).TextoResultado)
						Throw New Exception("Error de envío", innerException)
					End If
				Next
			Finally
				Dim enumerator As List(Of EnvioLROE_).Enumerator
				CType(enumerator, IDisposable).Dispose()
			End Try
			log.NewLine("Envío de modelo: OK")
			Dim text As String
			Try
				For Each obj2 As Object In envios
					text = text + vbCrLf & "-------------------------------------" & vbCrLf + CType(obj2, EnvioLROE_).TextoResultado + vbCrLf
				Next
			Finally
				Dim enumerator2 As List(Of EnvioLROE_).Enumerator
				CType(enumerator2, IDisposable).Dispose()
			End Try
			Interaction.MsgBox(text, MsgBoxStyle.Information, Nothing)
		Catch ex As Exception
			Dim text2 As String = ex.Message
			Dim flag9 As Boolean = ex.InnerException IsNot Nothing
			If flag9 Then
				text2 = text2 + ":" & vbCrLf & vbCrLf + ex.InnerException.Message
			End If
			Dim log As New Comun.Log
			log.NewLine(text2)
			Interaction.MsgBox(Strings.Trim(text2), MsgBoxStyle.Critical, Nothing)
		Finally
			ProjectData.EndApp()
		End Try
	End Sub


End Module
