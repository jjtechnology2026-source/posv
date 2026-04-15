Option Strict Off
Option Explicit On
Friend Class frmEmpiezaCierreCupon
	Inherits System.Windows.Forms.Form
	Private Sub cmdCancelar_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles cmdCancelar.Click
		Me.Close()
	End Sub
	
	Private Sub cmdOK_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles cmdOK.Click
		Dim TipoAcrescimoDesconto As Object
		Dim AcrescimoDesconto As Object
		'Verifica si es incremento o descuento
		If optIncremento.Checked = True Then
			'UPGRADE_WARNING: Couldn't resolve default property of object AcrescimoDesconto. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			AcrescimoDesconto = "A" 'Incremento
		Else
			'UPGRADE_WARNING: Couldn't resolve default property of object AcrescimoDesconto. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			AcrescimoDesconto = "D" 'Descuento
		End If
		
		'Verifica si el descuento es por valor o por porcentual
		If optPorValor.Checked = True Then
			'UPGRADE_WARNING: Couldn't resolve default property of object TipoAcrescimoDesconto. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			TipoAcrescimoDesconto = "$" 'valor
		Else
			'UPGRADE_WARNING: Couldn't resolve default property of object TipoAcrescimoDesconto. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			TipoAcrescimoDesconto = "%" 'porcentual
		End If
		'Función que inicia cierre del cupón, retorna la opción, el tipo del incremento/descuento y el valor
		'UPGRADE_WARNING: Couldn't resolve default property of object TipoAcrescimoDesconto. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object AcrescimoDesconto. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		Retorno = Bematech_FI_IniciaCierreCupon(AcrescimoDesconto, TipoAcrescimoDesconto, txtValor.Text)
		'Función que analisa el retorno de la impressora
		Call VerificaRetornoImpresora("", "", Retorno, "Emisión de Cupón Fiscal")
		If Retorno = 1 Then
			Me.Close()
		End If
	End Sub
End Class