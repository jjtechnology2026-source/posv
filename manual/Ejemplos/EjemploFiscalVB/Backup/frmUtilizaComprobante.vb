Option Strict Off
Option Explicit On
Friend Class frmUtilizaComprobante
	Inherits System.Windows.Forms.Form
	Private Sub cmdOK_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles cmdOK.Click
		'Función que imprime un texto en el comprobante no fiscal vinculado
		Retorno = Bematech_FI_ImprimeComprobanteNoFiscalVinculado(txtTexto.Text)
		'Función que analisa el retorno de la impresora
		Call VerificaRetornoImpresora("", "", Retorno, "Comprobante No Fiscal Vinculado")
		Me.Close()
	End Sub
End Class