Option Strict Off
Option Explicit On
Friend Class frmAbreComprobanteNoFiscalVinculado
	Inherits System.Windows.Forms.Form
	Private Sub cmdCancelar_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles cmdCancelar.Click
		Me.Close()
	End Sub
	
	Private Sub cmdOK_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles cmdOK.Click
		'Función para abrir el comprobante no fiscal vinculado, los parámetros pasados son la forma de pago, el valor y el numero del cupón
		Retorno = Bematech_FI_AbreComprobanteNoFiscalVinculado(ComboFormaPago.Text, txtValor.Text, txtCupon.Text)
		'Función que analisa el retorno de la impressora
		Call VerificaRetornoImpresora("", "", Retorno, "Apertura del Comprobante No Fiscal Vinculado")
		If Retorno = 1 Then
			Me.Close()
		End If
	End Sub
End Class