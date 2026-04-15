<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmAbreComprobanteNoFiscalVinculado
#Region "Windows Form Designer generated code "
	<System.Diagnostics.DebuggerNonUserCode()> Public Sub New()
		MyBase.New()
		'This call is required by the Windows Form Designer.
		InitializeComponent()
	End Sub
	'Form overrides dispose to clean up the component list.
	<System.Diagnostics.DebuggerNonUserCode()> Protected Overloads Overrides Sub Dispose(ByVal Disposing As Boolean)
		If Disposing Then
			If Not components Is Nothing Then
				components.Dispose()
			End If
		End If
		MyBase.Dispose(Disposing)
	End Sub
	'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer
	Public ToolTip1 As System.Windows.Forms.ToolTip
	Public WithEvents cmdCancelar As System.Windows.Forms.Button
	Public WithEvents cmdOK As System.Windows.Forms.Button
	Public WithEvents ComboFormaPago As System.Windows.Forms.ComboBox
	Public WithEvents txtValor As System.Windows.Forms.TextBox
	Public WithEvents txtCupon As System.Windows.Forms.TextBox
	Public WithEvents Label3 As System.Windows.Forms.Label
	Public WithEvents Label2 As System.Windows.Forms.Label
	Public WithEvents Label1 As System.Windows.Forms.Label
	Public WithEvents Frame2 As System.Windows.Forms.GroupBox
	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
		Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(frmAbreComprobanteNoFiscalVinculado))
		Me.components = New System.ComponentModel.Container()
		Me.ToolTip1 = New System.Windows.Forms.ToolTip(components)
		Me.cmdCancelar = New System.Windows.Forms.Button
		Me.cmdOK = New System.Windows.Forms.Button
		Me.Frame2 = New System.Windows.Forms.GroupBox
		Me.ComboFormaPago = New System.Windows.Forms.ComboBox
		Me.txtValor = New System.Windows.Forms.TextBox
		Me.txtCupon = New System.Windows.Forms.TextBox
		Me.Label3 = New System.Windows.Forms.Label
		Me.Label2 = New System.Windows.Forms.Label
		Me.Label1 = New System.Windows.Forms.Label
		Me.Frame2.SuspendLayout()
		Me.SuspendLayout()
		Me.ToolTip1.Active = True
		Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
		Me.Text = "Comprobante No Fiscal Vinculado"
		Me.ClientSize = New System.Drawing.Size(417, 136)
		Me.Location = New System.Drawing.Point(3, 22)
		Me.MaximizeBox = False
		Me.MinimizeBox = False
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.BackColor = System.Drawing.SystemColors.Control
		Me.ControlBox = True
		Me.Enabled = True
		Me.KeyPreview = False
		Me.Cursor = System.Windows.Forms.Cursors.Default
		Me.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.ShowInTaskbar = True
		Me.HelpButton = False
		Me.WindowState = System.Windows.Forms.FormWindowState.Normal
		Me.Name = "frmAbreComprobanteNoFiscalVinculado"
		Me.cmdCancelar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.CancelButton = Me.cmdCancelar
		Me.cmdCancelar.Text = "&Cerrar"
		Me.cmdCancelar.Size = New System.Drawing.Size(81, 25)
		Me.cmdCancelar.Location = New System.Drawing.Point(320, 40)
		Me.cmdCancelar.TabIndex = 4
		Me.cmdCancelar.BackColor = System.Drawing.SystemColors.Control
		Me.cmdCancelar.CausesValidation = True
		Me.cmdCancelar.Enabled = True
		Me.cmdCancelar.ForeColor = System.Drawing.SystemColors.ControlText
		Me.cmdCancelar.Cursor = System.Windows.Forms.Cursors.Default
		Me.cmdCancelar.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.cmdCancelar.TabStop = True
		Me.cmdCancelar.Name = "cmdCancelar"
		Me.cmdOK.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.cmdOK.Text = "&OK"
		Me.AcceptButton = Me.cmdOK
		Me.cmdOK.Size = New System.Drawing.Size(81, 25)
		Me.cmdOK.Location = New System.Drawing.Point(320, 8)
		Me.cmdOK.TabIndex = 3
		Me.cmdOK.BackColor = System.Drawing.SystemColors.Control
		Me.cmdOK.CausesValidation = True
		Me.cmdOK.Enabled = True
		Me.cmdOK.ForeColor = System.Drawing.SystemColors.ControlText
		Me.cmdOK.Cursor = System.Windows.Forms.Cursors.Default
		Me.cmdOK.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.cmdOK.TabStop = True
		Me.cmdOK.Name = "cmdOK"
		Me.Frame2.Size = New System.Drawing.Size(305, 125)
		Me.Frame2.Location = New System.Drawing.Point(0, 0)
		Me.Frame2.TabIndex = 0
		Me.Frame2.BackColor = System.Drawing.SystemColors.Control
		Me.Frame2.Enabled = True
		Me.Frame2.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Frame2.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Frame2.Visible = True
		Me.Frame2.Padding = New System.Windows.Forms.Padding(0)
		Me.Frame2.Name = "Frame2"
		Me.ComboFormaPago.Size = New System.Drawing.Size(161, 21)
		Me.ComboFormaPago.Location = New System.Drawing.Point(128, 24)
		Me.ComboFormaPago.Items.AddRange(New Object(){"Dinero", "Tarjeta", "Cheque"})
		Me.ComboFormaPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
		Me.ComboFormaPago.TabIndex = 8
		Me.ComboFormaPago.BackColor = System.Drawing.SystemColors.Window
		Me.ComboFormaPago.CausesValidation = True
		Me.ComboFormaPago.Enabled = True
		Me.ComboFormaPago.ForeColor = System.Drawing.SystemColors.WindowText
		Me.ComboFormaPago.IntegralHeight = True
		Me.ComboFormaPago.Cursor = System.Windows.Forms.Cursors.Default
		Me.ComboFormaPago.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.ComboFormaPago.Sorted = False
		Me.ComboFormaPago.TabStop = True
		Me.ComboFormaPago.Visible = True
		Me.ComboFormaPago.Name = "ComboFormaPago"
		Me.txtValor.AutoSize = False
		Me.txtValor.Size = New System.Drawing.Size(73, 19)
		Me.txtValor.Location = New System.Drawing.Point(128, 88)
		Me.txtValor.TabIndex = 2
		Me.txtValor.AcceptsReturn = True
		Me.txtValor.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
		Me.txtValor.BackColor = System.Drawing.SystemColors.Window
		Me.txtValor.CausesValidation = True
		Me.txtValor.Enabled = True
		Me.txtValor.ForeColor = System.Drawing.SystemColors.WindowText
		Me.txtValor.HideSelection = True
		Me.txtValor.ReadOnly = False
		Me.txtValor.Maxlength = 0
		Me.txtValor.Cursor = System.Windows.Forms.Cursors.IBeam
		Me.txtValor.MultiLine = False
		Me.txtValor.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.txtValor.ScrollBars = System.Windows.Forms.ScrollBars.None
		Me.txtValor.TabStop = True
		Me.txtValor.Visible = True
		Me.txtValor.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
		Me.txtValor.Name = "txtValor"
		Me.txtCupon.AutoSize = False
		Me.txtCupon.Size = New System.Drawing.Size(73, 19)
		Me.txtCupon.Location = New System.Drawing.Point(128, 56)
		Me.txtCupon.Maxlength = 6
		Me.txtCupon.TabIndex = 1
		Me.txtCupon.AcceptsReturn = True
		Me.txtCupon.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
		Me.txtCupon.BackColor = System.Drawing.SystemColors.Window
		Me.txtCupon.CausesValidation = True
		Me.txtCupon.Enabled = True
		Me.txtCupon.ForeColor = System.Drawing.SystemColors.WindowText
		Me.txtCupon.HideSelection = True
		Me.txtCupon.ReadOnly = False
		Me.txtCupon.Cursor = System.Windows.Forms.Cursors.IBeam
		Me.txtCupon.MultiLine = False
		Me.txtCupon.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.txtCupon.ScrollBars = System.Windows.Forms.ScrollBars.None
		Me.txtCupon.TabStop = True
		Me.txtCupon.Visible = True
		Me.txtCupon.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
		Me.txtCupon.Name = "txtCupon"
		Me.Label3.Text = "Valor:"
		Me.Label3.Size = New System.Drawing.Size(27, 13)
		Me.Label3.Location = New System.Drawing.Point(16, 88)
		Me.Label3.TabIndex = 7
		Me.Label3.TextAlign = System.Drawing.ContentAlignment.TopLeft
		Me.Label3.BackColor = System.Drawing.SystemColors.Control
		Me.Label3.Enabled = True
		Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label3.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label3.UseMnemonic = True
		Me.Label3.Visible = True
		Me.Label3.AutoSize = True
		Me.Label3.BorderStyle = System.Windows.Forms.BorderStyle.None
		Me.Label3.Name = "Label3"
		Me.Label2.Text = "Forma de Pago:"
		Me.Label2.Size = New System.Drawing.Size(75, 13)
		Me.Label2.Location = New System.Drawing.Point(16, 24)
		Me.Label2.TabIndex = 6
		Me.Label2.TextAlign = System.Drawing.ContentAlignment.TopLeft
		Me.Label2.BackColor = System.Drawing.SystemColors.Control
		Me.Label2.Enabled = True
		Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label2.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label2.UseMnemonic = True
		Me.Label2.Visible = True
		Me.Label2.AutoSize = True
		Me.Label2.BorderStyle = System.Windows.Forms.BorderStyle.None
		Me.Label2.Name = "Label2"
		Me.Label1.Text = "Número del Cupón:"
		Me.Label1.Size = New System.Drawing.Size(91, 13)
		Me.Label1.Location = New System.Drawing.Point(16, 56)
		Me.Label1.TabIndex = 5
		Me.Label1.TextAlign = System.Drawing.ContentAlignment.TopLeft
		Me.Label1.BackColor = System.Drawing.SystemColors.Control
		Me.Label1.Enabled = True
		Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label1.UseMnemonic = True
		Me.Label1.Visible = True
		Me.Label1.AutoSize = True
		Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.None
		Me.Label1.Name = "Label1"
		Me.Controls.Add(cmdCancelar)
		Me.Controls.Add(cmdOK)
		Me.Controls.Add(Frame2)
		Me.Frame2.Controls.Add(ComboFormaPago)
		Me.Frame2.Controls.Add(txtValor)
		Me.Frame2.Controls.Add(txtCupon)
		Me.Frame2.Controls.Add(Label3)
		Me.Frame2.Controls.Add(Label2)
		Me.Frame2.Controls.Add(Label1)
		Me.Frame2.ResumeLayout(False)
		Me.ResumeLayout(False)
		Me.PerformLayout()
	End Sub
#End Region 
End Class