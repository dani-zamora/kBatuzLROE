Imports System
Imports System.IO
Imports System.Net
Imports System.Net.Http
Imports System.Xml.Serialization
Imports System.Threading.Tasks
Imports kBatuzLROE.LROE_240_1_1_FE_CSG_AltaRes
Imports kBatuzLROE.LROE_240_1_1_FE_CSG_AnuRes
Imports kBatuzLROE.LROE_240_1_1_FE_CSG_ConRes
Imports kBatuzLROE.LROE_240_1_2_FE_SSG_AltaModiRes
Imports kBatuzLROE.LROE_240_1_2_FE_SSG_AnuRes
Imports kBatuzLROE.LROE_240_1_2_FE_SSG_ConRes
Imports kBatuzLROE.LROE_240_2_FR_AltaModiRes

Namespace ApiLROE

    ''' <summary>
    ''' Clase adaptada para manejar respuestas LROE desde HttpResponseMessage (.NET moderno).
    ''' </summary>
    Public Class HttpWebResponseLROE

        Private ReadOnly _response As HttpResponseMessage
        Private ReadOnly _cabeceraLROE As CabeceraRespuestaLROE
        Private ReadOnly _excepcion As Exception
        Private _detalle As Object
        Private ReadOnly _envio As EnvioLROE_

        Public ReadOnly Property Response As HttpResponseMessage
            Get
                Return _response
            End Get
        End Property

        Public ReadOnly Property CabeceraLROE As CabeceraRespuestaLROE
            Get
                Return _cabeceraLROE
            End Get
        End Property

        Public ReadOnly Property Excepcion As Exception
            Get
                Return _excepcion
            End Get
        End Property

        Public ReadOnly Property Detalle As Object
            Get
                Return _detalle
            End Get
        End Property

        Public ReadOnly Property Envio As EnvioLROE_
            Get
                Return _envio
            End Get
        End Property


        Public Sub New(response As HttpResponseMessage, envio As EnvioLROE_)
            _envio = envio
            _response = response
            _cabeceraLROE = New CabeceraRespuestaLROE(_response.Headers.ToString())
            GetArchivoRespuesta()
        End Sub

        Public Sub New(ex As Exception)
            _excepcion = ex
        End Sub


        ''' <summary>
        ''' Guarda el GZIP de respuesta en disco, lo descomprime y deserializa el XML
        ''' a la clase de respuesta correspondiente según el tipo de envío.
        ''' </summary>
        Private Sub GetArchivoRespuesta()
            Dim nombreGzip As String = _cabeceraLROE.Identificativo & ".gz"
            Dim rutaGzip As String = Path.Combine(Comun.GetDirectorioTemporales(), nombreGzip)

            Try
                Using responseStream As Stream = _response.Content.ReadAsStreamAsync().Result
                    Using fileStream As FileStream = File.Create(rutaGzip)
                        responseStream.CopyTo(fileStream)
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al recuperar datos de la respuesta HTTP", ex)
            End Try

            If Not File.Exists(rutaGzip) Then Exit Sub

            Dim xmlString As String = GetXmlString(rutaGzip)

            Select Case True
                Case TypeOf _envio Is LROE_Alta_240_1_1
                    _detalle = DeserializarRespuesta(Of LROEPJ240FacturasEmitidasConSGAltaRespuesta)(xmlString)

                Case TypeOf _envio Is LROE_Anula_240_1_1
                    _detalle = DeserializarRespuesta(Of LROEPJ240FacturasEmitidasConSGAnulacionRespuesta)(xmlString)

                Case TypeOf _envio Is LROE_Consulta_240_1_1
                    _detalle = DeserializarRespuesta(Of LROEPJ240FacturasEmitidasConSGConsultaRespuesta)(xmlString)

                Case TypeOf _envio Is LROE_AltaModi_240_1_2
                    _detalle = DeserializarRespuesta(Of LROEPJ240FacturasEmitidasSinSGAltaModifRespuesta)(xmlString)

                Case TypeOf _envio Is LROE_Anula_240_1_2
                    _detalle = DeserializarRespuesta(Of LROEPJ240FacturasEmitidasSinSGAnulacionRespuesta)(xmlString)

                Case TypeOf _envio Is LROE_Consulta_240_1_2
                    _detalle = DeserializarRespuesta(Of LROEPJ240FacturasEmitidasSinSGConsultaRespuesta)(xmlString)

                Case TypeOf _envio Is LROE_AltaModi_240_2
                    _detalle = DeserializarRespuesta(Of LROEPJ240FacturasRecibidasAltaModifRespuesta)(xmlString)
            End Select
        End Sub


        Private Function DeserializarRespuesta(Of T)(xml As String) As T
            Dim serializer As New XmlSerializer(GetType(T))
            Using reader As New StringReader(xml)
                Return CType(serializer.Deserialize(reader), T)
            End Using
        End Function


        ''' <summary>
        ''' Descomprime el .gz en un XML y devuelve su contenido como cadena.
        ''' </summary>
        Private Function GetXmlString(rutaGzip As String) As String
            Dim fileInfo As New FileInfo(rutaGzip)
            Dim gzip As New GZip(fileInfo)

            Dim nombreXml As String = Path.GetFileNameWithoutExtension(fileInfo.Name) & "_peticion_resp.xml"
            Dim rutaXml As String = Path.Combine(fileInfo.DirectoryName, nombreXml)

            gzip.DescomprimirGZIP(rutaXml)

            Return File.ReadAllText(rutaXml)
        End Function

    End Class

End Namespace
