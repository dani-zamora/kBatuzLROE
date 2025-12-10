Imports System
Imports System.Collections.Generic
Imports kBatuzLROE.ApiLROE
Imports kBatuzLROE.DataLayer
Imports kBatuzLROE.LROE_240_1_1_FE_CSG_AltaReq
Imports kBatuzLROE.LROE_240_1_1_FE_CSG_AltaRes
Imports kBatuzLROE.LROE_240_1_1_FE_CSG_AnuReq
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices
Imports Newtonsoft.Json

' Token: 0x02000208 RID: 520
Public Class Modelo240
		Inherits ModeloHacienda

		' Token: 0x17000471 RID: 1137
		' (get) Token: 0x06000A1B RID: 2587 RVA: 0x0001008C File Offset: 0x0000E28C
		Public ReadOnly Property ObligadoTributario As ObligadoTributario
			Get
				Return Me._obligadoTributario
			End Get
		End Property

		' Token: 0x17000472 RID: 1138
		' (get) Token: 0x06000A1C RID: 2588 RVA: 0x000100A4 File Offset: 0x0000E2A4
		Public ReadOnly Property Envios As List(Of EnvioLROE)
			Get
				Return Me._envios
			End Get
		End Property

		' Token: 0x17000473 RID: 1139
		' (get) Token: 0x06000A1D RID: 2589 RVA: 0x000100BC File Offset: 0x0000E2BC
		Public ReadOnly Property Altas240 As List(Of Modelo240.AltaModelo240)
			Get
				Return Me._altas240
			End Get
		End Property

		' Token: 0x06000A1E RID: 2590 RVA: 0x000100D4 File Offset: 0x0000E2D4
		Public Sub New(obligadoTributario As ObligadoTributario)
			Me._obligadoTributario = obligadoTributario
		End Sub

		' Token: 0x06000A1F RID: 2591 RVA: 0x000100E8 File Offset: 0x0000E2E8
		Public Sub New(obligadoTributario As ObligadoTributario, envios As List(Of EnvioLROE))
			Me._obligadoTributario = obligadoTributario
			Me._envios = envios
			Me._altas240 = New List(Of Modelo240.AltaModelo240)()
			Try
				For Each envioLROE As EnvioLROE In envios
					Dim item As Modelo240.AltaModelo240 = New Modelo240.AltaModelo240(CType(envioLROE, AltaLROE))
					Me._altas240.Add(item)
				Next
			Finally
				Dim enumerator As List(Of EnvioLROE).Enumerator
				CType(enumerator, IDisposable).Dispose()
			End Try
		End Sub

		' Token: 0x06000A20 RID: 2592 RVA: 0x00010170 File Offset: 0x0000E370
		Public Sub ConsultaModelo()
		End Sub

		' Token: 0x06000A21 RID: 2593 RVA: 0x00010174 File Offset: 0x0000E374
		Public Sub EnviarModelo()
			Try
				For Each altaModelo As Modelo240.AltaModelo240 In Me._altas240
					altaModelo.EnviarLROE()
				Next
			Finally
				Dim enumerator As List(Of Modelo240.AltaModelo240).Enumerator
				CType(enumerator, IDisposable).Dispose()
			End Try
		End Sub

		' Token: 0x06000A22 RID: 2594 RVA: 0x000101CC File Offset: 0x0000E3CC
		Public Function GetResultado() As String
			Dim text As String = " RESULTADO DEL ENVÍO " & vbCrLf & "---------------------------------" & vbCrLf & vbCrLf
			Try
				For Each altaModelo As Modelo240.AltaModelo240 In Me.Altas240
					Dim text2 As String = Conversions.ToString(Interaction.IIf(altaModelo.Envio.ObligadoTributario.Test, " ** PRUEBAS **", ""))
					Dim tipoEnvio As Object = altaModelo.Envio.TipoEnvio
					Dim flag As Boolean = Operators.ConditionalCompareObjectEqual(tipoEnvio, AltaLROE.TipoEnvioAltaLROEEnum.Alta, False)
					If flag Then
						text += String.Format("Tipo de envío: ALTA Modelo 240 ({0} registros){1}{2}{3}", New Object() {altaModelo.Envio.Apuntes.Count, text2, vbCrLf, vbCrLf})
					Else
						flag = Operators.ConditionalCompareObjectEqual(tipoEnvio, AltaLROE.TipoEnvioAltaLROEEnum.Modificacion, False)
						If flag Then
							text += String.Format("Tipo de envío: MODIFICACIÓN  Modelo 240 ({0} registros){1}{2}{3}", New Object() {altaModelo.Envio.Apuntes.Count, text2, vbCrLf, vbCrLf})
						Else
							flag = Operators.ConditionalCompareObjectEqual(tipoEnvio, AltaLROE.TipoEnvioAltaLROEEnum.Correccion, False)
							If flag Then
								text += String.Format("Tipo de envío: CORRECCIÓN  Modelo 240 ({0} registros){1}{2}{3}", New Object() {altaModelo.Envio.Apuntes.Count, text2, vbCrLf, vbCrLf})
							End If
						End If
					End If
					Dim flag2 As Boolean = altaModelo.Registro.RespuestaLROE IsNot Nothing
					If flag2 Then
						Dim respuestaLROE As CabeceraRespuestaLROE = altaModelo.Registro.RespuestaLROE
						text += String.Format("Id Envío:{0}{1}{2}{3}", New Object() {vbCrLf, respuestaLROE.Identificativo, vbCrLf, vbCrLf})
						text += String.Format("Estado:{0}{1}{2}{3}", New Object() {vbCrLf, respuestaLROE.TipoRespuesta, vbCrLf, vbCrLf})
						text += String.Format("Respuesta:{0}{1}:{2}{3}{4}", New Object() {vbCrLf, respuestaLROE.CodigoRespuesta, respuestaLROE.MensajeRespuesta, vbCrLf, vbCrLf})
					Else
						Dim flag3 As Boolean = altaModelo.Registro.DatosErrorEnvio IsNot Nothing
						If flag3 Then
							Dim datosErrorEnvio As ErrorEnvio = altaModelo.Registro.DatosErrorEnvio
							text += String.Format("** ERROR DE ENVÍO **{0}{1}", vbCrLf, vbCrLf)
							text += String.Format("Estado:{0}{1}: {2}{3}{4}", New Object() {vbCrLf, datosErrorEnvio.Status, datosErrorEnvio.StatusDescripcion, vbCrLf, vbCrLf})
							text += String.Format("Descripción:{0}{1}{2}{3}", New Object() {vbCrLf, datosErrorEnvio.Descripcion, vbCrLf, vbCrLf})
							text += String.Format("Datos:{0}{1}{2}{3}", New Object() {vbCrLf, datosErrorEnvio.Datos, vbCrLf, vbCrLf})
						End If
					End If
					text += String.Format("---------------------------------{0}{1}", vbCrLf, vbCrLf)
				Next
			Finally
				Dim enumerator As List(Of Modelo240.AltaModelo240).Enumerator
				CType(enumerator, IDisposable).Dispose()
			End Try
			Return text
		End Function

		' Token: 0x04001590 RID: 5520
		Private _obligadoTributario As ObligadoTributario

		' Token: 0x04001591 RID: 5521
		Private _envios As List(Of EnvioLROE)

		' Token: 0x04001592 RID: 5522
		Private _altas240 As List(Of Modelo240.AltaModelo240)

		' Token: 0x02000225 RID: 549
		Public Class ConsultaModelo240
			' Token: 0x06000AD3 RID: 2771 RVA: 0x000145A2 File Offset: 0x000127A2
			Public Sub New(obligadoTributario As ObligadoTributario, filtros As filtrosConsulta)
			End Sub

			' Token: 0x040015EF RID: 5615
			Private _jsonRequest As String
		End Class

		' Token: 0x02000226 RID: 550
		Public Class AnulaModelo240
			' Token: 0x040015F0 RID: 5616
			Private _datosAltaPeticion As LROEPJ240FacturasEmitidasConSGAnulacionPeticion
		End Class

		' Token: 0x02000227 RID: 551
		Public Class AltaModelo240
			' Token: 0x170004B6 RID: 1206
			' (get) Token: 0x06000AD5 RID: 2773 RVA: 0x000145B8 File Offset: 0x000127B8
			Public ReadOnly Property Envio As AltaLROE
				Get
					Return Me._envio
				End Get
			End Property

			' Token: 0x170004B7 RID: 1207
			' (get) Token: 0x06000AD6 RID: 2774 RVA: 0x000145D0 File Offset: 0x000127D0
			Public ReadOnly Property JsonRequest As String
				Get
					Return Me._jsonRequest
				End Get
			End Property

			' Token: 0x170004B8 RID: 1208
			' (get) Token: 0x06000AD7 RID: 2775 RVA: 0x000145E8 File Offset: 0x000127E8
			Public ReadOnly Property DatosAltaPeticion As LROEPJ240FacturasEmitidasConSGAltaPeticion
				Get
					Return Me._datosAltaPeticion
				End Get
			End Property

			' Token: 0x170004B9 RID: 1209
			' (get) Token: 0x06000AD8 RID: 2776 RVA: 0x00014600 File Offset: 0x00012800
			' (set) Token: 0x06000AD9 RID: 2777 RVA: 0x00014618 File Offset: 0x00012818
			Public Property DatosAltaRespuesta As LROEPJ240FacturasEmitidasConSGAltaRespuesta
				Get
					Return Me._datosAltaRespuesta
				End Get
				Set(value As LROEPJ240FacturasEmitidasConSGAltaRespuesta)
					Me._datosAltaRespuesta = value
				End Set
			End Property

			' Token: 0x170004BA RID: 1210
			' (get) Token: 0x06000ADA RID: 2778 RVA: 0x00014624 File Offset: 0x00012824
			Public ReadOnly Property RequestLROE As HttpWebRequestLROE
				Get
					Return Me._requestLROE
				End Get
			End Property

			' Token: 0x170004BB RID: 1211
			' (get) Token: 0x06000ADB RID: 2779 RVA: 0x0001463C File Offset: 0x0001283C
			Public ReadOnly Property ResponseLROE As HttpWebResponseLROE
				Get
					Return Me._responseLROE
				End Get
			End Property

			' Token: 0x170004BC RID: 1212
			' (get) Token: 0x06000ADC RID: 2780 RVA: 0x00014654 File Offset: 0x00012854
			Public ReadOnly Property Registro As RegistroLROE
				Get
					Return Me._registro
				End Get
			End Property

			' Token: 0x06000ADD RID: 2781 RVA: 0x0001466C File Offset: 0x0001286C
			Public Sub New(envio As AltaLROE)
				Me._envio = envio
				Me.SetRequest()
				Me.SetJsonEnvio()
			End Sub

			' Token: 0x06000ADE RID: 2782 RVA: 0x0001468C File Offset: 0x0001288C
			Private Sub SetJsonEnvio()
				Dim eus_bizkaia_n3_data As eus_bizkaia_n3_data = New eus_bizkaia_n3_data()
				eus_bizkaia_n3_data.con = "LROE"
				Dim tipoEnvio As Object = Me._envio.TipoEnvio
				Dim flag As Boolean = Operators.ConditionalCompareObjectEqual(tipoEnvio, AltaLROE.TipoEnvioAltaLROEEnum.Correccion, False)
				If flag Then
					eus_bizkaia_n3_data.apa = "1.2"
				Else
					eus_bizkaia_n3_data.apa = "1.1"
				End If
				eus_bizkaia_n3_data.inte = New inte()
				eus_bizkaia_n3_data.inte.nif = Me._envio.ObligadoTributario.Nif
				eus_bizkaia_n3_data.inte.nrs = Me._envio.ObligadoTributario.NombreRazon
				eus_bizkaia_n3_data.inte.ap1 = ""
				eus_bizkaia_n3_data.inte.ap2 = ""
				eus_bizkaia_n3_data.drs = New drs()
				eus_bizkaia_n3_data.drs.mode = "240"
				eus_bizkaia_n3_data.drs.ejer = Me._envio.Ejercicio
				Me._jsonRequest = JsonConvert.SerializeObject(eus_bizkaia_n3_data)
			End Sub

			' Token: 0x06000ADF RID: 2783 RVA: 0x0001478C File Offset: 0x0001298C
			Private Sub SetRequest()
				Dim lroepj240FacturasEmitidasConSGAltaPeticion As LROEPJ240FacturasEmitidasConSGAltaPeticion = New LROEPJ240FacturasEmitidasConSGAltaPeticion()
				lroepj240FacturasEmitidasConSGAltaPeticion.Cabecera = New kBatuzLROE.LROE_240_1_1_FE_CSG_AltaReq.Cabecera240Type()
				lroepj240FacturasEmitidasConSGAltaPeticion.Cabecera.Modelo = kBatuzLROE.LROE_240_1_1_FE_CSG_AltaReq.Modelo240Enum.Item240
				lroepj240FacturasEmitidasConSGAltaPeticion.Cabecera.Capitulo = kBatuzLROE.LROE_240_1_1_FE_CSG_AltaReq.CapituloModelo240Enum.Item1
				Dim tipoEnvio As Object = Me.Envio.TipoEnvio
				Dim flag As Boolean = Operators.ConditionalCompareObjectEqual(tipoEnvio, AltaLROE.TipoEnvioAltaLROEEnum.Alta, False)
				If flag Then
					lroepj240FacturasEmitidasConSGAltaPeticion.Cabecera.Subcapitulo = kBatuzLROE.LROE_240_1_1_FE_CSG_AltaReq.SubcapituloModelo240Enum.Item11
					lroepj240FacturasEmitidasConSGAltaPeticion.Cabecera.SubcapituloSpecified = True
					lroepj240FacturasEmitidasConSGAltaPeticion.Cabecera.Operacion = kBatuzLROE.LROE_240_1_1_FE_CSG_AltaReq.OperacionEnum.A00
				Else
					flag = Operators.ConditionalCompareObjectEqual(tipoEnvio, AltaLROE.TipoEnvioAltaLROEEnum.Correccion, False)
					If flag Then
						lroepj240FacturasEmitidasConSGAltaPeticion.Cabecera.Subcapitulo = kBatuzLROE.LROE_240_1_1_FE_CSG_AltaReq.SubcapituloModelo240Enum.Item12
						lroepj240FacturasEmitidasConSGAltaPeticion.Cabecera.SubcapituloSpecified = True
						lroepj240FacturasEmitidasConSGAltaPeticion.Cabecera.Operacion = kBatuzLROE.LROE_240_1_1_FE_CSG_AltaReq.OperacionEnum.A00
					Else
						flag = Operators.ConditionalCompareObjectEqual(tipoEnvio, AltaLROE.TipoEnvioAltaLROEEnum.Modificacion, False)
						If flag Then
							lroepj240FacturasEmitidasConSGAltaPeticion.Cabecera.Subcapitulo = kBatuzLROE.LROE_240_1_1_FE_CSG_AltaReq.SubcapituloModelo240Enum.Item11
							lroepj240FacturasEmitidasConSGAltaPeticion.Cabecera.SubcapituloSpecified = True
							lroepj240FacturasEmitidasConSGAltaPeticion.Cabecera.Operacion = kBatuzLROE.LROE_240_1_1_FE_CSG_AltaReq.OperacionEnum.M00
						End If
					End If
				End If
				lroepj240FacturasEmitidasConSGAltaPeticion.Cabecera.Version = kBatuzLROE.LROE_240_1_1_FE_CSG_AltaReq.IDVersionEnum.Item10
				lroepj240FacturasEmitidasConSGAltaPeticion.Cabecera.Ejercicio = Conversions.ToInteger(Me._envio.Ejercicio)
				lroepj240FacturasEmitidasConSGAltaPeticion.Cabecera.ObligadoTributario = New kBatuzLROE.LROE_240_1_1_FE_CSG_AltaReq.NIFPersonaType()
				lroepj240FacturasEmitidasConSGAltaPeticion.Cabecera.ObligadoTributario.NIF = Me._envio.ObligadoTributario.Nif
				lroepj240FacturasEmitidasConSGAltaPeticion.Cabecera.ObligadoTributario.ApellidosNombreRazonSocial = Me._envio.ObligadoTributario.NombreRazon
				lroepj240FacturasEmitidasConSGAltaPeticion.FacturasEmitidas = New DetalleEmitidaConSGCodificadoType(Me._envio.Apuntes.Count - 1 + 1 - 1) {}
				Dim num As Integer = 0
				Try
					For Each apunteLROE As AltaLROE.ApunteLROE In Me._envio.Apuntes
						lroepj240FacturasEmitidasConSGAltaPeticion.FacturasEmitidas(num) = New DetalleEmitidaConSGCodificadoType()
						lroepj240FacturasEmitidasConSGAltaPeticion.FacturasEmitidas(num).TicketBai = apunteLROE.XmlBytes
						num += 1
					Next
				Finally
					Dim enumerator As List(Of AltaLROE.ApunteLROE).Enumerator
					CType(enumerator, IDisposable).Dispose()
				End Try
				Me._datosAltaPeticion = lroepj240FacturasEmitidasConSGAltaPeticion
			End Sub

			' Token: 0x06000AE0 RID: 2784 RVA: 0x000149A0 File Offset: 0x00012BA0
			Public Sub EnviarLROE()
				Me._requestLROE = New HttpWebRequestLROE(Me)
				Me._responseLROE = Me._requestLROE.GetResponseLROE()
				Me._registro = New RegistroLROE(Me._requestLROE, Me._responseLROE)
				Dim registroLROEDB As RegistroLROEDB = New RegistroLROEDB(Me._registro)
				registroLROEDB.GuardaRegistro()
			End Sub

			' Token: 0x040015F1 RID: 5617
			Private _envio As AltaLROE

			' Token: 0x040015F2 RID: 5618
			Private _jsonRequest As String

			' Token: 0x040015F3 RID: 5619
			Private _datosAltaPeticion As LROEPJ240FacturasEmitidasConSGAltaPeticion

			' Token: 0x040015F4 RID: 5620
			Private _datosAltaRespuesta As LROEPJ240FacturasEmitidasConSGAltaRespuesta

			' Token: 0x040015F5 RID: 5621
			Private _requestLROE As HttpWebRequestLROE

			' Token: 0x040015F6 RID: 5622
			Private _responseLROE As HttpWebResponseLROE

			' Token: 0x040015F7 RID: 5623
			Private _registro As RegistroLROE
		End Class
	End Class
