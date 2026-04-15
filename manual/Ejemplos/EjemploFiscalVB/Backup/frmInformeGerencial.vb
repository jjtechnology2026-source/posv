Option Strict Off
Option Explicit On
Friend Class frmInformeGerencial
	Inherits System.Windows.Forms.Form
	Private Sub cmdCancelar_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles cmdCancelar.Click
		Me.Close()
	End Sub
	
	Private Sub cmdOK_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles cmdOK.Click
		'Abre el informe gerencial, imprimindo un texto cualquier
		Retorno = Bematech_FI_InformeGerencial(txtTexto.Text)
		Call VerificaRetornoImpresora("", "", Retorno, "Informe Gerencial")
		Me.Close()
	End Sub
End Class