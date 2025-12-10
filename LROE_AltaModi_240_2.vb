Imports System
Imports System.Collections.Generic
Imports kBatuzLROE.DataLayer
Imports Req240_2 = kBatuzLROE.LROE_240_2_FR_AltaModiReq
Imports Res240_2 = kBatuzLROE.LROE_240_2_FR_AltaModiRes
Imports Microsoft.VisualBasic.CompilerServices
Imports kBatuzLROE.LROE_240_1_1_FE_CSG_AltaReq

''' <summary>
''' Envío LROE modelo 240, subcapítulo 2 (Facturas recibidas – alta / modificación).
''' </summary>
Public Class LROE_AltaModi_240_2
    Inherits EnvioLROE_

    Private Const MODELO As String = "240"
    Private Const SUBCAPITULO As String = "2"

    Private _modificacion As Boolean
    Private _apuntes As List(Of ApunteEnvioLROE)

    Public ReadOnly Property Modificacion As Boolean
        Get
            Return _modificacion
        End Get
    End Property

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
            Return DirectCast(_datosPeticion, Req240_2.LROEPJ240FacturasRecibidasAltaModifPeticion)
        End Get
    End Property

    Public Overrides ReadOnly Property DatosRespuesta As Object
        Get
            Return DirectCast(_datosRespuesta, Res240_2.LROEPJ240FacturasRecibidasAltaModifRespuesta)
        End Get
    End Property

    Public Sub New(ot As ObligadoTributario,
                   trimestre As Trimestre,
                   Optional modifica As Boolean = False)

        MyBase.New(ot, trimestre)
        _apuntes = New List(Of ApunteEnvioLROE)()
        _modificacion = modifica
    End Sub

    Public Sub addApunte(factura As String, fecha As String)
        Dim item As New ApunteEnvioLROE(factura, fecha, Nothing)
        _apuntes.Add(item)
    End Sub

    Public Overrides Sub SetJsonEnvio()
        MyBase.SetJsonBase(MODELO, SUBCAPITULO)
    End Sub

    Public Overrides Sub SetRequest()

        Dim peticion As New Req240_2.LROEPJ240FacturasRecibidasAltaModifPeticion()

        ' Cabecera
        peticion.Cabecera = New Req240_2.Cabecera240Type() With {
            .Modelo = Req240_2.Modelo240Enum.Item240,
            .Capitulo = Req240_2.CapituloModelo240Enum.Item2,
            .SubcapituloSpecified = False
        }

        peticion.Cabecera.Operacion =
            If(_modificacion,
               Req240_2.OperacionEnum.M00,
               Req240_2.OperacionEnum.A00)

        Dim version As String = MyBase.Cabecera.Version
        If Operators.CompareString(version, "1.0", False) = 0 Then
            peticion.Cabecera.Version = Req240_2.IDVersionEnum.Item10
        End If

        peticion.Cabecera.Ejercicio =
            Conversions.ToInteger(MyBase.Cabecera.Ejercicio)

        peticion.Cabecera.ObligadoTributario = New Req240_2.NIFPersonaType() With {
            .NIF = MyBase.Cabecera.Ot.Nif,
            .ApellidosNombreRazonSocial = MyBase.Cabecera.Ot.NombreRazon
        }

        ' Facturas recibidas
        If _apuntes Is Nothing OrElse _apuntes.Count = 0 Then
            peticion.FacturasRecibidas = Array.Empty(Of Req240_2.FacturaRecibidaType)()
        Else
            Dim facturas(_apuntes.Count - 1) As Req240_2.FacturaRecibidaType
            Dim index As Integer = 0

            For Each apunte As ApunteEnvioLROE In _apuntes
                facturas(index) = GetDatosCompra(apunte.Factura, False)
                index += 1
            Next

            peticion.FacturasRecibidas = facturas
        End If

        _datosPeticion = peticion
    End Sub

    ''' <summary>
    ''' Construye la estructura FacturaRecibidaType a partir de la compra en BD.
    ''' </summary>
    Private Function GetDatosCompra(numeroCompra As String,
                                    Optional datosMinimos As Boolean = False) As Req240_2.FacturaRecibidaType

        Dim compraDB As New CompraDB(numeroCompra)
        Dim compra As Compra = compraDB.GetCompra()

        Dim factura As New Req240_2.FacturaRecibidaType()

        ' Cabecera factura
        factura.CabeceraFactura = New Req240_2.CabeceraFacturaGastosRecibidasType() With {
            .NumFactura = compra.NumeroFactura,
            .FechaExpedicionFactura = MyBase.FormatFecha(compra.FechaFactura),
            .FechaOperacion = MyBase.FormatFecha(compra.FechaOperacion),
            .FechaRecepcion = MyBase.FormatFecha(compra.FechaAlta)
        }

        ' Tipo de factura
        Select Case compra.TipoFactura
            Case "F1"
                factura.CabeceraFactura.TipoFactura = Req240_2.ClaveTipoFacturaGastosEnum.F1
            Case "F5"
                factura.CabeceraFactura.TipoFactura = Req240_2.ClaveTipoFacturaGastosEnum.F5
            Case Else
                factura.CabeceraFactura.TipoFactura = Req240_2.ClaveTipoFacturaGastosEnum.F1
        End Select

        ' Rectificativa
        If compra.Rectificativa Then

            factura.CabeceraFactura.FacturaRectificativa =
                New Req240_2.FacturaRectificativaImporteType()

            Select Case compra.TipoRectificativa
                Case "R1"
                    factura.CabeceraFactura.FacturaRectificativa.Codigo =
                        Req240_2.ClaveCodigoFacturaRectificativaEnum.R1
                Case "R5"
                    factura.CabeceraFactura.FacturaRectificativa.Codigo =
                        Req240_2.ClaveCodigoFacturaRectificativaEnum.R5
                Case Else
                    factura.CabeceraFactura.FacturaRectificativa.Codigo =
                        Req240_2.ClaveCodigoFacturaRectificativaEnum.R1
            End Select

            factura.CabeceraFactura.FacturaRectificativa.Tipo =
                Req240_2.ClaveTipoRectificativaEnum.I

            factura.CabeceraFactura.FacturasRectificadasSustituidas =
                New Req240_2.IDFacturaType(0) {}

            factura.CabeceraFactura.FacturasRectificadasSustituidas(0) =
                New Req240_2.IDFacturaType() With {
                    .NumFactura = compra.FacturaRectificada,
                    .FechaExpedicionFactura = MyBase.FormatFecha(compra.FechaRectificada)
                }
        End If

        ' Emisor
        factura.EmisorFacturaRecibida = New Req240_2.DocumentoPersonaType() With {
            .ApellidosNombreRazonSocial = compra.RazonNombre
        }

        If String.Equals(compra.Pais, "ES", StringComparison.OrdinalIgnoreCase) Then

            factura.EmisorFacturaRecibida.Item = compra.Nif

        Else
            Dim idOtro As New Req240_2.IDOtroType()

            idOtro.CodigoPais =
                CType(Conversions.ToInteger(
                          Comun.GetEnum(compra.Pais,
                                        GetType(Req240_2.CountryEnum))),
                      Req240_2.CountryEnum)

            idOtro.CodigoPaisSpecified = True
            idOtro.ID = compra.Nif

            If compra.Intracomunitario Then
                idOtro.IDType = Req240_2.TipoDocumentoIdentificativoEnum.Item02
            Else
                idOtro.IDType = Req240_2.TipoDocumentoIdentificativoEnum.Item06
            End If

            factura.EmisorFacturaRecibida.Item = idOtro
        End If

        ' Datos factura
        factura.DatosFactura = New Req240_2.DatosFacturaRecibidaType()

        factura.DatosFactura.Claves = New Req240_2.IDClaveFacturaRecibidaType(0) {}
        factura.DatosFactura.Claves(0) = New Req240_2.IDClaveFacturaRecibidaType() With {
            .ClaveRegimenIvaOpTrascendencia =
                CType(Conversions.ToInteger(
                          Comun.GetEnum(compra.ClaveRegimenEspecial,
                                        GetType(Req240_2.OperacionTrascendenciaTributariaFacturaRecibidaEnum))),
                      Req240_2.OperacionTrascendenciaTributariaFacturaRecibidaEnum)
        }

        ' Descripción operación según tabla
        Select Case compra.Tabla
            Case "COMPRAS"
                factura.DatosFactura.DescripcionOperacion = "C-" & compra.NumeroKarve
            Case "I_COMPRAS"
                factura.DatosFactura.DescripcionOperacion = "CI-" & compra.NumeroKarve
            Case "T_COMPRAS"
                factura.DatosFactura.DescripcionOperacion = "CT-" & compra.NumeroKarve
        End Select

        factura.DatosFactura.ImporteTotalFactura =
            MyBase.FormatImporte(compra.TotalFactura)

        ' IVA
        factura.IVA = InfoIvas(compra)

        Return factura
    End Function

    Private Function InfoIvas(comp As Compra) As Req240_2.DetalleIVAFacturaRecibidaType()

        If comp.Bases Is Nothing OrElse comp.Bases.Count = 0 Then
            Return Array.Empty(Of Req240_2.DetalleIVAFacturaRecibidaType)()
        End If

        Dim ivas(comp.Bases.Count - 1) As Req240_2.DetalleIVAFacturaRecibidaType
        Dim index As Integer = 0

        For Each base As Compra.BaseCompra In comp.Bases

            ivas(index) = New Req240_2.DetalleIVAFacturaRecibidaType() With {
                .BaseImponible = Conversions.ToString(base.Base),
                .TipoImpositivo = Conversions.ToString(base.TipoIva),
                .CuotaIVASoportada = Conversions.ToString(base.Cuota)
            }

            If base.NoDeducible Then
                ivas(index).CuotaIVADeducible = "0"
            Else
                ivas(index).CuotaIVADeducible = Conversions.ToString(base.Cuota)
            End If

            ivas(index).InversionSujetoPasivo = IIf(base.ISP = True, SiNoEnum.S, SiNoEnum.N)

            index += 1
        Next

        Return ivas
    End Function

End Class
