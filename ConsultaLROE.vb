''' <summary>
''' Petición genérica de consulta al LROE.
''' </summary>
Public Class ConsultaLROE
    Inherits EnvioLROE

    Public Overrides Property TipoEnvio As Object
        Get
            Return _tipoEnvio
        End Get
        Set(value As Object)
            If TypeOf value Is TipoEnvioConsultaLROEEnum Then
                _tipoEnvio = CType(value, TipoEnvioConsultaLROEEnum)
            End If
        End Set
    End Property

    Private _tipoEnvio As TipoEnvioConsultaLROEEnum

    Public Enum TipoEnvioConsultaLROEEnum
        Alta
        Modificacion
        Correccion
    End Enum
End Class
