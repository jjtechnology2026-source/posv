<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmEmpiezaCierreCupon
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
	Public WithEvents optPorValor As System.Windows.Forms.RadioButton
	Public WithEvents optPorcentual As System.Windows.Forms.RadioButton
	Public WithEvents txtValor As System.Windows.Forms.TextBox
	Public WithEvents Label1 As System.Windows.Forms.Label
	Public WithEvents Frame2 As System.Windows.Forms.GroupBox
	Public WithEvents optIncremento As System.Windows.Forms.RadioButton
	Public WithEvents optDescuento As System.Windows.Forms.RadioButton
	Public WithEvents Frame1 As System.Windows.Forms.GroupBox
	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
		Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(frmEmpiezaCierreCupon))
		Me.components = New System.ComponentModel.Container()
		Me.ToolTip1 = New System.Windows.Forms.ToolTip(components)
		Me.cmdCancelar = New System.Windows.Forms.Button
		Me.cmdOK = New System.Windows.Forms.Button
		Me.Frame2 = New System.Windows.Forms.GroupBox
		Me.optPorValor = New System.Windows.Forms.RadioButton
		Me.optPorcentual = New System.Windows.Forms.RadioButton
		Me.txtValor = New System.Windows.Forms.TextBox
		Me.Label1 = New System.Windows.Forms.Label
		Me.Frame1 = New System.Windows.Forms.GroupBox
		Me.optIncremento = New System.Windows.Forms.RadioButton
		Me.optDescuento = New System.Windows.Forms.RadioButton
		Me.Frame2.SuspendLayout()
		Me.Frame1.SuspendLayout()
		Me.SuspendLayout()
		Me.ToolTip1.Active = True
		Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
		Me.Text = "Empieza Cierre del Cupón"
		Me.ClientSize = New System.Drawing.Size(404, 151)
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
		Me.Name = "frmEmpiezaCierreCupon"
		Me.cmdCancelar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.CancelButton = Me.cmdCancelar
		Me.cmdCancelar.Text = "Cerrar"
		Me.cmdCancelar.Size = New System.Drawing.Size(81, 25)
		Me.cmdCancelar.Location = New System.Drawing.Point(312, 112)
		Me.cmdCancelar.TabIndex = 9
		Me.cmdCancelar.BackColor = System.Drawing.SystemColors.Control
		Me.cmdCancelar.CausesValidation = True
		Me.cmdCancelar.Enabled = True
		Me.cmdCancelar.ForeColor = System.Drawing.SystemColors.ControlText
		Me.cmdCancelar.Cursor = System.Windows.Forms.Cursors.Default
		Me.cmdCancelar.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.cmdCancelar.TabStop = True
		Me.cmdCancelar.Name = "cmdCancelar"
		Me.cmdOK.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.cmdOK.Text = "OK"
		Me.AcceptButton = Me.cmdOK
		Me.cmdOK.Size = New System.Drawing.Size(81, 25)
		Me.cmdOK.Location = New System.Drawing.Point(216, 112)
		Me.cmdOK.TabIndex = 8
		Me.cmdOK.BackColor = System.Drawing.SystemColors.Control
		Me.cmdOK.CausesValidation = True
		Me.cmdOK.Enabled = True
		Me.cmdOK.ForeColor = System.Drawing.SystemColors.ControlText
		Me.cmdOK.Cursor = System.Windows.Forms.Cursors.Default
		Me.cmdOK.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.cmdOK.TabStop = True
		Me.cmdOK.Name = "cmdOK"
		Me.Frame2.Text = "Tipo del Incremento/Descuento"
		Me.Frame2.Size = New System.Drawing.Size(201, 105)
		Me.Frame2.Location = New System.Drawing.Point(192, 0)
		Me.Frame2.TabIndex = 3
		Me.Frame2.BackColor = System.Drawing.SystemColors.Control
		Me.Frame2.Enabled = True
		Me.Frame2.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Frame2.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Frame2.Visible = True
		Me.Frame2.Padding = New System.Windows.Forms.Padding(0)
		Me.Frame2.Name = "Frame2"
		Me.optPorValor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
		Me.optPorValor.Text = "Por valor"
		Me.optPorValor.Size = New System.Drawing.Size(74, 17)
		Me.optPorValor.Location = New System.Drawing.Point(8, 24)
		Me.optPorValor.TabIndex = 6
		Me.optPorValor.Checked = True
		Me.optPorValor.CheckAlign = System.Drawing.ContentAlignment.MiddleLeft
		Me.optPorValor.BackColor = System.Drawing.SystemColors.Control
		Me.optPorValor.CausesValidation = True
		Me.optPorValor.Enabled = True
		Me.optPorValor.ForeColor = System.Drawing.SystemColors.ControlText
		Me.optPorValor.Cursor = System.Windows.Forms.Cursors.Default
		Me.optPorValor.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.optPorValor.Appearance = System.Windows.Forms.Appearance.Normal
		Me.optPorValor.TabStop = True
		Me.optPorValor.Visible = True
		Me.optPorValor.Name = "optPorValor"
		Me.optPorcentual.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
		Me.optPorcentual.Text = "Porcentual"
		Me.optPorcentual.Size = New System.Drawing.Size(74, 17)
		Me.optPorcentual.Location = New System.Drawing.Point(8, 48)
		Me.optPorcentual.TabIndex = 5
		Me.optPorcentual.CheckAlign = System.Drawing.ContentAlignment.MiddleLeft
		Me.optPorcentual.BackColor = System.Drawing.SystemColors.Control
		Me.optPorcentual.CausesValidation = True
		Me.optPorcentual.Enabled = True
		Me.optPorcentual.ForeColor = System.Drawing.SystemColors.ControlText
		Me.optPorcentual.Cursor = System.Windows.Forms.Cursors.Default
		Me.optPorcentual.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.optPorcentual.Appearance = System.Windows.Forms.Appearance.Normal
		Me.optPorcentual.TabStop = True
		Me.optPorcentual.Checked = False
		Me.optPorcentual.Visible = True
		Me.optPorcentual.Name = "optPorcentual"
		Me.txtValor.AutoSize = False
		Me.txtValor.Size = New System.Drawing.Size(89, 21)
		Me.txtValor.Location = New System.Drawing.Point(40, 72)
		Me.txtValor.TabIndex = 4
		Me.txtValor.Text = "00,00"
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
		Me.Label1.Text = "Valor:"
		Me.Label1.Size = New System.Drawing.Size(27, 13)
		Me.Label1.Location = New System.Drawing.Point(8, 72)
		Me.Label1.TabIndex = 7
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
		Me.Frame1.Text = "Incremento/Descuento"
		Me.Frame1.Size = New System.Drawing.Size(185, 105)
		Me.Frame1.Location = New System.Drawing.Point(0, 0)
		Me.Frame1.TabIndex = 0
		Me.Frame1.BackColor = System.Drawing.SystemColors.Control
		Me.Frame1.Enabled = True
		Me.Frame1.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Frame1.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Frame1.Visible = True
		Me.Frame1.Padding = New System.Windows.Forms.Padding(0)
		Me.Frame1.Name = "Frame1"
		Me.optIncremento.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
		Me.optIncremento.Text = "Incremento"
		Me.optIncremento.Size = New System.Drawing.Size(74, 17)
		Me.optIncremento.Location = New System.Drawing.Point(8, 24)
		Me.optIncremento.TabIndex = 2
		Me.optIncremento.Checked = True
		Me.optIncremento.CheckAlign = System.Drawing.ContentAlignment.MiddleLeft
		Me.optIncremento.BackColor = System.Drawing.SystemColors.Control
		Me.optIncremento.CausesValidation = True
		Me.optIncremento.Enabled = True
		Me.optIncremento.ForeColor = System.Drawing.SystemColors.ControlText
		Me.optIncremento.Cursor = System.Windows.Forms.Cursors.Default
		Me.optIncremento.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.optIncremento.Appearance = System.Windows.Forms.Appearance.Normal
		Me.optIncremento.TabStop = True
		Me.optIncremento.Visible = True
		Me.optIncremento.Name = "optIncremento"
		Me.optDescuento.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
		Me.optDescuento.Text = "Descuento"
		Me.optDescuento.Size = New System.Drawing.Size(85, 17)
		Me.optDescuento.Location = New System.Drawing.Point(8, 56)
		Me.optDescuento.TabIndex = 1
		Me.optDescuento.CheckAlign = System.Drawing.ContentAlignment.MiddleLeft
		Me.optDescuento.BackColor = System.Drawing.SystemColors.Control
		Me.optDescuento.CausesValidation = True
		Me.optDescuento.Enabled = True
		Me.optDescuento.ForeColor = System.Drawing.SystemColors.ControlText
		Me.optDescuento.Cursor = System.Windows.Forms.Cursors.Default
		Me.optDescuento.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.optDescuento.Appearance = System.Windows.Forms.Appearance.Normal
		Me.optDescuento.TabStop = True
		Me.optDescuento.Checked = False
		Me.optDescuento.Visible = True
		Me.optDescuento.Name = "optDescuento"
		Me.Controls.Add(cmdCancelar)
		Me.Controls.Add(cmdOK)
		Me.Controls.Add(Frame2)
		Me.Controls.Add(Frame1)
		Me.Frame2.Controls.Add(optPorValor)
		Me.Frame2.Controls.Add(optPorcentual)
		Me.Frame2.Controls.Add(txtValor)
		Me.Frame2.Controls.Add(Label1)
		Me.Frame1.Controls.Add(optIncremento)
		Me.Frame1.Controls.Add(optDescuento)
		Me.Frame2.ResumeLayout(False)
		Me.Frame1.ResumeLayout(False)
		Me.ResumeLayout(False)
		Me.PerformLayout()
	End Sub
#End Region 
End Class