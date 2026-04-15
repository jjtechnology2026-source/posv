<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmProgramaAlicuota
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
	Public WithEvents txtAlicuota As System.Windows.Forms.TextBox
	Public WithEvents Option1 As System.Windows.Forms.RadioButton
	Public WithEvents Label1 As System.Windows.Forms.Label
	Public WithEvents Frame1 As System.Windows.Forms.GroupBox
	Public WithEvents cmdOK As System.Windows.Forms.Button
	Public WithEvents cmdCerrar As System.Windows.Forms.Button
	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
		Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(frmProgramaAlicuota))
		Me.components = New System.ComponentModel.Container()
		Me.ToolTip1 = New System.Windows.Forms.ToolTip(components)
		Me.Frame1 = New System.Windows.Forms.GroupBox
		Me.txtAlicuota = New System.Windows.Forms.TextBox
		Me.Option1 = New System.Windows.Forms.RadioButton
		Me.Label1 = New System.Windows.Forms.Label
		Me.cmdOK = New System.Windows.Forms.Button
		Me.cmdCerrar = New System.Windows.Forms.Button
		Me.Frame1.SuspendLayout()
		Me.SuspendLayout()
		Me.ToolTip1.Active = True
		Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
		Me.Text = "Programa Alicuota"
		Me.ClientSize = New System.Drawing.Size(238, 84)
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
		Me.Name = "frmProgramaAlicuota"
		Me.Frame1.Size = New System.Drawing.Size(137, 73)
		Me.Frame1.Location = New System.Drawing.Point(0, 0)
		Me.Frame1.TabIndex = 2
		Me.Frame1.BackColor = System.Drawing.SystemColors.Control
		Me.Frame1.Enabled = True
		Me.Frame1.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Frame1.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Frame1.Visible = True
		Me.Frame1.Padding = New System.Windows.Forms.Padding(0)
		Me.Frame1.Name = "Frame1"
		Me.txtAlicuota.AutoSize = False
		Me.txtAlicuota.Size = New System.Drawing.Size(41, 19)
		Me.txtAlicuota.Location = New System.Drawing.Point(67, 16)
		Me.txtAlicuota.Maxlength = 4
		Me.txtAlicuota.TabIndex = 4
		Me.txtAlicuota.AcceptsReturn = True
		Me.txtAlicuota.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
		Me.txtAlicuota.BackColor = System.Drawing.SystemColors.Window
		Me.txtAlicuota.CausesValidation = True
		Me.txtAlicuota.Enabled = True
		Me.txtAlicuota.ForeColor = System.Drawing.SystemColors.WindowText
		Me.txtAlicuota.HideSelection = True
		Me.txtAlicuota.ReadOnly = False
		Me.txtAlicuota.Cursor = System.Windows.Forms.Cursors.IBeam
		Me.txtAlicuota.MultiLine = False
		Me.txtAlicuota.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.txtAlicuota.ScrollBars = System.Windows.Forms.ScrollBars.None
		Me.txtAlicuota.TabStop = True
		Me.txtAlicuota.Visible = True
		Me.txtAlicuota.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
		Me.txtAlicuota.Name = "txtAlicuota"
		Me.Option1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
		Me.Option1.Text = "IVA"
		Me.Option1.Size = New System.Drawing.Size(49, 17)
		Me.Option1.Location = New System.Drawing.Point(16, 48)
		Me.Option1.TabIndex = 3
		Me.Option1.Checked = True
		Me.Option1.CheckAlign = System.Drawing.ContentAlignment.MiddleLeft
		Me.Option1.BackColor = System.Drawing.SystemColors.Control
		Me.Option1.CausesValidation = True
		Me.Option1.Enabled = True
		Me.Option1.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Option1.Cursor = System.Windows.Forms.Cursors.Default
		Me.Option1.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Option1.Appearance = System.Windows.Forms.Appearance.Normal
		Me.Option1.TabStop = True
		Me.Option1.Visible = True
		Me.Option1.Name = "Option1"
		Me.Label1.Text = "Alicuota:"
		Me.Label1.Size = New System.Drawing.Size(41, 13)
		Me.Label1.Location = New System.Drawing.Point(19, 21)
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
		Me.cmdOK.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.cmdOK.Text = "&OK"
		Me.AcceptButton = Me.cmdOK
		Me.cmdOK.Size = New System.Drawing.Size(81, 25)
		Me.cmdOK.Location = New System.Drawing.Point(144, 8)
		Me.cmdOK.TabIndex = 1
		Me.cmdOK.BackColor = System.Drawing.SystemColors.Control
		Me.cmdOK.CausesValidation = True
		Me.cmdOK.Enabled = True
		Me.cmdOK.ForeColor = System.Drawing.SystemColors.ControlText
		Me.cmdOK.Cursor = System.Windows.Forms.Cursors.Default
		Me.cmdOK.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.cmdOK.TabStop = True
		Me.cmdOK.Name = "cmdOK"
		Me.cmdCerrar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.CancelButton = Me.cmdCerrar
		Me.cmdCerrar.Text = "&Cerrar"
		Me.cmdCerrar.Size = New System.Drawing.Size(81, 25)
		Me.cmdCerrar.Location = New System.Drawing.Point(144, 40)
		Me.cmdCerrar.TabIndex = 0
		Me.cmdCerrar.BackColor = System.Drawing.SystemColors.Control
		Me.cmdCerrar.CausesValidation = True
		Me.cmdCerrar.Enabled = True
		Me.cmdCerrar.ForeColor = System.Drawing.SystemColors.ControlText
		Me.cmdCerrar.Cursor = System.Windows.Forms.Cursors.Default
		Me.cmdCerrar.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.cmdCerrar.TabStop = True
		Me.cmdCerrar.Name = "cmdCerrar"
		Me.Controls.Add(Frame1)
		Me.Controls.Add(cmdOK)
		Me.Controls.Add(cmdCerrar)
		Me.Frame1.Controls.Add(txtAlicuota)
		Me.Frame1.Controls.Add(Option1)
		Me.Frame1.Controls.Add(Label1)
		Me.Frame1.ResumeLayout(False)
		Me.ResumeLayout(False)
		Me.PerformLayout()
	End Sub
#End Region 
End Class