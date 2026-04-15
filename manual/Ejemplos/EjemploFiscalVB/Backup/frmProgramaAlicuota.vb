Option Strict Off
Option Explicit On
Friend Class frmProgramaAlicuota
	Inherits System.Windows.Forms.Form
	Private Sub cmdCerrar_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles cmdCerrar.Click
		Me.Close()
	End Sub
	
	Private Sub cmdOK_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles cmdOK.Click
		Dim SituacionTributaria As Object
		If Option1.Checked = True Then
			'UPGRADE_WARNING: Couldn't resolve default property of object SituacionTributaria. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			SituacionTributaria = "0"
		Else
			'UPGRADE_WARNING: Couldn't resolve default property of object SituacionTributaria. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			SituacionTributaria = "1"
		End If
		'Función que configura un valor para una alicuota
		'UPGRADE_WARNING: Couldn't resolve default property of object SituacionTributaria. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		Retorno = Bematech_FI_ProgramaAlicuota(txtAlicuota.Text, SituacionTributaria)
		Call VerificaRetornoImpresora("", "", Retorno, "Programación de Alicuotas")
		
		txtAlicuota.Text = ""
		txtAlicuota.Focus()
	End Sub
End Class