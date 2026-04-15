Option Strict Off
Option Explicit On
Friend Class frmFinalizaCierreCupon
	Inherits System.Windows.Forms.Form
	Private Sub cmdCancelar_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles cmdCancelar.Click
		Me.Close()
	End Sub
	
	Private Sub cmdOK_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles cmdOK.Click
		'Función que finaliza el cierre del cupón, donde el parámetro pasado es un mensaje en el zócalo
		Retorno = Bematech_FI_FinalizarCierreCupon(txtMensaje.Text)
		Call VerificaRetornoImpresora("", "", Retorno, "Emisión de Cupón Fiscal")
		Me.Close()
	End Sub
End Class