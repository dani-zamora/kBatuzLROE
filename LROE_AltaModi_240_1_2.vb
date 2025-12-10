Imports System
Imports System.Collections.Generic
Imports kBatuzLROE.DataLayer
Imports Req240_1_2 = kBatuzLROE.LROE_240_1_2_FE_SSG_AltaModiReq
Imports Res240_1_2 = kBatuzLROE.LROE_240_1_2_FE_SSG_AltaModiRes

Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices

''' <summary>
''' Envío LROE modelo 240, subcapítulo 1.2 (Facturas emitidas sin SG – alta/modificación).
''' </summary>
Public Class LROE_AltaModi_240_1_2
    Inherits EnvioLROE_

    Private Const MODELO As String = "240"
    Private Const SUBCAPITULO As String = "1.2"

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
            Return DirectCast(_datosPeticion, Req240_1_2.LROEPJ240FacturasEmitidasSinSGAltaModifPeticion)
        End Get
    End Property

    Public Overrides ReadOnly Property DatosRespuesta As Object
        Get
            Return DirectCast(_datosRespuesta, Res240_1_2.LROEPJ240FacturasEmitidasSinSGAltaModifRespuesta)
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

        Dim peticion As New Req240_1_2.LROEPJ240FacturasEmitidasSinSGAltaModifPeticion()

        ' Cabecera
        peticion.Cabecera = New Req240_1_2.Cabecera240Type() With {
            .Modelo = Req240_1_2.Modelo240Enum.Item240,
            .Capitulo = Req240_1_2.CapituloModelo240Enum.Item1,
            .Subcapitulo = Req240_1_2.SubcapituloModelo240Enum.Item12,
            .SubcapituloSpecified = True
        }

        peticion.Cabecera.Operacion =
            If(_modificacion,
               Req240_1_2.OperacionEnum.M00,
               Req240_1_2.OperacionEnum.A00)

        Dim version As String = MyBase.Cabecera.Version
        If Operators.CompareString(version, "1.0", False) = 0 Then
            peticion.Cabecera.Version = Req240_1_2.IDVersionEnum.Item10
        End If

        peticion.Cabecera.Ejercicio =
            Conversions.ToInteger(MyBase.Cabecera.Ejercicio)

        peticion.Cabecera.ObligadoTributario = New Req240_1_2.NIFPersonaType() With {
            .NIF = MyBase.Cabecera.Ot.Nif,
            .ApellidosNombreRazonSocial = MyBase.Cabecera.Ot.NombreRazon
        }

        ' Facturas emitidas
        If _apuntes Is Nothing OrElse _apuntes.Count = 0 Then
            peticion.FacturasEmitidas = Array.Empty(Of Req240_1_2.DetalleEmitidaSinSGType)()
        Else
            Dim facturas(_apuntes.Count - 1) As Req240_1_2.DetalleEmitidaSinSGType
            Dim index As Integer = 0

            For Each apunte As ApunteEnvioLROE In _apuntes
                facturas(index) = GetDatosFactura(apunte.Factura, False)
                index += 1
            Next

            peticion.FacturasEmitidas = facturas
        End If

        _datosPeticion = peticion
    End Sub

    Private Function GetDatosFactura(numeroFactura As String,
                                     Optional datosMinimos As Boolean = False) As Req240_1_2.DetalleEmitidaSinSGType

        Dim facturaDB As New FacturaDB(numeroFactura)
        Dim factura As Factura = facturaDB.GetFactura()

        Dim detalle As New Req240_1_2.DetalleEmitidaSinSGType()

        If datosMinimos Then
            detalle.CabeceraFactura = New Req240_1_2.CabeceraFacturaType() With {
                .NumFactura = factura.Numero,
                .SerieFactura = factura.Serie,
                .FechaExpedicionFactura = MyBase.FormatFecha(factura.Fecha)
            }

            detalle.DatosFactura = New Req240_1_2.DatosFacturaEmitidaType() With {
                .DescripcionFactura = factura.Descripcion,
                .FechaOperacion = MyBase.FormatFecha(factura.FechaOperacion),
                .ImporteTotalFactura = MyBase.FormatImporte(factura.TotalFactura),
                .RetencionSoportada = MyBase.FormatImporte(factura.Retencion)
            }

        Else
            ' CabeceraFactura
            detalle.CabeceraFactura = New Req240_1_2.CabeceraFacturaType() With {
                .NumFactura = factura.Numero,
                .SerieFactura = factura.Serie,
                .FechaExpedicionFactura = MyBase.FormatFecha(factura.Fecha),
                .FacturaEmitidaSustitucionSimplificada = Req240_1_2.SiNoEnum.N,
                .FacturaEmitidaSustitucionSimplificadaSpecified = True
            }

            If factura.Simplificada Then
                detalle.CabeceraFactura.FacturaSimplificada = Req240_1_2.SiNoEnum.S
            Else
                detalle.CabeceraFactura.FacturaSimplificada = Req240_1_2.SiNoEnum.N
            End If

            detalle.CabeceraFactura.FacturaSimplificadaSpecified = True

            ' Rectificativa
            If factura.Rectificativa Then

                detalle.CabeceraFactura.FacturaRectificativa =
                    New Req240_1_2.FacturaRectificativaImporteType()

                Select Case factura.TipoRectificativa
                    Case "R2"
                        detalle.CabeceraFactura.FacturaRectificativa.Codigo =
                            Req240_1_2.ClaveCodigoFacturaRectificativaEnum.R2
                    Case "R3"
                        detalle.CabeceraFactura.FacturaRectificativa.Codigo =
                            Req240_1_2.ClaveCodigoFacturaRectificativaEnum.R3
                    Case "R4"
                        detalle.CabeceraFactura.FacturaRectificativa.Codigo =
                            Req240_1_2.ClaveCodigoFacturaRectificativaEnum.R4
                    Case "R5"
                        detalle.CabeceraFactura.FacturaRectificativa.Codigo =
                            Req240_1_2.ClaveCodigoFacturaRectificativaEnum.R5
                    Case Else
                        detalle.CabeceraFactura.FacturaRectificativa.Codigo =
                            Req240_1_2.ClaveCodigoFacturaRectificativaEnum.R1
                End Select

                If Operators.CompareString(factura.TipoRectificacion, "S", False) = 0 Then
                    detalle.CabeceraFactura.FacturaRectificativa.Tipo =
                        Req240_1_2.ClaveTipoRectificativaEnum.S

                    detalle.CabeceraFactura.FacturaRectificativa.ImporteRectificacionSustitutiva =
                        New Req240_1_2.ImporteRectificacionSustitutivaType() With {
                            .BaseRectificada = factura.BaseRectificada,
                            .CuotaRectificada = factura.CuotaRectificada,
                            .CuotaRecargoRectificada = factura.RetencionRectificada
                        }
                Else
                    detalle.CabeceraFactura.FacturaRectificativa.Tipo =
                        Req240_1_2.ClaveTipoRectificativaEnum.I
                End If

                detalle.CabeceraFactura.FacturasRectificadasSustituidas =
                    New Req240_1_2.IDFacturaType(0) {}

                detalle.CabeceraFactura.FacturasRectificadasSustituidas(0) =
                    New Req240_1_2.IDFacturaType() With {
                        .NumFactura = CStr(factura.Rectificativa),
                        .SerieFactura = Strings.Left(CStr(factura.Rectificativa), 2),
                        .FechaExpedicionFactura = MyBase.FormatFecha(factura.FechaRectificada)
                    }
            End If

            ' Destinatario
            detalle.Destinatarios = New Req240_1_2.DocumentoPersonaCodigoPostalType(0) {}
            detalle.Destinatarios(0) = New Req240_1_2.DocumentoPersonaCodigoPostalType() With {
                .ApellidosNombreRazonSocial = factura.RazonNombre,
                .CodigoPostal = factura.Cp
            }

            If String.Equals(factura.Pais, "ES", StringComparison.OrdinalIgnoreCase) Then

                detalle.Destinatarios(0).Item = factura.Nif

            Else
                Dim idOtro As New Req240_1_2.IDOtroType()

                idOtro.CodigoPais =
                    CType(Conversions.ToInteger(
                              Comun.GetEnum(factura.Pais,
                                            GetType(Req240_1_2.CountryEnum))),
                          Req240_1_2.CountryEnum)

                idOtro.CodigoPaisSpecified = True
                idOtro.ID = factura.Nif

                If factura.Intracomunitario Then
                    idOtro.IDType = Req240_1_2.TipoDocumentoIdentificativoEnum.Item02
                Else
                    idOtro.IDType = Req240_1_2.TipoDocumentoIdentificativoEnum.Item06
                End If

                detalle.Destinatarios(0).Item = idOtro
            End If

            ' Datos factura
            detalle.DatosFactura = New Req240_1_2.DatosFacturaEmitidaType()
            detalle.DatosFactura.Claves = New Req240_1_2.IDClaveFacturaEmitidaType(0) {}
            detalle.DatosFactura.Claves(0) = New Req240_1_2.IDClaveFacturaEmitidaType() With {
                .ClaveRegimenIvaOpTrascendencia =
                    CType(Conversions.ToInteger(
                              Comun.GetEnum(factura.ClaveRegimenEspecial,
                                            GetType(Req240_1_2.OperacionTrascendenciaTributariaFacturaEmitidaEnum))),
                          Req240_1_2.OperacionTrascendenciaTributariaFacturaEmitidaEnum)
            }

            detalle.DatosFactura.DescripcionFactura = factura.Descripcion
            detalle.DatosFactura.FechaOperacion = MyBase.FormatFecha(factura.FechaOperacion)
            detalle.DatosFactura.ImporteTotalFactura = MyBase.FormatImporte(factura.TotalFactura)
            detalle.DatosFactura.RetencionSoportada = MyBase.FormatImporte(factura.Retencion)

            ' Desglose
            detalle.TipoDesglose = InfoTipoDesglose(factura)
        End If

        Return detalle
    End Function

    Private Function InfoTipoDesglose(fac As Factura) As Req240_1_2.TipoDesgloseType

        Dim tipo As New Req240_1_2.TipoDesgloseType()

        If String.Equals(fac.Pais, "ES", StringComparison.OrdinalIgnoreCase) Then
            tipo.Item = InfoDesgloseFactura(fac)
        Else
            tipo.Item = InfoDesgloseTipoOperacion(fac)
        End If

        Return tipo
    End Function

    Private Function InfoDesgloseFactura(fac As Factura) As Req240_1_2.DesgloseFacturaType

        Dim desglose As New Req240_1_2.DesgloseFacturaType()

        Dim noSujeta As Boolean = Not fac.Sujeta
        Dim exenta As Boolean = fac.Exenta
        Dim noExenta As Boolean = Not fac.Exenta

        If noExenta OrElse exenta Then
            desglose.Sujeta = New Req240_1_2.SujetaType()

            If noExenta Then
                desglose.Sujeta.NoExenta = New Req240_1_2.DetalleNoExentaType(1) {}
                desglose.Sujeta.NoExenta = InfoNoExtenta(fac)
            End If

            If exenta Then
                desglose.Sujeta.Exenta = New Req240_1_2.DetalleExentaType(6) {}
                desglose.Sujeta.Exenta = InfoExtenta(fac)
            End If
        End If

        If noSujeta Then
            desglose.NoSujeta = New Req240_1_2.DetalleNoSujetaType(1) {}
            desglose.NoSujeta = InfoNoSujeta(fac)
        End If

        Return desglose
    End Function

    Private Function InfoDesgloseTipoOperacion(fac As Factura) As Req240_1_2.DesgloseOperacionType

        Dim desglose As New Req240_1_2.DesgloseOperacionType()

        Dim noSujeta As Boolean = Not fac.Sujeta
        Dim exenta As Boolean = fac.Exenta
        Dim noExenta As Boolean = Not fac.Exenta

        If fac.Servicio Then

            desglose.PrestacionServicios = New Req240_1_2.DesgloseFacturaType()

            If noExenta OrElse exenta Then
                desglose.PrestacionServicios.Sujeta = New Req240_1_2.SujetaType()

                If noExenta Then
                    desglose.PrestacionServicios.Sujeta.NoExenta = New Req240_1_2.DetalleNoExentaType(1) {}
                    desglose.PrestacionServicios.Sujeta.NoExenta = InfoNoExtenta(fac)
                End If

                If exenta Then
                    desglose.PrestacionServicios.Sujeta.Exenta = New Req240_1_2.DetalleExentaType(6) {}
                    desglose.PrestacionServicios.Sujeta.Exenta = InfoExtenta(fac)
                End If
            End If

            If noSujeta Then
                desglose.PrestacionServicios.NoSujeta = New Req240_1_2.DetalleNoSujetaType(1) {}
                desglose.PrestacionServicios.NoSujeta = InfoNoSujeta(fac)
            End If

        Else
            desglose.Entrega = New Req240_1_2.DesgloseFacturaType()

            If noExenta OrElse exenta Then
                desglose.Entrega.Sujeta = New Req240_1_2.SujetaType()

                If noExenta Then
                    desglose.Entrega.Sujeta.NoExenta = New Req240_1_2.DetalleNoExentaType(1) {}
                    desglose.Entrega.Sujeta.NoExenta = InfoNoExtenta(fac)
                End If

                If exenta Then
                    desglose.Entrega.Sujeta.Exenta = New Req240_1_2.DetalleExentaType(6) {}
                    desglose.Entrega.Sujeta.Exenta = InfoExtenta(fac)
                End If
            End If

            If noSujeta Then
                desglose.Entrega.NoSujeta = New Req240_1_2.DetalleNoSujetaType(1) {}
                desglose.Entrega.NoSujeta = InfoNoSujeta(fac)
            End If
        End If

        Return desglose
    End Function

    Private Function InfoNoSujeta(fac As Factura) As Req240_1_2.DetalleNoSujetaType()
        Dim array As Req240_1_2.DetalleNoSujetaType() = New Req240_1_2.DetalleNoSujetaType(1) {}
        Dim i As Integer = 1
        Do
            array(i) = New Req240_1_2.DetalleNoSujetaType() With {
                .CausaNoSujecion = Req240_1_2.CausaNoSujetaEnum.OT,
                .Importe = MyBase.FormatImporte(fac.Base)
            }
            i += 1
        Loop While i <= 1
        Return array
    End Function

    Private Function InfoExtenta(fac As Factura) As Req240_1_2.DetalleExentaType()
        Dim array As Req240_1_2.DetalleExentaType() = New Req240_1_2.DetalleExentaType(6) {}
        Dim i As Integer = 1
        Do
            array(i) = New Req240_1_2.DetalleExentaType() With {
                .CausaExencion =
                    CType(Conversions.ToInteger(
                              Comun.GetEnum(fac.CausaExencion,
                                            GetType(Req240_1_2.CausaExencionEnum))),
                          Req240_1_2.CausaExencionEnum),
                .BaseImponible = MyBase.FormatImporte(fac.Base)
            }
            i += 1
        Loop While i <= 1
        Return array
    End Function

    Private Function InfoNoExtenta(fac As Factura) As Req240_1_2.DetalleNoExentaType()
        Dim array As Req240_1_2.DetalleNoExentaType() = New Req240_1_2.DetalleNoExentaType(1) {}
        array(0) = New Req240_1_2.DetalleNoExentaType()

        array(0).TipoNoExenta =
            CType(Conversions.ToInteger(
                      Comun.GetEnum(fac.TipoNoExenta,
                                    GetType(Req240_1_2.TipoOperacionSujetaNoExentaEnum))),
                  Req240_1_2.TipoOperacionSujetaNoExentaEnum)

        array(0).DesgloseIVA = New Req240_1_2.ImportesDetalleIVAType(5) {}

        Dim maxIndex As Integer = fac.Bases.Count - 1
        For i As Integer = 0 To maxIndex
            array(0).DesgloseIVA(i) = New Req240_1_2.ImportesDetalleIVAType() With {
                .BaseImponible = MyBase.FormatImporte(Conversions.ToString(fac.Bases(i).Base)),
                .TipoImpositivo = MyBase.FormatImporte(Conversions.ToString(fac.Bases(i).TipoIva)),
                .CuotaImpuesto = MyBase.FormatImporte(Conversions.ToString(fac.Bases(i).Cuota)),
                .TipoRecargoEquivalencia = MyBase.FormatImporte(Conversions.ToString(fac.Bases(i).TipoRecargo)),
                .CuotaRecargoEquivalencia = MyBase.FormatImporte(Conversions.ToString(fac.Bases(i).CuotaRecargo))
            }
        Next

        Return array
    End Function

End Class
