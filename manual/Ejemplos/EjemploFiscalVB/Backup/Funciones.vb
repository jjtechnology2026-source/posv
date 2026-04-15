Option Strict Off
Option Explicit On
Module Funciones
	
	'Leer los Valores de los parámetros en las secciones del arquivo ini
	Function LeeParametrosIni(ByRef Secion As String, ByRef Label As String) As String
		Dim Tst As Object
		
		Const TamanoParametro As Short = 80
		Dim ParametroIni As New VB6.FixedLengthString(TamanoParametro)
		Dim RetornoFuncion As Object
		Dim ArchivoIni As String
		Dim Contador As Short
		ParametroIni.Value = ""
		
		'UPGRADE_WARNING: Couldn't resolve default property of object RetornoFuncion. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		RetornoFuncion = GetSystemDirectory(ParametroIni.Value, TamanoParametro)
		'UPGRADE_WARNING: Couldn't resolve default property of object RetornoFuncion. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		ArchivoIni = Left(ParametroIni.Value, RetornoFuncion) & "\BemaFI32.ini"
		ParametroIni.Value = ""
		'UPGRADE_WARNING: Couldn't resolve default property of object RetornoFuncion. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		RetornoFuncion = GetPrivateProfileString(Secion, Label, "-2", ParametroIni.Value, TamanoParametro, ArchivoIni)
		'UPGRADE_WARNING: Couldn't resolve default property of object RetornoFuncion. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		RetornoFuncion = Mid(ParametroIni.Value, 1, 2)
		'UPGRADE_WARNING: Couldn't resolve default property of object RetornoFuncion. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		If Val(RetornoFuncion) <> -2 Then
			Contador = 1
			Do 
				'UPGRADE_WARNING: Couldn't resolve default property of object Tst. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				Tst = Mid(ParametroIni.Value, Contador, 1)
				'UPGRADE_WARNING: Couldn't resolve default property of object Tst. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				If Asc(Tst) <> 0 Then
					Contador = Contador + 1
				End If
				'UPGRADE_WARNING: Couldn't resolve default property of object Tst. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			Loop While ((Asc(Tst) <> 0) And (Contador < Len(ParametroIni.Value)))
			'UPGRADE_WARNING: Couldn't resolve default property of object RetornoFuncion. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			RetornoFuncion = Mid(ParametroIni.Value, 1, Contador)
			'UPGRADE_WARNING: Couldn't resolve default property of object RetornoFuncion. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			RetornoFuncion = Mid(RetornoFuncion, 1, Len(RetornoFuncion) - 1)
			
		End If
		'UPGRADE_WARNING: Couldn't resolve default property of object RetornoFuncion. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
		LeeParametrosIni = RetornoFuncion
	End Function
	
	
	Public Function VerificaRetornoImpresora(ByRef Label As String, ByRef Contenido As String, ByRef Retorno As Short, ByRef TituloVentana As String) As Boolean
		Dim RetornoFuncion As Object
		Dim TituloJanela As Object
		Dim ACK As Short
		Dim ST1 As Short
		Dim ST2 As Short
		Dim ST3 As Short
		
		Dim RetornaMensaje As Short
		Dim StringRetorno As String
		Dim ValorRetorno As String
		Dim RetornoStatus As Short
		Dim Mensaje As String
		
		VerificaRetornoImpresora = False
		
		If Retorno = 0 Then
			MsgBox("Error de comunicación con la impresora.", MsgBoxStyle.OKOnly + MsgBoxStyle.Critical, TituloVentana)
			Exit Function
			
		ElseIf Retorno = 1 Or Retorno = -27 Then 
			RetornoStatus = Bematech_FI_RetornoImpresora(ACK, ST1, ST2)
			ValorRetorno = Str(ACK) & "," & Str(ST1) & "," & Str(ST2)
		End If
		
		
		If Label <> "" And Retorno <> 0 Then
			RetornaMensaje = 1
		End If
		
		If ACK = 21 Then
			'UPGRADE_WARNING: Couldn't resolve default property of object TituloJanela. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			MsgBox("Status de la Impresora: 21" & vbCr & vbLf & "Comando no ejecutado", MsgBoxStyle.OKOnly + MsgBoxStyle.Information, TituloJanela)
			Exit Function
		End If
		
		If (ST1 <> 0 Or ST2 <> 0) Then
			If (ST1 >= 128) Then
				StringRetorno = "Fin de Papel" & vbCr
				ST1 = ST1 - 128
			End If
			
			If (ST1 >= 64) Then
				StringRetorno = StringRetorno & "Poco Papel" & vbCr
				ST1 = ST1 - 64
			End If
			
			If (ST1 >= 32) Then
				StringRetorno = StringRetorno & "Error en el reloj" & vbCr
				ST1 = ST1 - 32
			End If
			
			If (ST1 >= 16) Then
				StringRetorno = StringRetorno & "Impresora en error" & vbCr
				ST1 = ST1 - 16
			End If
			
			If (ST1 >= 8) Then
				StringRetorno = StringRetorno & "Primer dato del comando no fue Esc" & vbCr
				ST1 = ST1 - 8
			End If
			
			If (ST1 >= 4) Then
				StringRetorno = StringRetorno & "Comando inexistente" & vbCr
				ST1 = ST1 - 4
			End If
			
			If (ST1 >= 2) Then
				StringRetorno = StringRetorno & "Cupón fiscal abierto" & vbCr
				ST1 = ST1 - 2
			End If
			
			If (ST1 >= 1) Then
				StringRetorno = StringRetorno & "Número de parámetros inválidos en el comando" & vbCr
				ST1 = ST1 - 1
			End If
			
			If (ST2 >= 128) Then
				StringRetorno = "Tipo de Parámetro de comando inválido" & vbCr
				ST2 = ST2 - 128
			End If
			
			If (ST2 >= 64) Then
				StringRetorno = StringRetorno & "Memória fiscal llena" & vbCr
				ST2 = ST2 - 64
			End If
			
			If (ST2 >= 32) Then
				StringRetorno = StringRetorno & "Error en la CMOS" & vbCr
				ST2 = ST2 - 32
			End If
			
			If (ST2 >= 16) Then
				StringRetorno = StringRetorno & "Alicuota no programada" & vbCr
				ST2 = ST2 - 16
			End If
			
			If (ST2 >= 8) Then
				StringRetorno = StringRetorno & "Capacidad de alicuota programables llena" & vbCr
				ST2 = ST2 - 8
			End If
			
			If (ST2 >= 4) Then
				StringRetorno = StringRetorno & "Cancelamiento no permitido" & vbCr
				ST2 = ST2 - 4
			End If
			
			If (ST2 >= 2) Then
				StringRetorno = StringRetorno & "RIF del propietario no programados" & vbCr
				ST2 = ST2 - 2
			End If
			
			If (ST2 >= 1) Then
				StringRetorno = StringRetorno & "Comando no ejecutado" & vbCr
				ST2 = ST2 - 1
			End If
			
			If RetornaMensaje Then
				'UPGRADE_WARNING: Couldn't resolve default property of object RetornoFuncion. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				Mensaje = "Status de la Impresora: " & ValorRetorno & vbCr & vbLf & StringRetorno & vbCr & vbLf & Label & RetornoFuncion
			Else
				Mensaje = "Status de la Impresora: " & ValorRetorno & vbCr & vbLf & StringRetorno
			End If
			
			MsgBox(Mensaje, MsgBoxStyle.OKOnly + MsgBoxStyle.Information, TituloVentana)
			Exit Function
		End If 'fin del ST1 <> 0 y ST2 <> 0
		
		If RetornaMensaje Then
			Mensaje = Label & Contenido
		End If
		
		If Mensaje <> "" Then
			MsgBox(Mensaje, MsgBoxStyle.OKOnly + MsgBoxStyle.Information, TituloVentana)
		End If
		
		VerificaRetornoImpresora = True
		
		Exit Function
		
		If Retorno = -1 Then
			MsgBox("Error de ejecución de la función.", MsgBoxStyle.OKOnly + MsgBoxStyle.Critical, TituloVentana)
			Exit Function
			
		ElseIf Retorno = -2 Then 
			MsgBox("Parámetro inválido en la función.", MsgBoxStyle.OKOnly + MsgBoxStyle.Exclamation, TituloVentana)
			Exit Function
			
		ElseIf Retorno = -3 Then 
			MsgBox("Alicuota no programada.", MsgBoxStyle.OKOnly + MsgBoxStyle.Exclamation, TituloVentana)
			Exit Function
			
		ElseIf Retorno = -4 Then 
			MsgBox("El archivo de inicialización BemaFI32.ini no fue encontrado en el directorio default. " & vbCr & "Por favor, copie ese archivo para el directorio de sistema de Windows." & vbCr & "Si utilizas el Windows 95 o 98 es el directorio 'System' si utilizas el Windows NT,2000 o XP es el directorio 'System32'.", MsgBoxStyle.OKOnly + MsgBoxStyle.Exclamation, TituloVentana)
			Exit Function
			
		ElseIf Retorno = -5 Then 
			MsgBox("Error al abrir la puerta de comunicación.", MsgBoxStyle.OKOnly + MsgBoxStyle.Exclamation, TituloVentana)
			Exit Function
			
		ElseIf Retorno = -6 Then 
			MsgBox("Impresora colgada o cable de comunicación desconectado.", MsgBoxStyle.OKOnly + MsgBoxStyle.Exclamation, TituloVentana)
			Exit Function
			
		ElseIf Retorno = -7 Then 
			MsgBox("Banco no encontrado en el archivo BemaFI32.ini.", MsgBoxStyle.OKOnly + MsgBoxStyle.Exclamation, TituloVentana)
			Exit Function
			
		ElseIf Retorno = -8 Then 
			MsgBox("Error al crear o grabar en el archivo status.txt o retorno.txt.", MsgBoxStyle.OKOnly + MsgBoxStyle.Exclamation, TituloVentana)
			Exit Function
			
		ElseIf Retorno = -18 Then 
			MsgBox("No fue posible abrir el archivo INTPOS.001 !", MsgBoxStyle.OKOnly + MsgBoxStyle.Exclamation, TituloVentana)
			Exit Function
			
		ElseIf Retorno = -19 Then 
			MsgBox("Parámetro diferentes !", MsgBoxStyle.OKOnly + MsgBoxStyle.Exclamation, TituloVentana)
			Exit Function
			
		ElseIf Retorno = -20 Then 
			MsgBox("Transación anulada por el Operador !", MsgBoxStyle.OKOnly + MsgBoxStyle.Exclamation, TituloVentana)
			Exit Function
			
		ElseIf Retorno = -21 Then 
			MsgBox("La transación no fue aprobada !", MsgBoxStyle.OKOnly + MsgBoxStyle.Exclamation, TituloVentana)
			Exit Function
			
		ElseIf Retorno = -22 Then 
			MsgBox("No fue posible finalizar la impresión !", MsgBoxStyle.OKOnly + MsgBoxStyle.Exclamation, TituloVentana)
			Exit Function
			
		ElseIf Retorno = -23 Then 
			'UPGRADE_WARNING: Couldn't resolve default property of object TituloJanela. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
			MsgBox("No fue posible finalizar la operación !", MsgBoxStyle.OKOnly + MsgBoxStyle.Exclamation, TituloJanela)
			Exit Function
			
		ElseIf Retorno = -24 Then 
			MsgBox("Forma de pago no programada.", MsgBoxStyle.OKOnly + MsgBoxStyle.Exclamation, TituloVentana)
			Exit Function
			
		ElseIf Retorno = -25 Then 
			MsgBox("Totalizador no fiscal no programado.", MsgBoxStyle.OKOnly + MsgBoxStyle.Exclamation, TituloVentana)
			Exit Function
			
		ElseIf Retorno = -26 Then 
			MsgBox("Transación ya realizada.", MsgBoxStyle.OKOnly + MsgBoxStyle.Exclamation, TituloVentana)
			Exit Function
			
		ElseIf Retorno = -28 Then 
			MsgBox("No hay datos para serem impresos.", MsgBoxStyle.OKOnly + MsgBoxStyle.Exclamation, TituloVentana)
			Exit Function
		End If
		
		VerificaRetornoImpresora = True
	End Function
	
	Public Sub CentralizaVentana(ByRef Form As System.Windows.Forms.Form)
		Form.Top = VB6.TwipsToPixelsY((VB6.PixelsToTwipsY(System.Windows.Forms.Screen.PrimaryScreen.Bounds.Height) - VB6.PixelsToTwipsY(Form.Height)) / 2)
		Form.Left = VB6.TwipsToPixelsX((VB6.PixelsToTwipsX(System.Windows.Forms.Screen.PrimaryScreen.Bounds.Width) - VB6.PixelsToTwipsX(Form.Width)) / 2)
	End Sub
	
	Public Function AnalisaFlagsFiscales(ByRef FlagFiscal As Short) As String
		Dim StringRetorno As String
		
		If (FlagFiscal >= 128) Then
			StringRetorno = "Memoria fiscal llena" & vbCr
			FlagFiscal = FlagFiscal - 128
		End If
		
		If (FlagFiscal >= 32) Then
			StringRetorno = StringRetorno & "Permite el cancelamiento del cupón" & vbCr
			FlagFiscal = FlagFiscal - 32
		End If
		
		If (FlagFiscal >= 8) Then
			StringRetorno = StringRetorno & "Ya hubo reducción 'Z' en el dia" & vbCr
			FlagFiscal = FlagFiscal - 8
		End If
		
		If (FlagFiscal >= 4) Then
			StringRetorno = StringRetorno & "Horario de verano seleccionado" & vbCr
			FlagFiscal = FlagFiscal - 4
		End If
		
		If (FlagFiscal >= 2) Then
			StringRetorno = StringRetorno & "Cierre de formas de pago iniciado" & vbCr
			FlagFiscal = FlagFiscal - 2
		End If
		
		If (FlagFiscal >= 1) Then
			StringRetorno = StringRetorno & "Cupón fiscal abierto" & vbCr
			FlagFiscal = FlagFiscal - 1
		End If
		
		AnalisaFlagsFiscales = StringRetorno
		
	End Function
	
	
	Public Function AnalisaStatusCheque(ByRef StatusCheque As Short) As String
		Dim StringRetorno As String
		
		If (StatusCheque = 1) Then
			StringRetorno = "Impresora ok." & vbCr
			
		ElseIf (StatusCheque = 2) Then 
			StringRetorno = "Cheque en impresión." & vbCr
			
		ElseIf (StatusCheque = 3) Then 
			StringRetorno = "Cheque posicionado." & vbCr
			
		ElseIf (StatusCheque = 4) Then 
			StringRetorno = "Aguardando el posicionamento del cheque." & vbCr
			
		End If
		
		AnalisaStatusCheque = StringRetorno
		
	End Function
	
	Public Sub DestacaTexto(ByRef Objeto As System.Windows.Forms.TextBox)
		Objeto.SelectionStart = 0
		Objeto.SelectionLength = Len(Objeto.Text)
	End Sub
	
	Public Sub ExibeArquivoRetorno()
		'UPGRADE_WARNING: Dir has a new behavior. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="9B7D5ADD-D8FE-4819-A36C-6DEDAF088CC7"'
		If Dir(ArqRetorno) <> "" Then
			Shell("notepad.exe" & " " & ArqRetorno, AppWinStyle.NormalFocus)
		End If
	End Sub
End Module