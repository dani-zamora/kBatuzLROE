''' <summary>
''' Base para los envíos LROE (modelo 240/140) con los datos comunes.
''' </summary>
Public MustInherit Class EnvioLROE

    Public MustOverride Property TipoEnvio As Object

    Public Property ObligadoTributario As ObligadoTributario
        Get
            Return _obligadoTributario
        End Get
        Set(value As ObligadoTributario)
            _obligadoTributario = value
        End Set
    End Property

    Private _obligadoTributario As ObligadoTributario
End Class
