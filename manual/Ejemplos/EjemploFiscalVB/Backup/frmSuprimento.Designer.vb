<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmSuprimento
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
	Public WithEvents txtValor As System.Windows.Forms.TextBox
	Public WithEvents txtFormaPago As System.Windows.Forms.TextBox
	Public WithEvents Label1 As System.Windows.Forms.Label
	Public WithEvents Label2 As System.Windows.Forms.Label
	Public WithEvents Frame1 As System.Windows.Forms.GroupBox
	Public WithEvents cmdOK As System.Windows.Forms.Button
	Public WithEvents cmdCancelar As System.Windows.Forms.Button
	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
		Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(frmSuprimento))
		Me.components = New System.ComponentModel.Container()
		Me.ToolTip1 = New System.Windows.Forms.ToolTip(components)
		Me.Frame1 = New System.Windows.Forms.GroupBox
		Me.txtValor = New System.Windows.Forms.TextBox
		Me.txtFormaPago = New System.Windows.Forms.TextBox
		Me.Label1 = New System.Windows.Forms.Label
		Me.Label2 = New System.Windows.Forms.Label
		Me.cmdOK = New System.Windows.Forms.Button
		Me.cmdCancelar = New System.Windows.Forms.Button
		Me.Frame1.SuspendLayout()
		Me.SuspendLayout()
		Me.ToolTip1.Active = True
		Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
		Me.Text = "Suprimento"
		Me.ClientSize = New System.Drawing.Size(371, 123)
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
		Me.Name = "frmSuprimento"
		Me.Frame1.Size = New System.Drawing.Size(265, 109)
		Me.Frame1.Location = New System.Drawing.Point(0, 0)
		Me.Frame1.TabIndex = 2
		Me.Frame1.BackColor = System.Drawing.SystemColors.Control
		Me.Frame1.Enabled = True
		Me.Frame1.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Frame1.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Frame1.Visible = True
		Me.Frame1.Padding = New System.Windows.Forms.Padding(0)
		Me.Frame1.Name = "Frame1"
		Me.txtValor.AutoSize = False
		Me.txtValor.Size = New System.Drawing.Size(97, 19)
		Me.txtValor.Location = New System.Drawing.Point(120, 32)
		Me.txtValor.TabIndex = 4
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
		Me.txtFormaPago.AutoSize = False
		Me.txtFormaPago.Size = New System.Drawing.Size(137, 19)
		Me.txtFormaPago.Location = New System.Drawing.Point(120, 64)
		Me.txtFormaPago.TabIndex = 3
		Me.txtFormaPago.AcceptsReturn = True
		Me.txtFormaPago.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
		Me.txtFormaPago.BackColor = System.Drawing.SystemColors.Window
		Me.txtFormaPago.CausesValidation = True
		Me.txtFormaPago.Enabled = True
		Me.txtFormaPago.ForeColor = System.Drawing.SystemColors.WindowText
		Me.txtFormaPago.HideSelection = True
		Me.txtFormaPago.ReadOnly = False
		Me.txtFormaPago.Maxlength = 0
		Me.txtFormaPago.Cursor = System.Windows.Forms.Cursors.IBeam
		Me.txtFormaPago.MultiLine = False
		Me.txtFormaPago.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.txtFormaPago.ScrollBars = System.Windows.Forms.ScrollBars.None
		Me.txtFormaPago.TabStop = True
		Me.txtFormaPago.Visible = True
		Me.txtFormaPago.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
		Me.txtFormaPago.Name = "txtFormaPago"
		Me.Label1.Text = "Valor:"
		Me.Label1.Size = New System.Drawing.Size(27, 13)
		Me.Label1.Location = New System.Drawing.Point(8, 32)
		Me.Label1.TabIndex = 6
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
		Me.Label2.Text = "Forma de Pago:"
		Me.Label2.Size = New System.Drawing.Size(75, 13)
		Me.Label2.Location = New System.Drawing.Point(8, 64)
		Me.Label2.TabIndex = 5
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
		Me.cmdOK.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.cmdOK.Text = "&OK"
		Me.AcceptButton = Me.cmdOK
		Me.cmdOK.Size = New System.Drawing.Size(81, 25)
		Me.cmdOK.Location = New System.Drawing.Point(280, 8)
		Me.cmdOK.TabIndex = 1
		Me.cmdOK.BackColor = System.Drawing.SystemColors.Control
		Me.cmdOK.CausesValidation = True
		Me.cmdOK.Enabled = True
		Me.cmdOK.ForeColor = System.Drawing.SystemColors.ControlText
		Me.cmdOK.Cursor = System.Windows.Forms.Cursors.Default
		Me.cmdOK.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.cmdOK.TabStop = True
		Me.cmdOK.Name = "cmdOK"
		Me.cmdCancelar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.CancelButton = Me.cmdCancelar
		Me.cmdCancelar.Text = "&Cerrar"
		Me.cmdCancelar.Size = New System.Drawing.Size(81, 25)
		Me.cmdCancelar.Location = New System.Drawing.Point(280, 40)
		Me.cmdCancelar.TabIndex = 0
		Me.cmdCancelar.BackColor = System.Drawing.SystemColors.Control
		Me.cmdCancelar.CausesValidation = True
		Me.cmdCancelar.Enabled = True
		Me.cmdCancelar.ForeColor = System.Drawing.SystemColors.ControlText
		Me.cmdCancelar.Cursor = System.Windows.Forms.Cursors.Default
		Me.cmdCancelar.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.cmdCancelar.TabStop = True
		Me.cmdCancelar.Name = "cmdCancelar"
		Me.Controls.Add(Frame1)
		Me.Controls.Add(cmdOK)
		Me.Controls.Add(cmdCancelar)
		Me.Frame1.Controls.Add(txtValor)
		Me.Frame1.Controls.Add(txtFormaPago)
		Me.Frame1.Controls.Add(Label1)
		Me.Frame1.Controls.Add(Label2)
		Me.Frame1.ResumeLayout(False)
		Me.ResumeLayout(False)
		Me.PerformLayout()
	End Sub
#End Region 
End Class