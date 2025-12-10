Imports System

Public Class ObligadoTributario
	Private _empresa As String
	Private _nif As String
	Private _nombreRazon As String
	Private _apellido1 As String
	Private _apellido2 As String
	Private _persona As ObligadoTributario.TipoPersona
	Private _modelo As ObligadoTributario.ModeloHacienda
	Private _rutaCertificado As String
	Private _passCertificado As String
	Private _certificadoPem As String
	Private _clavePrivadaPem As String
	Private _test As Boolean
	Private _hacienda As Integer

	Friend Enum TipoPersona
		personajuridica
		personafisica
	End Enum

	Friend Enum ModeloHacienda
		modelo140
		modelo240
	End Enum


	Public Property Empresa As String
		Get
			Return Me._empresa
		End Get
		Set(value As String)
			Me._empresa = value
		End Set
	End Property

	Public Property Nif As String
		Get
			Return Me._nif
		End Get
		Set(value As String)
			Me._nif = value
		End Set
	End Property

	Public Property NombreRazon As String
		Get
			Return Me._nombreRazon
		End Get
		Set(value As String)
			Me._nombreRazon = value
		End Set
	End Property

	Public Property Apellido1 As String
		Get
			Return Me._apellido1
		End Get
		Set(value As String)
			Me._apellido1 = value
		End Set
	End Property

	Public Property Apellido2 As String
		Get
			Return Me._apellido2
		End Get
		Set(value As String)
			Me._apellido2 = value
		End Set
	End Property

	Public Property RutaCertificado As String
		Get
			Return Me._rutaCertificado
		End Get
		Set(value As String)
			Me._rutaCertificado = value
		End Set
	End Property

	Public Property PassCertificado As String
		Get
			Return Me._passCertificado
		End Get
		Set(value As String)
			Me._passCertificado = value
		End Set
	End Property

	Public Property CertificadoPem As String
		Get
			Return Me._certificadoPem
		End Get
		Set(value As String)
			Me._certificadoPem = value
		End Set
	End Property

	Public Property ClavePrivadaPem As String
		Get
			Return Me._clavePrivadaPem
		End Get
		Set(value As String)
			Me._clavePrivadaPem = value
		End Set
	End Property

	Public Property Test As Boolean
		Get
			Return Me._test
		End Get
		Set(value As Boolean)
			Me._test = value
		End Set
	End Property

	Public Property Hacienda As Integer
		Get
			Return Me._hacienda
		End Get
		Set(value As Integer)
			Me._hacienda = value
		End Set
	End Property

	Friend Property Persona As ObligadoTributario.TipoPersona
		Get
			Return Me._persona
		End Get
		Set(value As ObligadoTributario.TipoPersona)
			Me._persona = value
		End Set
	End Property

	Friend Property Modelo As ObligadoTributario.ModeloHacienda
		Get
			Return Me._modelo
		End Get
		Set(value As ObligadoTributario.ModeloHacienda)
			Me._modelo = value
		End Set
	End Property


End Class
