Imports System
Imports System.Collections.Generic
Imports kBatuzLROE.DataLayer
Imports Req240_1_2_Anu = kBatuzLROE.LROE_240_1_2_FE_SSG_AnuReq
Imports Res240_1_2_Anu = kBatuzLROE.LROE_240_1_2_FE_SSG_AnuRes
Imports Microsoft.VisualBasic.CompilerServices

''' <summary>
''' Envío LROE modelo 240, subcapítulo 1.2 (Facturas emitidas sin SG – anulación).
''' </summary>
Public Class LROE_Anula_240_1_2
    Inherits EnvioLROE_

    Private Const MODELO As String = "240"
    Private Const SUBCAPITULO As String = "1.2"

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
            Return DirectCast(_datosPeticion, Req240_1_2_Anu.LROEPJ240FacturasEmitidasSinSGAnulacionPeticion)
        End Get
    End Property

    Public Overrides ReadOnly Property DatosRespuesta As Object
        Get
            Return DirectCast(_datosRespuesta, Res240_1_2_Anu.LROEPJ240FacturasEmitidasSinSGAnulacionRespuesta)
        End Get
    End Property

    Public Sub New(ot As ObligadoTributario, trimestre As Trimestre)
        MyBase.New(ot, trimestre)
        _apuntes = New List(Of ApunteEnvioLROE)()
    End Sub

    Public Sub addApunte(factura As String, fecha As String)
        Dim item As New ApunteEnvioLROE(factura, fecha, Nothing)
        _apuntes.Add(item)
    End Sub

    Public Overrides Sub SetJsonEnvio()
        MyBase.SetJsonBase(MODELO, SUBCAPITULO)
    End Sub

    Public Overrides Sub SetRequest()

        Dim peticion As New Req240_1_2_Anu.LROEPJ240FacturasEmitidasSinSGAnulacionPeticion()

        ' Cabecera
        peticion.Cabecera = New Req240_1_2_Anu.Cabecera240Type() With {
            .Modelo = Req240_1_2_Anu.Modelo240Enum.Item240,
            .Capitulo = Req240_1_2_Anu.CapituloModelo240Enum.Item1,
            .Subcapitulo = Req240_1_2_Anu.SubcapituloModelo240Enum.Item12,
            .SubcapituloSpecified = True,
            .Operacion = Req240_1_2_Anu.OperacionEnum.AN0
        }

        Dim version As String = MyBase.Cabecera.Version
        If Operators.CompareString(version, "1.0", False) = 0 Then
            peticion.Cabecera.Version = Req240_1_2_Anu.IDVersionEnum.Item10
        End If

        peticion.Cabecera.Ejercicio =
            Conversions.ToInteger(MyBase.Cabecera.Ejercicio)

        peticion.Cabecera.ObligadoTributario = New Req240_1_2_Anu.NIFPersonaType() With {
            .NIF = MyBase.Cabecera.Ot.Nif,
            .ApellidosNombreRazonSocial = MyBase.Cabecera.Ot.NombreRazon
        }

        ' Facturas a anular
        If _apuntes Is Nothing OrElse _apuntes.Count = 0 Then

            peticion.FacturasEmitidas =
                Array.Empty(Of Req240_1_2_Anu.AnulacionFacturaEmitidaSinSGType)()

        Else
            Dim facturas(_apuntes.Count - 1) As Req240_1_2_Anu.AnulacionFacturaEmitidaSinSGType
            Dim index As Integer = 0

            For Each apunte As ApunteEnvioLROE In _apuntes

                Dim facturaDB As New FacturaDB(apunte.Factura)
                Dim factura As Factura = facturaDB.GetFactura()

                facturas(index) = New Req240_1_2_Anu.AnulacionFacturaEmitidaSinSGType()
                facturas(index).IDFactura = New Req240_1_2_Anu.IDFacturaType() With {
                    .NumFactura = factura.Numero,
                    .SerieFactura = factura.Serie,
                    .FechaExpedicionFactura = MyBase.FormatFecha(factura.Fecha)
                }

                index += 1
            Next

            peticion.FacturasEmitidas = facturas
        End If

        _datosPeticion = peticion
    End Sub

End Class
