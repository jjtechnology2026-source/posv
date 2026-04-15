<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmEfectuaFormaPago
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
	Public WithEvents ComboFormaPago As System.Windows.Forms.ComboBox
	Public WithEvents txtValorPago As System.Windows.Forms.TextBox
	Public WithEvents Label1 As System.Windows.Forms.Label
	Public WithEvents Label2 As System.Windows.Forms.Label
	Public WithEvents Frame1 As System.Windows.Forms.GroupBox
	Public WithEvents cmdOK As System.Windows.Forms.Button
	Public WithEvents cmdFechar As System.Windows.Forms.Button
	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
		Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(frmEfectuaFormaPago))
		Me.components = New System.ComponentModel.Container()
		Me.ToolTip1 = New System.Windows.Forms.ToolTip(components)
		Me.Frame1 = New System.Windows.Forms.GroupBox
		Me.ComboFormaPago = New System.Windows.Forms.ComboBox
		Me.txtValorPago = New System.Windows.Forms.TextBox
		Me.Label1 = New System.Windows.Forms.Label
		Me.Label2 = New System.Windows.Forms.Label
		Me.cmdOK = New System.Windows.Forms.Button
		Me.cmdFechar = New System.Windows.Forms.Button
		Me.Frame1.SuspendLayout()
		Me.SuspendLayout()
		Me.ToolTip1.Active = True
		Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
		Me.Text = "Efectua Forma de Pago"
		Me.ClientSize = New System.Drawing.Size(311, 137)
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
		Me.Name = "frmEfectuaFormaPago"
		Me.Frame1.Size = New System.Drawing.Size(209, 121)
		Me.Frame1.Location = New System.Drawing.Point(0, 0)
		Me.Frame1.TabIndex = 2
		Me.Frame1.BackColor = System.Drawing.SystemColors.Control
		Me.Frame1.Enabled = True
		Me.Frame1.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Frame1.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Frame1.Visible = True
		Me.Frame1.Padding = New System.Windows.Forms.Padding(0)
		Me.Frame1.Name = "Frame1"
		Me.ComboFormaPago.Size = New System.Drawing.Size(177, 21)
		Me.ComboFormaPago.Location = New System.Drawing.Point(16, 32)
		Me.ComboFormaPago.Items.AddRange(New Object(){"Efectivo", "Tarjeta", "Cheque"})
		Me.ComboFormaPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
		Me.ComboFormaPago.TabIndex = 6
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
		Me.txtValorPago.AutoSize = False
		Me.txtValorPago.Size = New System.Drawing.Size(129, 19)
		Me.txtValorPago.Location = New System.Drawing.Point(16, 80)
		Me.txtValorPago.TabIndex = 0
		Me.txtValorPago.AcceptsReturn = True
		Me.txtValorPago.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
		Me.txtValorPago.BackColor = System.Drawing.SystemColors.Window
		Me.txtValorPago.CausesValidation = True
		Me.txtValorPago.Enabled = True
		Me.txtValorPago.ForeColor = System.Drawing.SystemColors.WindowText
		Me.txtValorPago.HideSelection = True
		Me.txtValorPago.ReadOnly = False
		Me.txtValorPago.Maxlength = 0
		Me.txtValorPago.Cursor = System.Windows.Forms.Cursors.IBeam
		Me.txtValorPago.MultiLine = False
		Me.txtValorPago.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.txtValorPago.ScrollBars = System.Windows.Forms.ScrollBars.None
		Me.txtValorPago.TabStop = True
		Me.txtValorPago.Visible = True
		Me.txtValorPago.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
		Me.txtValorPago.Name = "txtValorPago"
		Me.Label1.Text = "Descripción de la Forma de Pago"
		Me.Label1.Size = New System.Drawing.Size(157, 13)
		Me.Label1.Location = New System.Drawing.Point(16, 16)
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
		Me.Label2.Text = "Valor pago:"
		Me.Label2.Size = New System.Drawing.Size(54, 13)
		Me.Label2.Location = New System.Drawing.Point(16, 64)
		Me.Label2.TabIndex = 4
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
		Me.cmdOK.Location = New System.Drawing.Point(224, 8)
		Me.cmdOK.TabIndex = 1
		Me.cmdOK.BackColor = System.Drawing.SystemColors.Control
		Me.cmdOK.CausesValidation = True
		Me.cmdOK.Enabled = True
		Me.cmdOK.ForeColor = System.Drawing.SystemColors.ControlText
		Me.cmdOK.Cursor = System.Windows.Forms.Cursors.Default
		Me.cmdOK.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.cmdOK.TabStop = True
		Me.cmdOK.Name = "cmdOK"
		Me.cmdFechar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.CancelButton = Me.cmdFechar
		Me.cmdFechar.Text = "&Cerrar"
		Me.cmdFechar.Size = New System.Drawing.Size(81, 25)
		Me.cmdFechar.Location = New System.Drawing.Point(224, 40)
		Me.cmdFechar.TabIndex = 3
		Me.cmdFechar.BackColor = System.Drawing.SystemColors.Control
		Me.cmdFechar.CausesValidation = True
		Me.cmdFechar.Enabled = True
		Me.cmdFechar.ForeColor = System.Drawing.SystemColors.ControlText
		Me.cmdFechar.Cursor = System.Windows.Forms.Cursors.Default
		Me.cmdFechar.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.cmdFechar.TabStop = True
		Me.cmdFechar.Name = "cmdFechar"
		Me.Controls.Add(Frame1)
		Me.Controls.Add(cmdOK)
		Me.Controls.Add(cmdFechar)
		Me.Frame1.Controls.Add(ComboFormaPago)
		Me.Frame1.Controls.Add(txtValorPago)
		Me.Frame1.Controls.Add(Label1)
		Me.Frame1.Controls.Add(Label2)
		Me.Frame1.ResumeLayout(False)
		Me.ResumeLayout(False)
		Me.PerformLayout()
	End Sub
#End Region 
End Class