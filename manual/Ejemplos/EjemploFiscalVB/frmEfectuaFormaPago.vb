Option Strict Off
Option Explicit On
Friend Class frmEfectuaFormaPago
	Inherits System.Windows.Forms.Form
	Private Sub cmdFechar_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles cmdFechar.Click
		Me.Close()
	End Sub
	
	Private Sub cmdOK_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles cmdOK.Click
		'Utilize esa función para efectuar la forma de pago
		Retorno = Bematech_FI_EfectuaFormaPago(ComboFormaPago.Text, txtValorPago.Text)
		
		'Función que analisa el retorno de la impressora
		Call VerificaRetornoImpresora("", "", Retorno, "Forma de Pago")
		
		Me.Close()
	End Sub
End Class