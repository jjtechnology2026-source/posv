Option Strict Off
Option Explicit On
Imports VB = Microsoft.VisualBasic
Friend Class frmMain
	Inherits System.Windows.Forms.Form
	
	Private Sub abrircajon_Click()
		Retorno = Bematech_FI_AccionaGaveta()
		'Función que analisa el retorno de la impressora
		Call VerificaRetornoImpresora("", "", Retorno, "Accionamento de la Gaveta")
	End Sub
	
	Public Sub abrecompex_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles abrecompex.Click
		Dim iRetorno As Object
		Dim cDireccion As Object
		Dim cNombre As Object
		Dim cRIF As Object
		'UPGRADE_WARNING: Couldn't resolve default property of object cRIF. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		cRIF = "123.456.789-10"
		'UPGRADE_WARNING: Couldn't resolve default property of object cNombre. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		cNombre = "Jose da Silva"
		'UPGRADE_WARNING: Couldn't resolve default property of object cDireccion. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		cDireccion = "Calle sin Fin"
		'UPGRADE_WARNING: Couldn't resolve default property of object cDireccion. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object cNombre. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object cRIF. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object iRetorno. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		iRetorno = Bematech_FI_AbreComprobanteDeVentaEx(cRIF, cNombre, cDireccion)
		
		'Función que analisa el retorno de la impressora
		Call VerificaRetornoImpresora("", "", Retorno, "Emisión de Comprobante Fiscal")
	End Sub
	
	Public Sub abrenotacredito_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles abrenotacredito.Click
		Dim iRetorno As Object
		Dim cCOO As Object
		Dim cSecundo As Object
		Dim cMinuto As Object
		Dim cHora As Object
		Dim cAno As Object
		Dim cMes As Object
		Dim cDia As Object
		Dim cRIF As Object
		Dim cNumeroSerie As Object
		Dim cNombre As Object
		'UPGRADE_WARNING: Couldn't resolve default property of object cNombre. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		cNombre = "Juan Carlos"
		'UPGRADE_WARNING: Couldn't resolve default property of object cNumeroSerie. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		cNumeroSerie = "123456789101112"
		'UPGRADE_WARNING: Couldn't resolve default property of object cRIF. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		cRIF = "123.456.789-10"
		'UPGRADE_WARNING: Couldn't resolve default property of object cDia. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		cDia = "01"
		'UPGRADE_WARNING: Couldn't resolve default property of object cMes. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		cMes = "01"
		'UPGRADE_WARNING: Couldn't resolve default property of object cAno. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		cAno = "06"
		'UPGRADE_WARNING: Couldn't resolve default property of object cHora. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		cHora = "09"
		'UPGRADE_WARNING: Couldn't resolve default property of object cMinuto. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		cMinuto = "30"
		'UPGRADE_WARNING: Couldn't resolve default property of object cSecundo. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		cSecundo = "07"
		'UPGRADE_WARNING: Couldn't resolve default property of object cCOO. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		cCOO = "123456"
		'UPGRADE_WARNING: Couldn't resolve default property of object cCOO. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object cSecundo. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object cMinuto. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object cHora. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object cAno. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object cMes. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object cDia. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object cRIF. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object cNumeroSerie. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object cNombre. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object iRetorno. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		iRetorno = Bematech_FI_AbreNotaDeCredito(cNombre, cNumeroSerie, cRIF, cDia, cMes, cAno, cHora, cMinuto, cSecundo, cCOO)
		
		'Función que analisa el retorno de la impressora
		Call VerificaRetornoImpresora("", "", Retorno, "Emisión de Nota de Crédito")
	End Sub
	
	Public Sub abrircupon_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles abrircupon.Click
		Dim cNombre As Object
		Dim cRIF As Object
		'UPGRADE_WARNING: Couldn't resolve default property of object cRIF. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		cRIF = "123.456.789-10"
		'UPGRADE_WARNING: Couldn't resolve default property of object cNombre. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		cNombre = "Fulano"
		'UPGRADE_WARNING: Couldn't resolve default property of object cNombre. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object cRIF. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		Retorno = Bematech_FI_AbreComprobanteDeVenta(cRIF, cNombre)
		
		'Función que analisa el retorno de la impressora
		Call VerificaRetornoImpresora("", "", Retorno, "Emisión de Comprobante Fiscal")
	End Sub
	
	Public Sub alicuotasreg_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles alicuotasreg.Click
		Dim Alicuotas As String
		
		Alicuotas = Space(79)
		
		Retorno = Bematech_FI_RetornoAlicuotas(Alicuotas)
		Call VerificaRetornoImpresora("Alicuotas Registradas: ", Alicuotas, Retorno, "Información de la Impresora")
		
	End Sub
	
	Public Sub anulaarticulo_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles anulaarticulo.Click
		Retorno = Bematech_FI_AnulaArticuloAnterior()
		'Función que analisa el retorno de la impresora
		Call VerificaRetornoImpresora("", "", Retorno, "Emisión de Cupón Fiscal")
	End Sub
	
	Public Sub anulaciones_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles anulaciones.Click
		
		Dim ValorAnulaciones As String
		
		ValorAnulaciones = Space(14)
		
		
		Retorno = Bematech_FI_Cancelamientos(ValorAnulaciones)
		ValorAnulaciones = Mid(ValorAnulaciones, 1, 12) & "," & Mid(ValorAnulaciones, 13, 2)
		Call VerificaRetornoImpresora("Valor de las anulaciones: ", ValorAnulaciones, Retorno, "Información de la Impresora")
		
	End Sub
	
	Public Sub anulacupon_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles anulacupon.Click
		Retorno = Bematech_FI_AnulaCupon()
		'Función que analisa el retorno de la impresora
		Call VerificaRetornoImpresora("", "", Retorno, "Emisión de Cupón Fiscal")
	End Sub
	
	Public Sub cerrarinforme_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles cerrarinforme.Click
		Retorno = Bematech_FI_CierraInformeGerencial()
		Call VerificaRetornoImpresora("", "", Retorno, "Cierre del Informe Gerencial")
	End Sub
	
	Public Sub cgc_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles cgc.Click
		Dim cgc As String
		Dim IE As String
		Dim CGCIE As String
		
		If (LocalRetorno = "1") Then 'Grava retorno em arquivo
			cgc = Space(1)
			IE = Space(1)
		Else
			cgc = Space(18)
			IE = Space(15)
		End If
		
		Retorno = Bematech_FI_CGC_IE(cgc, IE)
		CGCIE = "CGC: " & cgc & vbCrLf & " IE    : " & IE
		Call VerificaRetornoImpresora(" ", CGCIE, Retorno, "Informaciones de la Impresora")
		
	End Sub
	
	Public Sub cierracomprobante_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles cierracomprobante.Click
		Retorno = Bematech_FI_CierraComprobanteNoFiscalVinculado()
		Call VerificaRetornoImpresora("", "", Retorno, "Cierre del Comprobante No Fiscal Vinculado")
		
	End Sub
	
	Public Sub comprobantenofiscal_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles comprobantenofiscal.Click
		frmAbreComprobanteNoFiscalVinculado.Show()
	End Sub
	
	Public Sub datosreduccion_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles datosreduccion.Click
		Dim datosreduccion As String
		Dim DatosReduccionAux As String
		
		datosreduccion = Space(631)
		
		Retorno = Bematech_FI_DatosUltimaReduccion(datosreduccion)
		DatosReduccionAux = vbCr & vbLf & vbLf & datosreduccion
		Call VerificaRetornoImpresora("Datos de la Ultima Reducción: ", datosreduccion, Retorno, "Información de la Impresora")
		
	End Sub
	
	Public Sub descuentos_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles descuentos.Click
		Dim ValorDescuentos As String
		
		ValorDescuentos = Space(14)
		
		
		Retorno = Bematech_FI_Descuentos(ValorDescuentos)
		ValorDescuentos = Mid(ValorDescuentos, 1, 12) & "," & Mid(ValorDescuentos, 13, 2)
		Call VerificaRetornoImpresora("Valor de los Descuentos: ", ValorDescuentos, Retorno, "Información de la Impresora")
		
	End Sub
	
	Public Sub devarticulo_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles devarticulo.Click
		Dim cValorDesc As Object
		Dim cTipoDescuento As Object
		Dim cValorUnit As Object
		Dim iCasasDecimales As Object
		Dim cCantidad As Object
		Dim cTipoCantidad As Object
		Dim cAlicuota As Object
		Dim cDescripcion As Object
		Dim cCodigo As Object
		'UPGRADE_WARNING: Couldn't resolve default property of object cCodigo. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		cCodigo = "123"
		'UPGRADE_WARNING: Couldn't resolve default property of object cDescripcion. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		cDescripcion = "Boligrafo"
		'UPGRADE_WARNING: Couldn't resolve default property of object cAlicuota. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		cAlicuota = "II"
		'UPGRADE_WARNING: Couldn't resolve default property of object cTipoCantidad. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		cTipoCantidad = "I"
		'UPGRADE_WARNING: Couldn't resolve default property of object cCantidad. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		cCantidad = "10"
		'UPGRADE_WARNING: Couldn't resolve default property of object iCasasDecimales. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		iCasasDecimales = 2
		'UPGRADE_WARNING: Couldn't resolve default property of object cValorUnit. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		cValorUnit = "0,25"
		'UPGRADE_WARNING: Couldn't resolve default property of object cTipoDescuento. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		cTipoDescuento = "%"
		'UPGRADE_WARNING: Couldn't resolve default property of object cValorDesc. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		cValorDesc = "0000"
		
		'UPGRADE_WARNING: Couldn't resolve default property of object cValorDesc. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object cTipoDescuento. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object cValorUnit. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object iCasasDecimales. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object cCantidad. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object cTipoCantidad. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object cAlicuota. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object cDescripcion. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object cCodigo. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		Retorno = Bematech_FI_DevolucionArticulo(cCodigo, cDescripcion, cAlicuota, cTipoCantidad, cCantidad, iCasasDecimales, cValorUnit, cTipoDescuento, cValorDesc)
		
		'Función que analisa el retorno de la impressora
		Call VerificaRetornoImpresora("", "", Retorno, "Emisión de Comprobante Fiscal")
	End Sub
	
	Public Sub empiezacierre_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles empiezacierre.Click
		frmEmpiezaCierreCupon.Show()
	End Sub
	
	Public Sub finalizacierre_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles finalizacierre.Click
		frmFinalizaCierreCupon.Show()
	End Sub
	
	Private Sub frmMain_Load(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles MyBase.Load
		'LocalRetorno = LeeParametrosIni("Sistema", "Retorno")
		'If LocalRetorno = "-2" Then
		'	LocalRetorno = "0" 'retorna el valor en la variable
		'Else
		'	LocalRetorno = VB.Left(LocalRetorno, 1)
		'End If

		'ArqRetorno = LeeParametrosIni("Sistema", "Path")
		'If Trim(ArqRetorno) <> "" Then
		'	If VB.Right(ArqRetorno, 1) <> "\" Then
		'		ArqRetorno = ArqRetorno & "\"
		'	End If
		'End If
		'ArqRetorno = ArqRetorno & "Retorno.txt"


	End Sub
	
	
	Public Sub formadepago_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles formadepago.Click
		frmEfectuaFormaPago.Show()
	End Sub
	
	Public Sub incrementos_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles incrementos.Click
		Dim ValorIncrementos As String
		
		ValorIncrementos = Space(14)
		
		Retorno = Bematech_FI_Agregado(ValorIncrementos)
		ValorIncrementos = Mid(ValorIncrementos, 1, 12) & "," & Mid(ValorIncrementos, 13, 2)
		Call VerificaRetornoImpresora("Valor de los Incrementos: ", ValorIncrementos, Retorno, "Información de la Impresora")
		
	End Sub
	
	Public Sub informegerencial_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles informegerencial.Click
		frmInformeGerencial.Show()
	End Sub
	
	Public Sub lecturax_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles lecturax.Click
		Retorno = Bematech_FI_LecturaX()
		Call VerificaRetornoImpresora("", "", Retorno, "Lectura X")
	End Sub
	
	Public Sub lexturaxserial_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles lexturaxserial.Click
		'UPGRADE_WARNING: Screen property Screen.MousePointer has a new behavior. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6BA9B8D2-2A32-4B6E-8D36-44949974A5B4"'
		'System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
		Retorno = Bematech_FI_LecturaXSerial()
		If VerificaRetornoImpresora("", "", Retorno, "Lectura X por la Serial") Then
			Call ExibeArquivoRetorno()
		End If
		'UPGRADE_ISSUE: Unable to determine which constant to upgrade vbNormal to. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="B3B44E51-B5F1-4FD7-AA29-CAD31B71F487"'
		'UPGRADE_ISSUE: Screen property Screen.MousePointer does not support custom mousepointers. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="45116EAB-7060-405E-8ABE-9DBB40DC2E86"'
		'UPGRADE_WARNING: Screen property Screen.MousePointer has a new behavior. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6BA9B8D2-2A32-4B6E-8D36-44949974A5B4"'
		'System.Windows.Forms.Cursor.Current = vbNormal
	End Sub
	
	Public Sub programaalicuota_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles programaalicuota.Click
		frmProgramaAlicuota.Show()
	End Sub
	
	Public Sub programacaracter_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles programacaracter.Click
		Retorno = Bematech_FI_ProgramaCaracterAutenticacion("001,002,004,008,016,032,064,128,064, 032,016,008,004,002,129,129,129,129")
	End Sub
	
	Public Sub programaredondeo_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles programaredondeo.Click
		Retorno = Bematech_FI_ProgramaRedondeo()
		Call VerificaRetornoImpresora("", "", Retorno, "Redondeo")
	End Sub
	
	Public Sub programatruncamiento_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles programatruncamiento.Click
		Retorno = Bematech_FI_ProgramaTruncamiento()
		Call VerificaRetornoImpresora("", "", Retorno, "Truncamiento")
	End Sub
	
	Public Sub provision_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles provision.Click
		frmSuprimento.Show()
	End Sub
	
	Public Sub reeduccionz_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles reeduccionz.Click
		Retorno = Bematech_FI_ReduccionZ("", "")
		Call VerificaRetornoImpresora("", "", Retorno, "Reducción Z")
	End Sub
	
	Public Sub salir_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles salir.Click
		Retorno = Bematech_FI_CierraPuertaSerial()
		End
	End Sub
	
	Public Sub sangria_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles sangria.Click
		frmSangria.Show()
	End Sub
	
	
	
	
	Public Sub statusgaveta_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles statusgaveta.Click
		Dim statuscajon As Short
		statuscajon = 0
		Retorno = Bematech_FI_VerificaEstadoGaveta(statuscajon)
		'Función que analisa el retorno de la impressora
		If statuscajon = 0 Then
			MsgBox("Cajón Cerrado", MsgBoxStyle.Information + MsgBoxStyle.OKOnly)
		Else
			MsgBox("Cajón Abierto", MsgBoxStyle.Information + MsgBoxStyle.OKOnly)
		End If
	End Sub
	
	Public Sub totparc_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles totparc.Click
		Dim iRetorno As Object
		Dim Totalizadores As String
		
		Totalizadores = Space(480)
		
		'UPGRADE_WARNING: Couldn't resolve default property of object iRetorno. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		iRetorno = Bematech_FI_VerificaTotalizadoresParciales(Totalizadores)
		MsgBox(Totalizadores)
	End Sub
	
	Public Sub utilizacomprobante_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles utilizacomprobante.Click
		frmUtilizaComprobante.Show()
	End Sub
	
	Public Sub vendearticulo_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles vendearticulo.Click
		frmVendeArticulo.Show()
	End Sub
End Class