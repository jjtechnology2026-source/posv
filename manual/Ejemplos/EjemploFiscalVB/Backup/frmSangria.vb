Option Strict Off
Option Explicit On
Friend Class frmSangria
	Inherits System.Windows.Forms.Form
	Private Sub cmdCancelar_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles cmdCancelar.Click
		Me.Close()
	End Sub
	
	Private Sub cmdOK_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles cmdOK.Click
		'Función para configurar un valor de sangria
		Retorno = Bematech_FI_Sangria(txtValor.Text)
		Call VerificaRetornoImpresora("", "", Retorno, "Sangria")
		Me.Close()
	End Sub
End Class