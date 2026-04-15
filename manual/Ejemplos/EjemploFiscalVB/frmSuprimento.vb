Option Strict Off
Option Explicit On
Friend Class frmSuprimento
	Inherits System.Windows.Forms.Form
	Private Sub cmdCancelar_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles cmdCancelar.Click
		Me.Close()
	End Sub
	
	Private Sub cmdOK_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles cmdOK.Click
		'Función que configura un valor para Provision, donde los parámentros son el valor y la forma de pago.
		Retorno = Bematech_FI_Provision(txtValor.Text, txtFormaPago.Text)
		Call VerificaRetornoImpresora("", "", Retorno, Me.Text)
		
		If Retorno = 1 Then
			Me.Close()
		End If
	End Sub
End Class