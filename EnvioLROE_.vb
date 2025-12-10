Imports System
Imports System.Collections
Imports System.Globalization
Imports kBatuzLROE.ApiLROE
Imports kBatuzLROE.DataLayer
Imports ConRes240_1_1 = kBatuzLROE.LROE_240_1_1_FE_CSG_ConRes
Imports ConRes240_1_2 = kBatuzLROE.LROE_240_1_2_FE_SSG_ConRes
Imports Microsoft.VisualBasic.CompilerServices
Imports Newtonsoft.Json

''' <summary>
''' Clase base para envÃ­os LROE (modelo 240 y 140).
''' </summary>
Public MustInherit Class EnvioLROE_

    Private Const VERSION_LROE As String = "1.0"

    Private _obligadoTributario As ObligadoTributario
    Private _trimestre As Trimestre
    Private _cabecera As CabeceraEnvioLROE
    Private _jsonEnvio As eus_bizkaia_n3_data
    Private _jsonRequest As String

    Friend _requestLROE As HttpWebRequestLROE
    Friend _responseLROE As HttpWebResponseLROE
    Friend _registro As RegistroLROE
    Friend _datosPeticion As Object
    Friend _datosRespuesta As Object

    Private _textoResultado As String
    Private _errorEnvio As Boolean

    Public Property ObligadoTributario As ObligadoTributario
        Get
            Return _obligadoTributario
        End Get
        Set(value As ObligadoTributario)
            _obligadoTributario = value
        End Set
    End Property

    Public ReadOnly Property Trimestre As Trimestre
        Get
            Return _trimestre
        End Get
    End Property

    Public ReadOnly Property Cabecera As CabeceraEnvioLROE
        Get
            Return _cabecera
        End Get
    End Property

    Public ReadOnly Property JsonEnvio As eus_bizkaia_n3_data
        Get
            Return _jsonEnvio
        End Get
    End Property

    Public ReadOnly Property JsonRequest As String
        Get
            Return _jsonRequest
        End Get
    End Property

    Public ReadOnly Property RequestLROE As HttpWebRequestLROE
        Get
            Return _requestLROE
        End Get
    End Property

    Public Property ResponseLROE As HttpWebResponseLROE
        Get
            Return _responseLROE
        End Get
        Set(value As HttpWebResponseLROE)
            _responseLROE = value
        End Set
    End Property

    Public Property Registro As RegistroLROE
        Get
            Return _registro
        End Get
        Set(value As RegistroLROE)
            _registro = value
        End Set
    End Property

    Public MustOverride ReadOnly Property DatosPeticion As Object
    Public MustOverride ReadOnly Property DatosRespuesta As Object

    Public ReadOnly Property TextoResultado As String
        Get
            Return _textoResultado
        End Get
    End Property

    Public ReadOnly Property ErrorEnvio As Boolean
        Get
            Return _errorEnvio
        End Get
    End Property

    Protected Sub New()
    End Sub

    Public Sub New(ot As ObligadoTributario, trimestre As Trimestre)
        _obligadoTributario = ot
        _trimestre = trimestre
        SetCabecera()
        SetJsonEnvio()
    End Sub

    Public MustOverride Sub SetJsonEnvio()
    Public MustOverride Sub SetRequest()

    Private Sub SetCabecera()
        _cabecera = New CabeceraEnvioLROE() With {
            .Ejercicio = _trimestre.Ejercicio,
            .Version = VERSION_LROE,
            .Ot = _obligadoTributario
        }
    End Sub

    Public Sub SetJsonBase(modelo As String, subcapitulo As String)

        _cabecera.Modelo = modelo
        _cabecera.Subcapitulo = subcapitulo

        _jsonEnvio = New eus_bizkaia_n3_data() With {
            .con = "LROE",
            .apa = subcapitulo,
            .inte = New inte()
        }

        _jsonEnvio.inte.nif = _obligadoTributario.Nif

        If String.Equals(modelo, "240", StringComparison.Ordinal) Then
            _jsonEnvio.inte.nrs = _obligadoTributario.NombreRazon
            _jsonEnvio.inte.ap1 = String.Empty
            _jsonEnvio.inte.ap2 = String.Empty
        ElseIf String.Equals(modelo, "140", StringComparison.Ordinal) Then
            _jsonEnvio.inte.nrs = _obligadoTributario.NombreRazon
            _jsonEnvio.inte.ap1 = _obligadoTributario.Apellido1
            _jsonEnvio.inte.ap2 = _obligadoTributario.Apellido2
        End If

        _jsonEnvio.drs = New drs() With {
            .mode = modelo,
            .ejer = _trimestre.Ejercicio
        }

        _jsonRequest = JsonConvert.SerializeObject(_jsonEnvio)
    End Sub

    Public Sub EnviarLROE()

        SetRequest()

        _requestLROE = New HttpWebRequestLROE(Me)
        _responseLROE = _requestLROE.GetResponseLROE()

        _registro = New RegistroLROE(_requestLROE, _responseLROE)
        _errorEnvio = _registro.ErrorEnvio

        Dim registroLROEDB As New RegistroLROEDB(_registro)
        registroLROEDB.GuardaRegistro()

        SetResultado()
    End Sub

    Private Sub SetResultado()

        Dim text As String = String.Empty

        If _obligadoTributario.Test Then
            text = String.Format(" ** ENTORNO DE PRUEBAS **{0}{1}", vbCrLf, vbCrLf)
        End If

        ' DescripciÃ³n de operaciÃ³n segÃºn tipo concreto
        If TypeOf Me Is LROE_Alta_240_1_1 Then

            Dim alta = DirectCast(Me, LROE_Alta_240_1_1)
            text &= String.Format(
                "ALTA Modelo 240 - CapÃ­tulo 1.1 (Facturas Emitidas Con Software Garante) {0}",
                vbCrLf)
            text &= String.Format(
                "{0} registros {1}{2}",
                alta.Apuntes.Count,
                vbCrLf,
                vbCrLf)

        ElseIf TypeOf Me Is LROE_Anula_240_1_1 Then

            Dim anula = DirectCast(Me, LROE_Anula_240_1_1)
            text &= String.Format(
                "ANULACIÃN Modelo 240 - CapÃ­tulo 1.1 (Facturas Emitidas Con Software Garante) {0}",
                vbCrLf)
            text &= String.Format(
                "{0} registros {1}{2}",
                anula.Apuntes.Count,
                vbCrLf,
                vbCrLf)

        ElseIf TypeOf Me Is LROE_Consulta_240_1_1 Then

            text &= String.Format(
                "CONSULTA Modelo 240 - CapÃ­tulo 1.1  (Facturas Emitidas Con Software Garante) {0}{1}",
                vbCrLf,
                vbCrLf)

        ElseIf TypeOf Me Is LROE_AltaModi_240_1_2 Then

            Dim altaModi = DirectCast(Me, LROE_AltaModi_240_1_2)
            text &= String.Format(
                "ALTA/MODIFICACIÃN Modelo 240 - CapÃ­tulo 1.2 (Facturas Emitidas Sin Software Garante) {0}",
                vbCrLf)
            text &= String.Format(
                "{0} registros {1}{2}",
                altaModi.Apuntes.Count,
                vbCrLf,
                vbCrLf)

        ElseIf TypeOf Me Is LROE_Anula_240_1_2 Then

            Dim anula = DirectCast(Me, LROE_Anula_240_1_2)
            text &= String.Format(
                "ANULACIÃN Modelo 240 - CapÃ­tulo 1.2  (Facturas Emitidas Sin Software Garante) {0}",
                vbCrLf)
            text &= String.Format(
                "{0} registros {1}{2}",
                anula.Apuntes.Count,
                vbCrLf,
                vbCrLf)

        ElseIf TypeOf Me Is LROE_Consulta_240_1_2 Then

            text &= String.Format(
                "CONSULTA Modelo 240 - CapÃ­tulo 1.2  (Facturas Emitidas Sin Software Garante) {0}",
                vbCrLf)

        ElseIf TypeOf Me Is LROE_AltaModi_240_2 Then

            Dim altaModiRec = DirectCast(Me, LROE_AltaModi_240_2)
            text &= String.Format(
                "ALTA/MODIFICACIÃN Modelo 240 - CapÃ­tulo 2 (Facturas Recibidas) {0}",
                vbCrLf)
            text &= String.Format(
                "{0} registros {1}{2}",
                altaModiRec.Apuntes.Count,
                vbCrLf,
                vbCrLf)
        End If

        ' Procesar respuesta / error
        If _responseLROE IsNot Nothing AndAlso _responseLROE.CabeceraLROE IsNot Nothing Then

            Dim cabeceraLROE As CabeceraRespuestaLROE = _responseLROE.CabeceraLROE

            If RequestLROE IsNot Nothing AndAlso RequestLROE.Consulta Then
                ' CONSULTA
                text &= String.Format(
                    "Id EnvÃ­o:{0}{1}{2}{3}",
                    vbCrLf,
                    cabeceraLROE.Identificativo,
                    vbCrLf,
                    vbCrLf)

                text &= String.Format(
                    "Estado:{0}{1}{2}{3}",
                    vbCrLf,
                    cabeceraLROE.TipoRespuesta,
                    vbCrLf,
                    vbCrLf)

                Dim textoRespuesta As String

                If RequestLROE.ResponseLROE IsNot Nothing AndAlso
                   RequestLROE.ResponseLROE.Detalle IsNot Nothing AndAlso
                   HasResultadosConsulta(RequestLROE.ResponseLROE.Detalle) Then

                    textoRespuesta = GetDatosConsulta(RequestLROE.ResponseLROE.Detalle)
                Else
                    textoRespuesta = "Sin resultados"
                End If

                text &= String.Format(
                    "Respuesta:{0}{1}{2}{3}",
                    vbCrLf,
                    textoRespuesta,
                    vbCrLf,
                    vbCrLf)

            Else
                ' ALTA / ANULACIÃN / MODIFICACIÃN
                text &= String.Format(
                    "Id EnvÃ­o:{0}{1}{2}{3}",
                    vbCrLf,
                    cabeceraLROE.Identificativo,
                    vbCrLf,
                    vbCrLf)

                text &= String.Format(
                    "Estado:{0}{1}{2}{3}",
                    vbCrLf,
                    cabeceraLROE.TipoRespuesta,
                    vbCrLf,
                    vbCrLf)

                text &= String.Format(
                    "Respuesta:{0}{1}:{2}{3}{4}",
                    vbCrLf,
                    cabeceraLROE.CodigoRespuesta,
                    cabeceraLROE.MensajeRespuesta,
                    vbCrLf,
                    vbCrLf)
            End If

        ElseIf _registro IsNot Nothing AndAlso _registro.DatosErrorEnvio IsNot Nothing Then

            Dim datosErrorEnvio As ErrorEnvio = _registro.DatosErrorEnvio

            text &= String.Format(
                "{0}** ERROR DE ENVÃO **{1}{2}",
                vbCrLf,
                vbCrLf,
                vbCrLf)

            text &= String.Format(
                "Estado:{0}{1}: {2}{3}{4}",
                vbCrLf,
                datosErrorEnvio.Status,
                datosErrorEnvio.StatusDescripcion,
                vbCrLf,
                vbCrLf)

            text &= String.Format(
                "DescripciÃ³n:{0}{1}{2}{3}",
                vbCrLf,
                datosErrorEnvio.Descripcion,
                vbCrLf,
                vbCrLf)

            text &= String.Format(
                "Datos:{0}{1}{2}{3}",
                vbCrLf,
                datosErrorEnvio.Datos,
                vbCrLf,
                vbCrLf)
        End If

        _textoResultado = text
    End Sub

    ''' <summary>
    ''' Comprueba si la respuesta de consulta indica que hay registros.
    ''' Mantiene la lÃ³gica original basada en ResultadoConsulta.ExistenRegistros = "S".
    ''' </summary>
    Private Function HasResultadosConsulta(detalle As Object) As Boolean
        If detalle Is Nothing Then Return False

        Dim conSG As ConRes240_1_1.LROEPJ240FacturasEmitidasConSGConsultaRespuesta =
            TryCast(detalle, ConRes240_1_1.LROEPJ240FacturasEmitidasConSGConsultaRespuesta)

        If conSG IsNot Nothing AndAlso conSG.ResultadoConsulta IsNot Nothing Then
            Return String.Equals(
                conSG.ResultadoConsulta.ExistenRegistros.ToString(),
                "S",
                StringComparison.OrdinalIgnoreCase)
        End If

        Dim sinSG As ConRes240_1_2.LROEPJ240FacturasEmitidasSinSGConsultaRespuesta =
            TryCast(detalle, ConRes240_1_2.LROEPJ240FacturasEmitidasSinSGConsultaRespuesta)

        If sinSG IsNot Nothing AndAlso sinSG.ResultadoConsulta IsNot Nothing Then
            Return String.Equals(
                sinSG.ResultadoConsulta.ExistenRegistros.ToString(),
                "S",
                StringComparison.OrdinalIgnoreCase)
        End If

        Return False
    End Function

    Private Function GetDatosConsulta(respuestas As Object) As String

        Dim texto As String = String.Empty

        ' 1) Consultas CON SG (240_1_1)
        Dim conSG As ConRes240_1_1.LROEPJ240FacturasEmitidasConSGConsultaRespuesta =
            TryCast(Me.RequestLROE.ResponseLROE.Detalle,
                    ConRes240_1_1.LROEPJ240FacturasEmitidasConSGConsultaRespuesta)

        If conSG IsNot Nothing Then
            Try
                If conSG.FacturasEmitidas IsNot Nothing Then
                    For Each factura As ConRes240_1_1.FacturaEmitidaConSGConsultaRespuestaType In conSG.FacturasEmitidas
                        If factura Is Nothing Then Continue For

                        texto &= String.Format(
                            "{0}: {1}",
                            factura.TicketBai.Factura.CabeceraFactura.NumFactura,
                            factura.SituacionRegistro.EstadoRegistro.ToString())

                        Dim descError As String = factura.SituacionRegistro.DescripcionErrorRegistroES
                        If Not String.IsNullOrEmpty(descError) Then
                            texto &= String.Format(" ({0})", descError)
                        End If

                        texto &= vbCrLf
                    Next
                End If
            Catch
                ' Igual que en el decompilado: se ignora cualquier error y se devuelve lo acumulado.
            End Try

            Return texto
        End If

        ' 2) Consultas SIN SG (240_1_2)
        Dim sinSG As ConRes240_1_2.LROEPJ240FacturasEmitidasSinSGConsultaRespuesta =
            TryCast(Me.RequestLROE.ResponseLROE.Detalle,
                    ConRes240_1_2.LROEPJ240FacturasEmitidasSinSGConsultaRespuesta)

        If sinSG IsNot Nothing Then
            Try
                If sinSG.FacturasEmitidas IsNot Nothing Then
                    For Each factura As ConRes240_1_2.FacturaEmitidaSinSGConsultaRespuestaType In sinSG.FacturasEmitidas
                        If factura Is Nothing Then Continue For

                        texto &= String.Format(
                            "{0}: {1}",
                            factura.DatosFacturaEmitida.CabeceraFactura.NumFactura,
                            factura.SituacionRegistro.EstadoRegistro.ToString())

                        Dim descError As String = factura.SituacionRegistro.DescripcionErrorRegistroES
                        If Not String.IsNullOrEmpty(descError) Then
                            texto &= String.Format(" ({0})", descError)
                        End If

                        texto &= vbCrLf
                    Next
                End If
            Catch
                ' Igual que en el decompilado: se ignora cualquier error.
            End Try
        End If

        Return texto
    End Function

    Friend Function FormatFecha(fecha As String) As String
        ' Mantengo el formato original: "dd/MM/yyyy H:mm:ss" -> "dd-MM-yyyy"
        Return DateTime.ParseExact(fecha,
                                   "dd/MM/yyyy H:mm:ss",
                                   CultureInfo.InvariantCulture).
                       ToString("dd-MM-yyyy")
    End Function

    Friend Function FormatImporte(importe As String) As String

        If Operators.CompareString(importe, "", False) = 0 Then
            Return "0.00"
        End If

        Dim num As Double
        If Double.TryParse(importe, num) Then
            Return num.ToString("0.00")
        End If

        Return String.Empty
    End Function

End Class
