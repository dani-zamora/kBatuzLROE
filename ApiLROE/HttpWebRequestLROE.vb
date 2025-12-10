Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Net
Imports System.Net.Http
Imports System.Net.Security
Imports System.Runtime.ConstrainedExecution
Imports System.Security.Cryptography.X509Certificates
Imports System.Xml.Serialization
Imports Karve.Net.Http
Imports Karve.Security.Certificates
Imports kBatuzLROE.LROE_240_1_1_FE_CSG_AltaReq
Imports kBatuzLROE.LROE_240_1_1_FE_CSG_ConReq
Imports kBatuzLROE.LROE_240_1_2_FE_SSG_AltaModiReq
Imports kBatuzLROE.LROE_240_1_2_FE_SSG_AnuReq
Imports kBatuzLROE.LROE_240_1_2_FE_SSG_ConReq
Imports kBatuzLROE.LROE_240_2_FR_AltaModiReq
Imports kBatuzLROE.My
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices

Namespace ApiLROE

    Public Class HttpWebRequestLROE

        Private _uri As String
        Private _request As HttpWebRequest
        Private _responseLROE As HttpWebResponseLROE
        Private _modelo As Object
        Private _envio As Object
        Private _certificado As X509Certificate
        Private _consulta As Boolean
        Private _xmlString As String
        Private _rutaArchivoXmlGZip As String
        Private _cliHttp As HttpClientManager
        Private _headers As New Dictionary(Of String, String)

        Public ReadOnly Property Modelo As Object
            Get
                Return _modelo
            End Get
        End Property

        Public ReadOnly Property Certificado As X509Certificate
            Get
                Return _certificado
            End Get
        End Property

        Public ReadOnly Property Envio As Object
            Get
                Return _envio
            End Get
        End Property

        Public ReadOnly Property ResponseLROE As HttpWebResponseLROE
            Get
                Return _responseLROE
            End Get
        End Property

        Public ReadOnly Property XmlString As String
            Get
                Return _xmlString
            End Get
        End Property

        Public ReadOnly Property RutaArchivoXmlGZip As String
            Get
                Return _rutaArchivoXmlGZip
            End Get
        End Property

        Public ReadOnly Property Consulta As Boolean
            Get
                Return _consulta
            End Get
        End Property

        Public Sub New(envio As Modelo240.AltaModelo240)
            _envio = envio
            InicializarEntornoSeguridad()
            SetRequest()
        End Sub

        Public Sub New(envio As Modelo240.ConsultaModelo240)
            _envio = envio
            InicializarEntornoSeguridad()
            SetRequest()
        End Sub

        Public Sub New(modelo As Modelo240)
            _modelo = modelo
            _uri = "https://pruesarrerak.bizkaia.eus/N3B4001M/kontsulta"
            InicializarEntornoSeguridad()
            SetRequest()
        End Sub

        Public Sub New(envio As Object)
            _envio = envio
            InicializarEntornoSeguridad()
            SetRequest()
        End Sub

        Private Sub InicializarEntornoSeguridad()
            ServicePointManager.Expect100Continue = True
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
            ServicePointManager.ServerCertificateValidationCallback = AddressOf AcceptAllCertifications
        End Sub

        Public Sub SetCertificado(Optional rutaCertificado As String = "",
                                  Optional passCertificado As String = "",
                                  Optional certificadoPem As String = "",
                                  Optional clavePrivadaPem As String = "")

            '_certificado = New X509Certificate(rutaCertificado, passCertificado, X509KeyStorageFlags.MachineKeySet)
            Try
                If certificadoPem <> "" Then
                    _certificado = CertManager.GetX509FromPemKeys(certificadoPem, clavePrivadaPem)
                Else
                    'certificado.Ruta = "C:\Karve\CERTIFICADOS\KARVE\KARVE ORG 2026.pfx"
                    'certificado.Pass = "CARLOS10"
                    '_certificado = New X509Certificate2(rutaCertificado, passCertificado, X509KeyStorageFlags.MachineKeySet)
                    _certificado = CertManager.GetX509FromPfx(rutaCertificado, passCertificado)
                End If
                CertManager.ValidateCertificate(_certificado)

            Catch ex As Exception
                Throw New Exception("Error cargando certificado", ex)
            End Try
        End Sub

        Private Sub SetHeadersComunes()
            _request.Method = "POST"
            _request.ContentType = "application/octet-stream"
            _request.KeepAlive = True
            _request.Headers.Add("Accept-Encoding", "gzip")
            _request.Headers.Add("Content-Encoding", "gzip")
            _request.Headers.Add("eus-bizkaia-n3-version", "1.0")
            _request.Headers.Add("eus-bizkaia-n3-content-type", "application/xml")
        End Sub

        Private Function GetNombreXml(envio As Object) As String

            Dim nombre As String = "LROE"

            If TypeOf envio Is LROE_Alta_240_1_1 OrElse TypeOf envio Is LROE_Anula_240_1_1 Then
                nombre &= "_240_1_1_"
            ElseIf TypeOf envio Is LROE_AltaModi_240_1_2 OrElse
                   TypeOf envio Is LROE_Anula_240_1_2 OrElse
                   TypeOf envio Is LROE_Consulta_240_1_2 Then
                nombre &= "_240_1_2_"
            ElseIf TypeOf envio Is LROE_AltaModi_240_2 Then
                nombre &= "_240_2_"
            End If

            ' Aqui seguimos usando LateBinding porque no tenemos los tipos originales
            Dim cabecera = NewLateBinding.LateGet(envio, Nothing, "cabecera", New Object() {}, Nothing, Nothing, Nothing)
            Dim ejercicio = NewLateBinding.LateGet(cabecera, Nothing, "Ejercicio", New Object() {}, Nothing, Nothing, Nothing)
            Dim ot = NewLateBinding.LateGet(cabecera, Nothing, "Ot", New Object() {}, Nothing, Nothing, Nothing)
            Dim nif = NewLateBinding.LateGet(ot, Nothing, "Nif", New Object() {}, Nothing, Nothing, Nothing)

            nombre = CStr(Operators.ConcatenateObject(nombre, ejercicio)) &
                     "_" &
                     CStr(Operators.ConcatenateObject(nif, "")) &
                     "_" &
                     DateAndTime.Now.ToString("yyyyMMddHHmmss")

            Return nombre & ".xml"
        End Function

        Private Function GeneraXmlGzip(envio As Object) As String

            Dim directorioTemporales As String = Comun.GetDirectorioTemporales()
            Dim nombreXml As String = GetNombreXml(envio)
            Dim rutaXml As String = Path.Combine(directorioTemporales, nombreXml)

            Dim serializer As XmlSerializer = Nothing

            If TypeOf envio Is LROE_Alta_240_1_1 Then
                serializer = New XmlSerializer(GetType(LROEPJ240FacturasEmitidasConSGAltaPeticion))

            ElseIf TypeOf envio Is LROE_Anula_240_1_1 Then
                ' OJO: aquí el decompilador usaba el tipo "SinSG".
                ' Revisa que sea realmente el tipo correcto:
                serializer = New XmlSerializer(GetType(LROEPJ240FacturasEmitidasSinSGAnulacionPeticion))

            ElseIf TypeOf envio Is LROE_Consulta_240_1_1 Then
                serializer = New XmlSerializer(GetType(LROEPJ240FacturasEmitidasConSGConsultaPeticion))

            ElseIf TypeOf envio Is LROE_AltaModi_240_1_2 Then
                serializer = New XmlSerializer(GetType(LROEPJ240FacturasEmitidasSinSGAltaModifPeticion))

            ElseIf TypeOf envio Is LROE_Anula_240_1_2 Then
                serializer = New XmlSerializer(GetType(LROEPJ240FacturasEmitidasSinSGAnulacionPeticion))

            ElseIf TypeOf envio Is LROE_Consulta_240_1_2 Then
                serializer = New XmlSerializer(GetType(LROEPJ240FacturasEmitidasSinSGConsultaPeticion))

            ElseIf TypeOf envio Is LROE_AltaModi_240_2 Then
                serializer = New XmlSerializer(GetType(LROEPJ240FacturasRecibidasAltaModifPeticion))
            End If

            If serializer Is Nothing Then
                Throw New InvalidOperationException("Tipo de envío no soportado en GeneraXmlGzip.")
            End If

            Dim datosPeticion = NewLateBinding.LateGet(envio, Nothing, "datosPeticion", New Object() {}, Nothing, Nothing, Nothing)

            Using writer As New StreamWriter(rutaXml)
                serializer.Serialize(writer, datosPeticion)
            End Using

            Dim gzip As New GZip(New FileInfo(rutaXml))
            Dim fileInfo As FileInfo = gzip.Comprimir()

            ' Usamos My.Settings.GeneraXML (ya creado en los Settings del proyecto)
            'Dim borrarXml As Boolean = Not My.Settings.GeneraXML
            'If borrarXml AndAlso File.Exists(rutaXml) Then
            '    File.Delete(rutaXml)
            'End If

            Return fileInfo.FullName
        End Function

        Private Sub SetRequest_OLD()

            Dim obligado As ObligadoTributario =
                CType(NewLateBinding.LateGet(
                          NewLateBinding.LateGet(_envio, Nothing, "envio", New Object() {}, Nothing, Nothing, Nothing),
                          Nothing,
                          "ObligadoTributario",
                          New Object() {},
                          Nothing, Nothing, Nothing),
                      ObligadoTributario)

            If obligado.Test Then
                _uri = "https://pruesarrerak.bizkaia.eus/N3B4000M/aurkezpena"
            Else
                _uri = "https://sarrerak.bizkaia.eus/N3B4000M/aurkezpena"
            End If

            Dim sArchivoGZip As String = GeneraXmlGzip(_envio)

            _request = CType(WebRequest.Create(_uri), HttpWebRequest)
            SetHeadersComunes()
            _request.Headers.Add("eus-bizkaia-n3-data",
                                 CStr(NewLateBinding.LateGet(_envio, Nothing, "JsonRequest", New Object() {}, Nothing, Nothing, Nothing)))
            AddGzip(sArchivoGZip)
        End Sub

        Private Sub SetRequest_OLD2()

            _consulta = (TypeOf _envio Is LROE_Consulta_240_1_1 OrElse
                         TypeOf _envio Is LROE_Consulta_240_1_2)

            Dim obligado As ObligadoTributario =
                CType(NewLateBinding.LateGet(_envio, Nothing, "ObligadoTributario",
                                             New Object() {}, Nothing, Nothing, Nothing),
                      ObligadoTributario)

            If obligado.Test Then
                _uri = If(_consulta,
                          "https://pruesarrerak.bizkaia.eus/N3B4001M/kontsulta",
                          "https://pruesarrerak.bizkaia.eus/N3B4000M/aurkezpena")
            Else
                _uri = If(_consulta,
                          "https://sarrerak.bizkaia.eus/N3B4001M/kontsulta",
                          "https://sarrerak.bizkaia.eus/N3B4000M/aurkezpena")
            End If

            Dim sArchivoGZip As String = GeneraXmlGzip(_envio)

            _request = CType(WebRequest.Create(_uri), HttpWebRequest)
            SetHeadersComunes()
            _request.Headers.Add("eus-bizkaia-n3-data",
                                 CStr(NewLateBinding.LateGet(_envio, Nothing, "JsonRequest", New Object() {}, Nothing, Nothing, Nothing)))
            AddGzip(sArchivoGZip)
        End Sub

        Private Sub SetRequest()

            'Carga la URL
            _consulta = (TypeOf _envio Is LROE_Consulta_240_1_1 OrElse
                         TypeOf _envio Is LROE_Consulta_240_1_2)

            If CType(_envio.ObligadoTributario, ObligadoTributario).Test Then
                _uri = If(_consulta,
                          "https://pruesarrerak.bizkaia.eus/N3B4001M/kontsulta",
                          "https://pruesarrerak.bizkaia.eus/N3B4000M/aurkezpena")
            Else
                _uri = If(_consulta,
                          "https://sarrerak.bizkaia.eus/N3B4001M/kontsulta",
                          "https://sarrerak.bizkaia.eus/N3B4000M/aurkezpena")
            End If

            'Carga el certificado:
            If _certificado Is Nothing Then
                SetCertificado(CType(_envio.ObligadoTributario, ObligadoTributario).RutaCertificado,
                               CType(_envio.ObligadoTributario, ObligadoTributario).PassCertificado,
                               CType(_envio.ObligadoTributario, ObligadoTributario).CertificadoPem,
                               CType(_envio.ObligadoTributario, ObligadoTributario).ClavePrivadaPem)
            End If

            'Genera diccionario de headers:
            Dim jsonEnvio = CStr(NewLateBinding.LateGet(_envio, Nothing, "JsonRequest", New Object() {}, Nothing, Nothing, Nothing))
            _headers = New Dictionary(Of String, String) From {
                {"Accept-Encoding", "gzip"},
                {"Content-Encoding", "gzip"},
                {"eus-bizkaia-n3-version", "1.0"},
                {"eus-bizkaia-n3-content-type", "application/xml"},
                {"eus-bizkaia-n3-data", jsonEnvio},
                {"Connection", "Keep-Alive"},
                {"Content-Type", "application/octet-stream"}
            }

            'Genera archivo XML comprimido:
            _rutaArchivoXmlGZip = GeneraXmlGzip(_envio)

            'Instancia cliente http:
            _cliHttp = New HttpClientManager(_certificado)

        End Sub

        Public Function GetResponseLROE() As HttpWebResponseLROE

            _responseLROE = Nothing

            'Envio:
            Try
                Using response = _cliHttp.HttpPost(_uri, _rutaArchivoXmlGZip, HttpContentType.OctetStream, _headers)
                    _responseLROE = New HttpWebResponseLROE(response, CType(_envio, EnvioLROE_))
                End Using
            Catch ex As Exception
                _responseLROE = New HttpWebResponseLROE(ex)
            End Try

            Return _responseLROE

            'Try
            '    'If _certificado Is Nothing Then
            '    '    SetCertificado(CType(_envio.ObligadoTributario, ObligadoTributario).RutaCertificado,
            '    '                   CType(_envio.ObligadoTributario, ObligadoTributario).PassCertificado,
            '    '                   CType(_envio.ObligadoTributario, ObligadoTributario).CertificadoPem,
            '    '                   CType(_envio.ObligadoTributario, ObligadoTributario).ClavePrivadaPem)
            '    'End If

            '    'If _certificado IsNot Nothing Then
            '    '    '_request.ClientCertificates.Add(_certificado)
            '    'End If

            '    'Dim cli As New HttpClientManager(_certificado)
            '    'Dim response As HttpResponseMessage = cli.HttpPost(_uri, _xmlString, HttpContentType.Xml)



            '    Dim response As HttpWebResponse = CType(_request.GetResponse(), HttpWebResponse)
            '    _responseLROE = New HttpWebResponseLROE(response, CType(_envio, EnvioLROE_))


            '    'Try
            '    '    Dim cli As New HttpClientManager()
            '    '    Using response As HttpWebResponse = cli.HttpPost(endpointUrl, xmlRequest, HttpContentType.Xml)
            '    '        _responseLROE = New HttpWebResponseLROE(response, CType(_envio, EnvioLROE_))
            '    '    End Using

            '    'Catch ex As WebException
            '    '    If ex.Response IsNot Nothing Then
            '    '        Using reader As New StreamReader(ex.Response.GetResponseStream())
            '    '            Dim errorMsg = reader.ReadToEnd()
            '    '            Throw New Exception("Error HTTP: " & errorMsg, ex)
            '    '        End Using
            '    '    End If
            '    '    Throw
            '    'Catch ex As Exception
            '    '    Throw New Exception("Error al enviar a VeriFactu", ex)
            '    'End Try

            'Catch ex As Exception
            '    _responseLROE = New HttpWebResponseLROE(ex)
            'End Try

            'Return _responseLROE
        End Function

        Public Sub RealizarEnvio()

            ' OJO: aquí el código original usaba siempre _envio para GeneraXmlGzip,
            ' mientras que en la cabecera se envía altaModelo.JsonRequest.
            ' Revisa si originalmente se creaba un "envio" por cada altaModelo.

            Dim modelo As Modelo240 = CType(_modelo, Modelo240)

            For Each altaModelo As Modelo240.AltaModelo240 In modelo.Altas240

                Dim sArchivoGZip As String = GeneraXmlGzip(_envio)

                _request = CType(WebRequest.Create(_uri), HttpWebRequest)
                SetHeadersComunes()
                _request.Headers.Add("eus-bizkaia-n3-data", altaModelo.JsonRequest)
                AddGzip(sArchivoGZip)
            Next
        End Sub

        Private Function AcceptAllCertifications(sender As Object,
                                                 certification As X509Certificate,
                                                 chain As X509Chain,
                                                 sslPolicyErrors As SslPolicyErrors) As Boolean
            ' Esto acepta CUALQUIER certificado SSL. Es útil para pruebas,
            ' pero en producción supone un riesgo de seguridad.
            Return True
        End Function

        Private Sub AddGzip(sArchivoGZip As String)

            Using requestStream As Stream = _request.GetRequestStream(),
                  fileStream As FileStream = File.Open(sArchivoGZip, FileMode.Open, FileAccess.Read, FileShare.Read)

                Dim buffer(4095) As Byte
                Dim bytesRead As Integer

                Do
                    bytesRead = fileStream.Read(buffer, 0, buffer.Length)
                    If bytesRead <= 0 Then Exit Do
                    requestStream.Write(buffer, 0, bytesRead)
                Loop
            End Using
        End Sub

    End Class

End Namespace
