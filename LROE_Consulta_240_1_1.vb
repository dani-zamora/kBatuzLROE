Imports System
Imports Req240_1_1_Con = kBatuzLROE.LROE_240_1_1_FE_CSG_ConReq
Imports Res240_1_1_Con = kBatuzLROE.LROE_240_1_1_FE_CSG_ConRes
Imports Microsoft.VisualBasic.CompilerServices

''' <summary>
''' Consulta LROE modelo 240, subcapítulo 1.1 (Facturas emitidas con SG – consulta).
''' </summary>
Public Class LROE_Consulta_240_1_1
    Inherits EnvioLROE_

    Private Const MODELO As String = "240"
    Private Const SUBCAPITULO As String = "1.1"

    Public Overrides ReadOnly Property DatosPeticion As Object
        Get
            Return DirectCast(_datosPeticion, Req240_1_1_Con.LROEPJ240FacturasEmitidasConSGConsultaPeticion)
        End Get
    End Property

    Public Overrides ReadOnly Property DatosRespuesta As Object
        Get
            Return DirectCast(_datosRespuesta, Res240_1_1_Con.LROEPJ240FacturasEmitidasConSGConsultaRespuesta)
        End Get
    End Property

    Public Sub New(ot As ObligadoTributario, trimestre As Trimestre)
        MyBase.New(ot, trimestre)
    End Sub

    Public Overrides Sub SetJsonEnvio()
        MyBase.SetJsonBase(MODELO, SUBCAPITULO)
    End Sub

    Public Overrides Sub SetRequest()

        Dim peticion As New Req240_1_1_Con.LROEPJ240FacturasEmitidasConSGConsultaPeticion()

        ' Cabecera
        peticion.Cabecera = New Req240_1_1_Con.Cabecera240Type() With {
            .Modelo = Req240_1_1_Con.Modelo240Enum.Item240,
            .Capitulo = Req240_1_1_Con.CapituloModelo240Enum.Item1,
            .Subcapitulo = Req240_1_1_Con.SubcapituloModelo240Enum.Item11,
            .SubcapituloSpecified = True,
            .Operacion = Req240_1_1_Con.OperacionEnum.C00
        }

        Dim version As String = MyBase.Cabecera.Version
        If Operators.CompareString(version, "1.0", False) = 0 Then
            peticion.Cabecera.Version = Req240_1_1_Con.IDVersionEnum.Item10
        End If

        peticion.Cabecera.Ejercicio =
            Conversions.ToInteger(MyBase.Cabecera.Ejercicio)

        peticion.Cabecera.ObligadoTributario = New Req240_1_1_Con.NIFPersonaType() With {
            .NIF = MyBase.Cabecera.Ot.Nif,
            .ApellidosNombreRazonSocial = MyBase.Cabecera.Ot.NombreRazon
        }

        ' Filtro de consulta
        peticion.FiltroConsultaFacturasEmitidasConSG =
            New Req240_1_1_Con.FiltroConsultaFacturasEmitidasType() With {
                .NumPaginaConsulta = 1,
                .CabeceraFactura = New Req240_1_1_Con.CabeceraFacturaConsultaType()
            }

        peticion.FiltroConsultaFacturasEmitidasConSG.CabeceraFactura.FechaExpedicionFactura =
            New Req240_1_1_Con.FechaDesdeHastaType() With {
                .Desde = "01-01-2024",
                .Hasta = "31-12-2024"
            }

        peticion.FiltroConsultaFacturasEmitidasConSG.CabeceraFactura.SerieFactura = "K2"

        _datosPeticion = peticion
    End Sub

End Class
