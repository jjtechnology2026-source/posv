Option Strict Off
Option Explicit On
Module Declaraciones
	' Funciones de Inicialización
	
	Public Declare Function Bematech_FI_CambiaSimboloMoneda Lib "BEMAFI32.DLL" (ByVal SimboloMoneda As String) As Short
	Public Declare Function Bematech_FI_ProgramaAlicuota Lib "BEMAFI32.DLL" (ByVal Alicuota As String, ByVal ICMS_ISS As Short) As Short
	Public Declare Function Bematech_FI_ProgramaHorarioDeVerano Lib "BEMAFI32.DLL" () As Short
	Public Declare Function Bematech_FI_CrearDepartamento Lib "BEMAFI32.DLL" (ByVal Indice As Short, ByVal Departamento As String) As Short
	Public Declare Function Bematech_FI_CrearTotalizadorSinIcms Lib "BEMAFI32.DLL" (ByVal Indice As Short, ByVal Totalizador As String) As Short
	Public Declare Function Bematech_FI_ProgramaRedondeo Lib "BEMAFI32.DLL" () As Short
	Public Declare Function Bematech_FI_ProgramaTruncamiento Lib "BEMAFI32.DLL" () As Short
	Public Declare Function Bematech_FI_LineasEntreCupones Lib "BEMAFI32.DLL" (ByVal Lineas As Short) As Short
	Public Declare Function Bematech_FI_EspacioEntreLineas Lib "BEMAFI32.DLL" (ByVal Dots As Short) As Short
	Public Declare Function Bematech_FI_FuerzaImpactoAgujas Lib "BEMAFI32.DLL" (ByVal FuerzaImpacto As Short) As Short
	
	' Funciones do Cupon Fiscal
	
	Public Declare Function Bematech_FI_AbreCupon Lib "BEMAFI32.DLL" (ByVal RIF As String) As Short
	Public Declare Function Bematech_FI_AbreComprobanteDeVenta Lib "BEMAFI32.DLL" (ByVal RIF As String, ByVal Nombre As String) As Short
	Public Declare Function Bematech_FI_AbreComprobanteDeVentaEx Lib "BEMAFI32.DLL" (ByVal RIF As String, ByVal Nombre As String, ByVal Direccion As String) As Short
	Public Declare Function Bematech_FI_AbreNotaDeCredito Lib "BEMAFI32.DLL" (ByVal Nombre As String, ByVal NumeroSerie As String, ByVal RIF As String, ByVal Dia As String, ByVal Mes As String, ByVal Ano As String, ByVal Hora As String, ByVal Minuto As String, ByVal Secundo As String, ByVal COO As String) As Short
	Public Declare Function Bematech_FI_DevolucionArticulo Lib "BEMAFI32.DLL" (ByVal Codigo As String, ByVal Descripcion As String, ByVal Alicuota As String, ByVal TipoCantidad As String, ByVal Cantidad As String, ByVal CasasDecimales As Short, ByVal ValorUnit As String, ByVal TipoDescuento As String, ByVal ValorDesc As String) As Short
	Public Declare Function Bematech_FI_VendeArticulo Lib "BEMAFI32.DLL" (ByVal Codigo As String, ByVal Descripcion As String, ByVal Alicuota As String, ByVal TipoCantidad As String, ByVal Cantidad As String, ByVal CasasDecimales As Short, ByVal ValorUnitario As String, ByVal TipoDescuento As String, ByVal Descuento As String) As Short
	Public Declare Function Bematech_FI_AnulaArticuloAnterior Lib "BEMAFI32.DLL" () As Short
	Public Declare Function Bematech_FI_AnulaArticuloGenerico Lib "BEMAFI32.DLL" (ByVal NumeroArticulo As String) As Short
	Public Declare Function Bematech_FI_AnulaCupon Lib "BEMAFI32.DLL" () As Short
	Public Declare Function Bematech_FI_CierraCuponReducido Lib "BEMAFI32.DLL" (ByVal FormaPago As String, ByVal Mensaje As String) As Short
	Public Declare Function Bematech_FI_CierraCupon Lib "BEMAFI32.DLL" (ByVal FormaPago As String, ByVal DescuentoIncremento As String, ByVal TipoDescuentoIncremento As String, ByVal ValorIncrementoDescuento As String, ByVal ValorPago As String, ByVal Mensaje As String) As Short
	Public Declare Function Bematech_FI_VendeArticuloDepartamento Lib "BEMAFI32.DLL" (ByVal Codigo As String, ByVal Descripcion As String, ByVal Alicuota As String, ByVal ValorUnitario As String, ByVal Cantidad As String, ByVal Acrecimo As String, ByVal Descuento As String, ByVal IndiceDepartamento As String, ByVal UnidadMedida As String) As Short
	Public Declare Function Bematech_FI_ExtenderDescripcionArticulo Lib "BEMAFI32.DLL" (ByVal Descripcion As String) As Short
	Public Declare Function Bematech_FI_UsaUnidadMedida Lib "BEMAFI32.DLL" (ByVal UnidadMedida As String) As Short
	Public Declare Function Bematech_FI_RectificaFormasPago Lib "BEMAFI32.DLL" (ByVal FormaOrigen As String, ByVal FormaDestino As String, ByVal Valor As String) As Short
	Public Declare Function Bematech_FI_IniciaCierreCupon Lib "BEMAFI32.DLL" (ByVal IncrementoDescuento As String, ByVal TipoIncrementoDescuento As String, ByVal ValorIncrementoDescuento As String) As Short
	Public Declare Function Bematech_FI_EfectuaFormaPago Lib "BEMAFI32.DLL" (ByVal FormaPago As String, ByVal ValorFormaPago As String) As Short
	Public Declare Function Bematech_FI_EfectuaFormaPagoDescripcionForma Lib "BEMAFI32.DLL" (ByVal FormaPago As String, ByVal ValorFormaPago As String, ByVal DescripcionOpcional As String) As Short
	Public Declare Function Bematech_FI_FinalizarCierreCupon Lib "BEMAFI32.DLL" (ByVal Mensaje As String) As Short
	
	' Funciones de los Informes Fiscales
	
	Public Declare Function Bematech_FI_LecturaX Lib "BEMAFI32.DLL" () As Short
	Public Declare Function Bematech_FI_LecturaXSerial Lib "BEMAFI32.DLL" () As Short
	Public Declare Function Bematech_FI_ReduccionZ Lib "BEMAFI32.DLL" (ByVal Fecha As String, ByVal Hora As String) As Short
	Public Declare Function Bematech_FI_InformeGerencial Lib "BEMAFI32.DLL" (ByVal cTexto As String) As Short
	Public Declare Function Bematech_FI_InformeGerencialTEF Lib "BEMAFI32.DLL" (ByVal cTexto As String) As Short
	Public Declare Function Bematech_FI_CierraInformeGerencial Lib "BEMAFI32.DLL" () As Short
	Public Declare Function Bematech_FI_LecturaMemoriaFiscalFecha Lib "BEMAFI32.DLL" (ByVal cFechaInicial As String, ByVal cFechaFinal As String) As Short
	Public Declare Function Bematech_FI_LecturaMemoriaFiscalReduccion Lib "BEMAFI32.DLL" (ByVal cReduccionInicial As String, ByVal cReduccionFinal As String) As Short
	Public Declare Function Bematech_FI_LecturaMemoriaFiscalSerialFecha Lib "BEMAFI32.DLL" (ByVal cFechaInicial As String, ByVal cFechaFinal As String) As Short
	Public Declare Function Bematech_FI_LecturaMemoriaFiscalSerialReduccion Lib "BEMAFI32.DLL" (ByVal cReduccionInicial As String, ByVal cReduccionFinal As String) As Short
	
	' Funciones de las Operaciones No Fiscales
	
	Public Declare Function Bematech_FI_RecebimientoNoFiscal Lib "BEMAFI32.DLL" (ByVal IndiceTotalizador As String, ByVal Valor As String, ByVal FormaPago As String) As Short
	Public Declare Function Bematech_FI_AbreComprobanteNoFiscalVinculado Lib "BEMAFI32.DLL" (ByVal FormaPago As String, ByVal Valor As String, ByVal NumeroCupon As String) As Short
	Public Declare Function Bematech_FI_ImprimeComprobanteNoFiscalVinculado Lib "BEMAFI32.DLL" (ByVal Texto As String) As Short
	Public Declare Function Bematech_FI_UsaComprobanteNoFiscalVinculadoTEF Lib "BEMAFI32.DLL" (ByVal Texto As String) As Short
	Public Declare Function Bematech_FI_CierraComprobanteNoFiscalVinculado Lib "BEMAFI32.DLL" () As Short
	Public Declare Function Bematech_FI_Sangria Lib "BEMAFI32.DLL" (ByVal Valor As String) As Short
	Public Declare Function Bematech_FI_Provision Lib "BEMAFI32.DLL" (ByVal Valor As String, ByVal FormaPago As String) As Short
	
	' Funciones de Informaciones de la Impresora
	
	Public Declare Function Bematech_FI_NumeroSerie Lib "BEMAFI32.DLL" (ByVal NumeroSerie As String) As Short
	Public Declare Function Bematech_FI_SubTotal Lib "BEMAFI32.DLL" (ByVal SubTotal As String) As Short
	Public Declare Function Bematech_FI_NumeroCupon Lib "BEMAFI32.DLL" (ByVal NumeroCupon As String) As Short
	Public Declare Function Bematech_FI_VersionFirmware Lib "BEMAFI32.DLL" (ByVal VersionFirmware As String) As Short
	Public Declare Function Bematech_FI_CGC_IE Lib "BEMAFI32.DLL" (ByVal CGC As String, ByVal IE As String) As Short
	Public Declare Function Bematech_FI_GranTotal Lib "BEMAFI32.DLL" (ByVal GranTotal As String) As Short
	Public Declare Function Bematech_FI_Cancelamientos Lib "BEMAFI32.DLL" (ByVal ValorCancelamientos As String) As Short
	Public Declare Function Bematech_FI_Descuentos Lib "BEMAFI32.DLL" (ByVal ValorDescuentos As String) As Short
	Public Declare Function Bematech_FI_NumeroOperacionesNoFiscales Lib "BEMAFI32.DLL" (ByVal NumeroOperaciones As String) As Short
	Public Declare Function Bematech_FI_NumeroCuponesAnulados Lib "BEMAFI32.DLL" (ByVal NumeroCancelamientos As String) As Short
	Public Declare Function Bematech_FI_NumeroIntervenciones Lib "BEMAFI32.DLL" (ByVal NumeroIntervenciones As String) As Short
	Public Declare Function Bematech_FI_NumeroReducciones Lib "BEMAFI32.DLL" (ByVal NumeroReducciones As String) As Short
	Public Declare Function Bematech_FI_NumeroSustituicionesPropietario Lib "BEMAFI32.DLL" (ByVal NumeroSustituiciones As String) As Short
	Public Declare Function Bematech_FI_UltimoArticuloVendido Lib "BEMAFI32.DLL" (ByVal NumeroArticulo As String) As Short
	Public Declare Function Bematech_FI_ClichePropietario Lib "BEMAFI32.DLL" (ByVal Cliche As String) As Short
	Public Declare Function Bematech_FI_NumeroCaja Lib "BEMAFI32.DLL" (ByVal NumeroCaja As String) As Short
	Public Declare Function Bematech_FI_NumeroTienda Lib "BEMAFI32.DLL" (ByVal NumeroTienda As String) As Short
	Public Declare Function Bematech_FI_SimboloMoneda Lib "BEMAFI32.DLL" (ByVal SimboloMoneda As String) As Short
	Public Declare Function Bematech_FI_MinutosPrendida Lib "BEMAFI32.DLL" (ByVal Minutos As String) As Short
	Public Declare Function Bematech_FI_MinutosImprimiendo Lib "BEMAFI32.DLL" (ByVal Minutos As String) As Short
	Public Declare Function Bematech_FI_VerificaModoOperacion Lib "BEMAFI32.DLL" (ByVal Modo As String) As Short
	Public Declare Function Bematech_FI_VerificaEpromConectada Lib "BEMAFI32.DLL" (ByVal Flag As String) As Short
	Public Declare Function Bematech_FI_FlagsFiscales Lib "BEMAFI32.DLL" (ByRef Flag As Short) As Short
	Public Declare Function Bematech_FI_ValorPagoUltimoCupon Lib "BEMAFI32.DLL" (ByVal ValorCupon As String) As Short
	Public Declare Function Bematech_FI_FechaHoraImpresora Lib "BEMAFI32.DLL" (ByVal Fecha As String, ByVal Hora As String) As Short
	Public Declare Function Bematech_FI_ContadoresTotalizadoresNoFiscales Lib "BEMAFI32.DLL" (ByVal Contadores As String) As Short
	Public Declare Function Bematech_FI_VerificaTotalizadoresNoFiscales Lib "BEMAFI32.DLL" (ByVal Totalizadores As String) As Short
	Public Declare Function Bematech_FI_FechaHoraReducion Lib "BEMAFI32.DLL" (ByVal Fecha As String, ByVal Hora As String) As Short
	Public Declare Function Bematech_FI_FechaMovimiento Lib "BEMAFI32.DLL" (ByVal Fecha As String) As Short
	Public Declare Function Bematech_FI_VerificaTruncamiento Lib "BEMAFI32.DLL" (ByVal Flag As String) As Short
	Public Declare Function Bematech_FI_Agregado Lib "BEMAFI32.DLL" (ByVal ValorIncrementos As String) As Short
	Public Declare Function Bematech_FI_ContadorBilletePasaje Lib "BEMAFI32.DLL" (ByVal ContadorPasaje As String) As Short
	Public Declare Function Bematech_FI_VerificaAlicuotasIss Lib "BEMAFI32.DLL" (ByVal AlicuotasIss As String) As Short
	Public Declare Function Bematech_FI_VerificaFormasPago Lib "BEMAFI32.DLL" (ByVal Formas As String) As Short
	Public Declare Function Bematech_FI_VerificaRecebimientoNoFiscal Lib "BEMAFI32.DLL" (ByVal Recebimientos As String) As Short
	Public Declare Function Bematech_FI_VerificaDepartamentos Lib "BEMAFI32.DLL" (ByVal Departamentos As String) As Short
	Public Declare Function Bematech_FI_VerificaTipoImpresora Lib "BEMAFI32.DLL" (ByRef TipoImpresora As String) As Short
	Public Declare Function Bematech_FI_VerificaTotalizadoresParciales Lib "BEMAFI32.DLL" (ByVal cTotalizadores As String) As Short
	Public Declare Function Bematech_FI_RetornoAlicuotas Lib "BEMAFI32.DLL" (ByVal cAliquotas As String) As Short
	Public Declare Function Bematech_FI_DatosUltimaReduccion Lib "BEMAFI32.DLL" (ByVal datosreduccion As String) As Short
	Public Declare Function Bematech_FI_MonitoramentoPapel Lib "BEMAFI32.DLL" (ByRef Lineas As String) As Short
	Public Declare Function Bematech_FI_ValorFormaPago Lib "BEMAFI32.DLL" (ByVal FormaPago As String, ByVal Valor As String) As Short
	Public Declare Function Bematech_FI_ValorTotalizadorNoFiscal Lib "BEMAFI32.DLL" (ByVal Totalizador As String, ByVal Valor As String) As Short
	
	' Funciones de Autenticación
	
	Public Declare Function Bematech_FI_Autenticacion Lib "BEMAFI32.DLL" () As Short
	Public Declare Function Bematech_FI_ProgramaCaracterAutenticacion Lib "BEMAFI32.DLL" (ByVal Parametros As String) As Short
	
	' Funciones de Gaveta de Dinero
	
	Public Declare Function Bematech_FI_AccionaGaveta Lib "BEMAFI32.DLL" () As Short
	Public Declare Function Bematech_FI_VerificaEstadoGaveta Lib "BEMAFI32.DLL" (ByRef EstadoGaveta As Short) As Short
	
	' Otras Funciones
	
	Public Declare Function Bematech_FI_ResetaImpresora Lib "BEMAFI32.DLL" () As Short
	Public Declare Function Bematech_FI_AbrePuertaSerial Lib "BEMAFI32.DLL" () As Short
	Public Declare Function Bematech_FI_VerificaEstadoImpresora Lib "BEMAFI32.DLL" (ByRef ACK As Short, ByRef ST1 As Short, ByRef ST2 As Short) As Short
	Public Declare Function Bematech_FI_RetornoImpresora Lib "BEMAFI32.DLL" (ByRef ACK As Short, ByRef ST1 As Short, ByRef ST2 As Short) As Short
	Public Declare Function Bematech_FI_CierraPuertaSerial Lib "BEMAFI32.DLL" () As Short
	Public Declare Function Bematech_FI_VerificaImpresoraPrendida Lib "BEMAFI32.DLL" () As Short
	Public Declare Function Bematech_FI_ImprimeConfiguracionesImpresora Lib "BEMAFI32.DLL" () As Short
	Public Declare Function Bematech_FI_ImprimeDepartamentos Lib "BEMAFI32.DLL" () As Short
	Public Declare Function Bematech_FI_AperturaDelDia Lib "BEMAFI32.DLL" (ByVal Valor As String, ByVal FormaPago As String) As Short
	Public Declare Function Bematech_FI_CierreDelDia Lib "BEMAFI32.DLL" () As Short
	Public Declare Function Bematech_FI_ImpresionCarne Lib "BEMAFI32.DLL" (ByVal Titulo As String, ByVal Percelas As String, ByVal Fechas As Short, ByVal Cantidad As Short, ByVal Texto As String, ByVal Cliente As String, ByVal RG_CPF As String, ByVal Cupon As String, ByVal Vias As Short, ByVal Firma As Short) As Short
	Public Declare Function Bematech_FI_InfoBalanza Lib "BEMAFI32.DLL" (ByVal Puerta As String, ByVal Modelo As Short, ByVal Peso As String, ByVal PrecioKilo As String, ByVal Total As String) As Short
	Public Declare Function Bematech_FI_VersionDll Lib "BEMAFI32.DLL" (ByVal Version As String) As Short
	Public Declare Function Bematech_FI_LeerArchivoRetorno Lib "BEMAFI32.DLL" (ByVal Retorno As String) As Short

	'UPGRADE_ISSUE: Declaring a parameter 'As Any' is not supported. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="FAE78A8D-8978-4FD4-8208-5B7324A8F795"'
	'Public Declare Function GetPrivateProfileString Lib "kernel32"  Alias "GetPrivateProfileStringA"(ByVal LpAplicationName As String, ByVal LpKeyName As Any, ByVal lpDefault As String, ByVal lpReturnString As String, ByVal nSize As Integer, ByVal lpFilename As String) As Integer
	Public Declare Function GetSystemDirectory Lib "kernel32"  Alias "GetSystemDirectoryA"(ByVal lpBuffer As String, ByVal nSize As Integer) As Integer
	
	Public Retorno As Short
	Public Funcion As Short
	Public LocalRetorno As String
	Public ArqRetorno As String
End Module