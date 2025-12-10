Imports System.Collections.Generic
Imports System.IO
Imports System.Text

''' <summary>
''' Envío de altas al LROE con los apuntes y ejercicio asociados.
''' </summary>
Public Class AltaLROE
    Inherits EnvioLROE

    Public Sub New()
        _apuntes = New List(Of ApunteLROE)()
    End Sub

    Public Overrides Property TipoEnvio As Object
        Get
            Return _tipoEnvio
        End Get
        Set(value As Object)
            If TypeOf value Is TipoEnvioAltaLROEEnum Then
                _tipoEnvio = CType(value, TipoEnvioAltaLROEEnum)
            End If
        End Set
    End Property

    Public Property Ejercicio As String
        Get
            Return _ejercicio
        End Get
        Set(value As String)
            _ejercicio = value
        End Set
    End Property

    Public Property Apuntes As List(Of ApunteLROE)
        Get
            Return _apuntes
        End Get
        Set(value As List(Of ApunteLROE))
            _apuntes = value
        End Set
    End Property

    Public Sub AddApunte(factura As String, fecha As String, xml As String)
        Dim item As New ApunteLROE(factura, fecha, xml)
        Apuntes.Add(item)
    End Sub

    Private _tipoEnvio As TipoEnvioAltaLROEEnum
    Private _ejercicio As String
    Private _apuntes As List(Of ApunteLROE)

    Public Enum TipoEnvioAltaLROEEnum
        Alta
        Modificacion
        Correccion
    End Enum

    Public Class ApunteLROE
        Public ReadOnly Property Factura As String
        Public ReadOnly Property Fecha As String
        Public ReadOnly Property Xml As String
        Public ReadOnly Property XmlB64 As String
        Public ReadOnly Property XmlBytes As Byte()

        Public Sub New(factura As String, fecha As String, xml As String)
            _factura = factura
            _fecha = fecha
            _xml = xml
            GeneraXml()
        End Sub

        Private Sub GeneraXml()
            Dim temporalPath As String = Path.Combine(Comun.GetDirectorioTemporales(), $"TicketBaiXml{DateTime.Now:yyyyMMddHHmmss}.xml")

            Try
                _xmlBytes = Encoding.UTF8.GetBytes(_xml)
                _xmlB64 = Convert.ToBase64String(XmlBytes)
            Catch ex As Exception
                ' Se mantiene la compatibilidad devolviendo un valor nulo cuando se produce un error de codificación.
                _xmlB64 = Nothing
            Finally
                If File.Exists(temporalPath) Then
                    File.Delete(temporalPath)
                End If
            End Try
        End Sub

        'Private ReadOnly _factura As String
        'Private ReadOnly _fecha As String
        'Private ReadOnly _xml As String
        'Private _xmlBytes As Byte()
        'Private _xmlB64 As String
    End Class
End Class


