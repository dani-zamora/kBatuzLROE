Imports System
Imports System.Collections.Generic
Imports Req240_1_1 = kBatuzLROE.LROE_240_1_1_FE_CSG_AltaReq
Imports Res240_1_1 = kBatuzLROE.LROE_240_1_1_FE_CSG_AltaRes
Imports Microsoft.VisualBasic.CompilerServices

''' <summary>
''' Envío LROE modelo 240, subcapítulo 1.1 (Facturas emitidas con SG – alta).
''' </summary>
Public Class LROE_Alta_240_1_1
    Inherits EnvioLROE_

    Private Const MODELO As String = "240"
    Private Const SUBCAPITULO As String = "1.1"

    Private _apuntes As List(Of ApunteEnvioLROE)

    Public Property Apuntes As List(Of ApunteEnvioLROE)
        Get
            Return _apuntes
        End Get
        Set(value As List(Of ApunteEnvioLROE))
            _apuntes = value
        End Set
    End Property

    Public Overrides ReadOnly Property DatosPeticion As Object
        Get
            Return DirectCast(_datosPeticion, Req240_1_1.LROEPJ240FacturasEmitidasConSGAltaPeticion)
        End Get
    End Property

    Public Overrides ReadOnly Property DatosRespuesta As Object
        Get
            Return DirectCast(_datosRespuesta, Res240_1_1.LROEPJ240FacturasEmitidasConSGAltaRespuesta)
        End Get
    End Property

    Public Sub New(ot As ObligadoTributario, trimestre As Trimestre)
        MyBase.New(ot, trimestre)
        _apuntes = New List(Of ApunteEnvioLROE)()
    End Sub

    Public Sub addApunte(factura As String, fecha As String, xml As String)
        Dim item As New ApunteEnvioLROE(factura, fecha, xml)
        _apuntes.Add(item)
    End Sub

    Public Overrides Sub SetJsonEnvio()
        MyBase.SetJsonBase(MODELO, SUBCAPITULO)
    End Sub

    Public Overrides Sub SetRequest()

        Dim peticion As New Req240_1_1.LROEPJ240FacturasEmitidasConSGAltaPeticion()

        ' Cabecera
        peticion.Cabecera = New Req240_1_1.Cabecera240Type() With {
            .Modelo = Req240_1_1.Modelo240Enum.Item240,
            .Capitulo = Req240_1_1.CapituloModelo240Enum.Item1,
            .Subcapitulo = Req240_1_1.SubcapituloModelo240Enum.Item11,
            .SubcapituloSpecified = True,
            .Operacion = Req240_1_1.OperacionEnum.A00
        }

        Dim version As String = MyBase.Cabecera.Version
        If Operators.CompareString(version, "1.0", False) = 0 Then
            peticion.Cabecera.Version = Req240_1_1.IDVersionEnum.Item10
        End If

        peticion.Cabecera.Ejercicio =
            Conversions.ToInteger(MyBase.Cabecera.Ejercicio)

        peticion.Cabecera.ObligadoTributario = New Req240_1_1.NIFPersonaType() With {
            .NIF = MyBase.Cabecera.Ot.Nif,
            .ApellidosNombreRazonSocial = MyBase.Cabecera.Ot.NombreRazon
        }

        ' Facturas emitidas (TicketBAI codificado)
        If _apuntes Is Nothing OrElse _apuntes.Count = 0 Then
            peticion.FacturasEmitidas = Array.Empty(Of Req240_1_1.DetalleEmitidaConSGCodificadoType)()
        Else
            Dim facturas(_apuntes.Count - 1) As Req240_1_1.DetalleEmitidaConSGCodificadoType
            Dim index As Integer = 0

            For Each apunte As ApunteEnvioLROE In _apuntes
                facturas(index) = New Req240_1_1.DetalleEmitidaConSGCodificadoType() With {
                    .TicketBai = apunte.XmlBytes
                }
                index += 1
            Next

            peticion.FacturasEmitidas = facturas
        End If

        _datosPeticion = peticion
    End Sub

End Class
