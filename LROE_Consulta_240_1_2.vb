Imports System
Imports Req240_1_2_Con = kBatuzLROE.LROE_240_1_2_FE_SSG_ConReq
Imports Res240_1_2_Con = kBatuzLROE.LROE_240_1_2_FE_SSG_ConRes
Imports Microsoft.VisualBasic.CompilerServices

''' <summary>
''' Consulta LROE modelo 240, subcapítulo 1.2 (Facturas emitidas sin SG – consulta).
''' </summary>
Public Class LROE_Consulta_240_1_2
    Inherits EnvioLROE_

    Private Const MODELO As String = "240"
    Private Const SUBCAPITULO As String = "1.2"

    Public Overrides ReadOnly Property DatosPeticion As Object
        Get
            Return DirectCast(_datosPeticion, Req240_1_2_Con.LROEPJ240FacturasEmitidasSinSGConsultaPeticion)
        End Get
    End Property

    Public Overrides ReadOnly Property DatosRespuesta As Object
        Get
            Return DirectCast(_datosRespuesta, Res240_1_2_Con.LROEPJ240FacturasEmitidasSinSGConsultaRespuesta)
        End Get
    End Property

    Public Sub New(ot As ObligadoTributario, trimestre As Trimestre)
        MyBase.New(ot, trimestre)
    End Sub

    Public Overrides Sub SetJsonEnvio()
        MyBase.SetJsonBase(MODELO, SUBCAPITULO)
    End Sub

    Public Overrides Sub SetRequest()

        Dim peticion As New Req240_1_2_Con.LROEPJ240FacturasEmitidasSinSGConsultaPeticion()

        ' Cabecera
        peticion.Cabecera = New Req240_1_2_Con.Cabecera240Type() With {
            .Modelo = Req240_1_2_Con.Modelo240Enum.Item240,
            .Capitulo = Req240_1_2_Con.CapituloModelo240Enum.Item1,
            .Subcapitulo = Req240_1_2_Con.SubcapituloModelo240Enum.Item12,
            .SubcapituloSpecified = True,
            .Operacion = Req240_1_2_Con.OperacionEnum.C00
        }

        Dim version As String = MyBase.Cabecera.Version
        If Operators.CompareString(version, "1.0", False) = 0 Then
            peticion.Cabecera.Version = Req240_1_2_Con.IDVersionEnum.Item10
        End If

        peticion.Cabecera.Ejercicio =
            Conversions.ToInteger(MyBase.Cabecera.Ejercicio)

        peticion.Cabecera.ObligadoTributario = New Req240_1_2_Con.NIFPersonaType() With {
            .NIF = MyBase.Cabecera.Ot.Nif,
            .ApellidosNombreRazonSocial = MyBase.Cabecera.Ot.NombreRazon
        }

        ' Filtro de consulta
        peticion.FiltroConsultaFacturasEmitidasSinSG =
            New Req240_1_2_Con.FiltroConsultaFacturasEmitidasType() With {
                .NumPaginaConsulta = 1
            }

        _datosPeticion = peticion
    End Sub

End Class
