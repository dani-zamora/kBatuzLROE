Imports System
Imports System.IO
Imports System.Net
Imports System.Xml.Serialization

Imports kBatuzLROE.LROE_240_1_1_FE_CSG_AltaRes
Imports kBatuzLROE.LROE_240_1_1_FE_CSG_AnuRes
Imports kBatuzLROE.LROE_240_1_1_FE_CSG_ConRes
Imports kBatuzLROE.LROE_240_1_2_FE_SSG_AltaModiRes
Imports kBatuzLROE.LROE_240_1_2_FE_SSG_AnuRes
Imports kBatuzLROE.LROE_240_1_2_FE_SSG_ConRes
Imports kBatuzLROE.LROE_240_2_FR_AltaModiRes

Namespace ApiLROE

    Public Class HttpWebResponseLROE

        Private _response As HttpWebResponse
        Private _cabeceraLROE As CabeceraRespuestaLROE
        Private _excepcion As Exception
        Private _detalle As Object
        Private _envio As EnvioLROE_

        Public ReadOnly Property Response As HttpWebResponse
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

        Public Sub New(response As HttpWebResponse, envio As EnvioLROE_)
            _envio = envio
            _response = response
            _cabeceraLROE = New CabeceraRespuestaLROE(_response.Headers.ToString())
            GetArchivoRespuesta()
        End Sub

        Public Sub New(ex As Exception)
            If TypeOf ex Is WebException Then
                _response = TryCast(DirectCast(ex, WebException).Response, HttpWebResponse)
            End If

            _excepcion = ex
        End Sub

        ''' <summary>
        ''' Guarda el GZIP de respuesta en disco, lo descomprime y deserializa el XML
        ''' a la clase de respuesta correspondiente según el tipo de envío.
        ''' </summary>
        Private Sub GetArchivoRespuesta()

            Dim nombreGzip As String = _cabeceraLROE.Identificativo & ".gz"
            Dim rutaGzip As String = Path.Combine(Comun.GetDirectorioTemporales(), nombreGzip)

            ' Copiar el stream de respuesta al fichero .gz
            Using responseStream As Stream = _response.GetResponseStream()
                If responseStream Is Nothing Then
                    Return
                End If

                Try
                    Using fileStream As FileStream = File.Create(rutaGzip)
                        responseStream.CopyTo(fileStream)
                    End Using
                Catch ex As Exception
                    Throw New Exception("Error al recuperar datos de la respuesta HTTP", ex)
                End Try
            End Using

            If Not File.Exists(rutaGzip) Then
                Return
            End If

            Dim xmlString As String = GetXmlString(rutaGzip)

            ' Elegir la clase de respuesta según el tipo de envío
            If TypeOf _envio Is LROE_Alta_240_1_1 Then

                _detalle = DeserializarRespuesta(Of LROEPJ240FacturasEmitidasConSGAltaRespuesta)(xmlString)

            ElseIf TypeOf _envio Is LROE_Anula_240_1_1 Then

                _detalle = DeserializarRespuesta(Of LROEPJ240FacturasEmitidasConSGAnulacionRespuesta)(xmlString)

            ElseIf TypeOf _envio Is LROE_Consulta_240_1_1 Then

                _detalle = DeserializarRespuesta(Of LROEPJ240FacturasEmitidasConSGConsultaRespuesta)(xmlString)

            ElseIf TypeOf _envio Is LROE_AltaModi_240_1_2 Then

                _detalle = DeserializarRespuesta(Of LROEPJ240FacturasEmitidasSinSGAltaModifRespuesta)(xmlString)

            ElseIf TypeOf _envio Is LROE_Anula_240_1_2 Then

                _detalle = DeserializarRespuesta(Of LROEPJ240FacturasEmitidasSinSGAnulacionRespuesta)(xmlString)

            ElseIf TypeOf _envio Is LROE_Consulta_240_1_2 Then

                _detalle = DeserializarRespuesta(Of LROEPJ240FacturasEmitidasSinSGConsultaRespuesta)(xmlString)

            ElseIf TypeOf _envio Is LROE_AltaModi_240_2 Then

                _detalle = DeserializarRespuesta(Of LROEPJ240FacturasRecibidasAltaModifRespuesta)(xmlString)

            End If
        End Sub

        Private Function DeserializarRespuesta(Of T)(xml As String) As T
            Dim serializer As New XmlSerializer(GetType(T))

            Using reader As New StringReader(xml)
                Dim obj As Object = serializer.Deserialize(reader)
                Return CType(obj, T)
            End Using
        End Function

        ''' <summary>
        ''' Descomprime el .gz en un XML y devuelve su contenido como cadena.
        ''' </summary>
        Private Function GetXmlString(rutaGzip As String) As String

            Dim fileInfo As New FileInfo(rutaGzip)
            Dim gzip As New GZip(fileInfo)

            Dim nombreXml As String =
                Path.GetFileNameWithoutExtension(fileInfo.Name) & "_peticion_resp.xml"

            Dim rutaXml As String =
                Path.Combine(fileInfo.DirectoryName, nombreXml)

            ' Descomprime en rutaXml. El FileInfo devuelto no se usa.
            gzip.DescomprimirGZIP(rutaXml)

            Return File.ReadAllText(rutaXml)
        End Function

    End Class

End Namespace

