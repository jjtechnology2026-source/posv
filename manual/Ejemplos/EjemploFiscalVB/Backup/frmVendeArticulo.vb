Option Strict Off
Option Explicit On
Friend Class frmVendeArticulo
	Inherits System.Windows.Forms.Form
	Private Sub cmdFechar_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles cmdFechar.Click
		Me.Close()
	End Sub
	
	Private Sub cmdOK_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles cmdOK.Click
		Dim TipoDesconto As Object
		Dim CasasDecimais As Object
		Dim TipoQuantidade As Object
		'Verifica si la cantidad es entera o fraccionaria
		If optQtdeInteira.Checked = True Then
			'UPGRADE_WARNING: Couldn't resolve default property of object TipoQuantidade. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			TipoQuantidade = "I" 'entera
		Else
			'UPGRADE_WARNING: Couldn't resolve default property of object TipoQuantidade. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			TipoQuantidade = "F" 'fraccionaria
		End If
		
		'Verifica si el valor unitario es con 2 o 3 casas decimales
		If opt2casas.Checked = True Then
			'UPGRADE_WARNING: Couldn't resolve default property of object CasasDecimais. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			CasasDecimais = 2
		Else
			'UPGRADE_WARNING: Couldn't resolve default property of object CasasDecimais. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			CasasDecimais = 3
		End If
		
		'Verifica si el descuento es por valor o por porcentual
		If optDescValor.Checked = True Then
			'UPGRADE_WARNING: Couldn't resolve default property of object TipoDesconto. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			TipoDesconto = "$" 'valor
		Else
			'UPGRADE_WARNING: Couldn't resolve default property of object TipoDesconto. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			TipoDesconto = "%" 'porcentual
		End If
		
		'Captura los strings que estuiveren en los campos especificados
		'UPGRADE_WARNING: Couldn't resolve default property of object TipoDesconto. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object CasasDecimais. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		'UPGRADE_WARNING: Couldn't resolve default property of object TipoQuantidade. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		Retorno = Bematech_FI_VendeArticulo(txtCodigo.Text, txtDescricao.Text, txtAliquota.Text, TipoQuantidade, txtQtde.Text, CasasDecimais, txtValorUnitario.Text, TipoDesconto, txtDesconto.Text)
		
		'Función que analisa el retorno de la impressora
		Call VerificaRetornoImpresora("", "", Retorno, "Emisión de Cupón Fiscal")
	End Sub
End Class