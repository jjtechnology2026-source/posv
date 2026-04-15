<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmVendeArticulo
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
	Public WithEvents cmdFechar As System.Windows.Forms.Button
	Public WithEvents cmdOK As System.Windows.Forms.Button
	Public WithEvents txtAliquota As System.Windows.Forms.TextBox
	Public WithEvents txtDescricao As System.Windows.Forms.TextBox
	Public WithEvents txtCodigo As System.Windows.Forms.TextBox
	Public WithEvents optQtdeInteira As System.Windows.Forms.RadioButton
	Public WithEvents optQtdeFracionaria As System.Windows.Forms.RadioButton
	Public WithEvents txtQtde As System.Windows.Forms.TextBox
	Public WithEvents Label4 As System.Windows.Forms.Label
	Public WithEvents Frame2 As System.Windows.Forms.GroupBox
	Public WithEvents txtValorUnitario As System.Windows.Forms.TextBox
	Public WithEvents opt3casas As System.Windows.Forms.RadioButton
	Public WithEvents opt2casas As System.Windows.Forms.RadioButton
	Public WithEvents Label5 As System.Windows.Forms.Label
	Public WithEvents Frame3 As System.Windows.Forms.GroupBox
	Public WithEvents optDescValor As System.Windows.Forms.RadioButton
	Public WithEvents optDescPercentual As System.Windows.Forms.RadioButton
	Public WithEvents txtDesconto As System.Windows.Forms.TextBox
	Public WithEvents Label6 As System.Windows.Forms.Label
	Public WithEvents Frame4 As System.Windows.Forms.GroupBox
	Public WithEvents Label3 As System.Windows.Forms.Label
	Public WithEvents Label2 As System.Windows.Forms.Label
	Public WithEvents Label1 As System.Windows.Forms.Label
	Public WithEvents Frame1 As System.Windows.Forms.GroupBox
	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
		Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(frmVendeArticulo))
		Me.components = New System.ComponentModel.Container()
		Me.ToolTip1 = New System.Windows.Forms.ToolTip(components)
		Me.cmdFechar = New System.Windows.Forms.Button
		Me.cmdOK = New System.Windows.Forms.Button
		Me.Frame1 = New System.Windows.Forms.GroupBox
		Me.txtAliquota = New System.Windows.Forms.TextBox
		Me.txtDescricao = New System.Windows.Forms.TextBox
		Me.txtCodigo = New System.Windows.Forms.TextBox
		Me.Frame2 = New System.Windows.Forms.GroupBox
		Me.optQtdeInteira = New System.Windows.Forms.RadioButton
		Me.optQtdeFracionaria = New System.Windows.Forms.RadioButton
		Me.txtQtde = New System.Windows.Forms.TextBox
		Me.Label4 = New System.Windows.Forms.Label
		Me.Frame3 = New System.Windows.Forms.GroupBox
		Me.txtValorUnitario = New System.Windows.Forms.TextBox
		Me.opt3casas = New System.Windows.Forms.RadioButton
		Me.opt2casas = New System.Windows.Forms.RadioButton
		Me.Label5 = New System.Windows.Forms.Label
		Me.Frame4 = New System.Windows.Forms.GroupBox
		Me.optDescValor = New System.Windows.Forms.RadioButton
		Me.optDescPercentual = New System.Windows.Forms.RadioButton
		Me.txtDesconto = New System.Windows.Forms.TextBox
		Me.Label6 = New System.Windows.Forms.Label
		Me.Label3 = New System.Windows.Forms.Label
		Me.Label2 = New System.Windows.Forms.Label
		Me.Label1 = New System.Windows.Forms.Label
		Me.Frame1.SuspendLayout()
		Me.Frame2.SuspendLayout()
		Me.Frame3.SuspendLayout()
		Me.Frame4.SuspendLayout()
		Me.SuspendLayout()
		Me.ToolTip1.Active = True
		Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
		Me.Text = "Venda de Artículo"
		Me.ClientSize = New System.Drawing.Size(449, 267)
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
		Me.Name = "frmVendeArticulo"
		Me.cmdFechar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.CancelButton = Me.cmdFechar
		Me.cmdFechar.Text = "&Cerrar"
		Me.cmdFechar.Size = New System.Drawing.Size(81, 25)
		Me.cmdFechar.Location = New System.Drawing.Point(360, 232)
		Me.cmdFechar.TabIndex = 23
		Me.cmdFechar.BackColor = System.Drawing.SystemColors.Control
		Me.cmdFechar.CausesValidation = True
		Me.cmdFechar.Enabled = True
		Me.cmdFechar.ForeColor = System.Drawing.SystemColors.ControlText
		Me.cmdFechar.Cursor = System.Windows.Forms.Cursors.Default
		Me.cmdFechar.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.cmdFechar.TabStop = True
		Me.cmdFechar.Name = "cmdFechar"
		Me.cmdOK.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.cmdOK.Text = "&OK"
		Me.AcceptButton = Me.cmdOK
		Me.cmdOK.Size = New System.Drawing.Size(81, 25)
		Me.cmdOK.Location = New System.Drawing.Point(272, 232)
		Me.cmdOK.TabIndex = 22
		Me.cmdOK.BackColor = System.Drawing.SystemColors.Control
		Me.cmdOK.CausesValidation = True
		Me.cmdOK.Enabled = True
		Me.cmdOK.ForeColor = System.Drawing.SystemColors.ControlText
		Me.cmdOK.Cursor = System.Windows.Forms.Cursors.Default
		Me.cmdOK.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.cmdOK.TabStop = True
		Me.cmdOK.Name = "cmdOK"
		Me.Frame1.Text = "Datos del Artículo"
		Me.Frame1.Size = New System.Drawing.Size(441, 225)
		Me.Frame1.Location = New System.Drawing.Point(0, 0)
		Me.Frame1.TabIndex = 0
		Me.Frame1.BackColor = System.Drawing.SystemColors.Control
		Me.Frame1.Enabled = True
		Me.Frame1.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Frame1.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Frame1.Visible = True
		Me.Frame1.Padding = New System.Windows.Forms.Padding(0)
		Me.Frame1.Name = "Frame1"
		Me.txtAliquota.AutoSize = False
		Me.txtAliquota.Size = New System.Drawing.Size(41, 19)
		Me.txtAliquota.Location = New System.Drawing.Point(72, 72)
		Me.txtAliquota.Maxlength = 4
		Me.txtAliquota.TabIndex = 18
		Me.txtAliquota.Text = "FF"
		Me.txtAliquota.AcceptsReturn = True
		Me.txtAliquota.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
		Me.txtAliquota.BackColor = System.Drawing.SystemColors.Window
		Me.txtAliquota.CausesValidation = True
		Me.txtAliquota.Enabled = True
		Me.txtAliquota.ForeColor = System.Drawing.SystemColors.WindowText
		Me.txtAliquota.HideSelection = True
		Me.txtAliquota.ReadOnly = False
		Me.txtAliquota.Cursor = System.Windows.Forms.Cursors.IBeam
		Me.txtAliquota.MultiLine = False
		Me.txtAliquota.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.txtAliquota.ScrollBars = System.Windows.Forms.ScrollBars.None
		Me.txtAliquota.TabStop = True
		Me.txtAliquota.Visible = True
		Me.txtAliquota.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
		Me.txtAliquota.Name = "txtAliquota"
		Me.txtDescricao.AutoSize = False
		Me.txtDescricao.Size = New System.Drawing.Size(249, 19)
		Me.txtDescricao.Location = New System.Drawing.Point(72, 48)
		Me.txtDescricao.Maxlength = 29
		Me.txtDescricao.TabIndex = 17
		Me.txtDescricao.Text = "Jugo de Naranja"
		Me.txtDescricao.AcceptsReturn = True
		Me.txtDescricao.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
		Me.txtDescricao.BackColor = System.Drawing.SystemColors.Window
		Me.txtDescricao.CausesValidation = True
		Me.txtDescricao.Enabled = True
		Me.txtDescricao.ForeColor = System.Drawing.SystemColors.WindowText
		Me.txtDescricao.HideSelection = True
		Me.txtDescricao.ReadOnly = False
		Me.txtDescricao.Cursor = System.Windows.Forms.Cursors.IBeam
		Me.txtDescricao.MultiLine = False
		Me.txtDescricao.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.txtDescricao.ScrollBars = System.Windows.Forms.ScrollBars.None
		Me.txtDescricao.TabStop = True
		Me.txtDescricao.Visible = True
		Me.txtDescricao.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
		Me.txtDescricao.Name = "txtDescricao"
		Me.txtCodigo.AutoSize = False
		Me.txtCodigo.Size = New System.Drawing.Size(97, 19)
		Me.txtCodigo.Location = New System.Drawing.Point(72, 24)
		Me.txtCodigo.Maxlength = 13
		Me.txtCodigo.TabIndex = 16
		Me.txtCodigo.Text = "00001"
		Me.txtCodigo.AcceptsReturn = True
		Me.txtCodigo.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
		Me.txtCodigo.BackColor = System.Drawing.SystemColors.Window
		Me.txtCodigo.CausesValidation = True
		Me.txtCodigo.Enabled = True
		Me.txtCodigo.ForeColor = System.Drawing.SystemColors.WindowText
		Me.txtCodigo.HideSelection = True
		Me.txtCodigo.ReadOnly = False
		Me.txtCodigo.Cursor = System.Windows.Forms.Cursors.IBeam
		Me.txtCodigo.MultiLine = False
		Me.txtCodigo.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.txtCodigo.ScrollBars = System.Windows.Forms.ScrollBars.None
		Me.txtCodigo.TabStop = True
		Me.txtCodigo.Visible = True
		Me.txtCodigo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
		Me.txtCodigo.Name = "txtCodigo"
		Me.Frame2.Text = "Cantidad"
		Me.Frame2.Size = New System.Drawing.Size(137, 97)
		Me.Frame2.Location = New System.Drawing.Point(8, 112)
		Me.Frame2.TabIndex = 11
		Me.Frame2.BackColor = System.Drawing.SystemColors.Control
		Me.Frame2.Enabled = True
		Me.Frame2.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Frame2.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Frame2.Visible = True
		Me.Frame2.Padding = New System.Windows.Forms.Padding(0)
		Me.Frame2.Name = "Frame2"
		Me.optQtdeInteira.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
		Me.optQtdeInteira.Text = "Entera"
		Me.optQtdeInteira.Size = New System.Drawing.Size(81, 17)
		Me.optQtdeInteira.Location = New System.Drawing.Point(8, 24)
		Me.optQtdeInteira.TabIndex = 14
		Me.optQtdeInteira.Checked = True
		Me.optQtdeInteira.CheckAlign = System.Drawing.ContentAlignment.MiddleLeft
		Me.optQtdeInteira.BackColor = System.Drawing.SystemColors.Control
		Me.optQtdeInteira.CausesValidation = True
		Me.optQtdeInteira.Enabled = True
		Me.optQtdeInteira.ForeColor = System.Drawing.SystemColors.ControlText
		Me.optQtdeInteira.Cursor = System.Windows.Forms.Cursors.Default
		Me.optQtdeInteira.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.optQtdeInteira.Appearance = System.Windows.Forms.Appearance.Normal
		Me.optQtdeInteira.TabStop = True
		Me.optQtdeInteira.Visible = True
		Me.optQtdeInteira.Name = "optQtdeInteira"
		Me.optQtdeFracionaria.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
		Me.optQtdeFracionaria.Text = "Fraccionaria"
		Me.optQtdeFracionaria.Size = New System.Drawing.Size(81, 17)
		Me.optQtdeFracionaria.Location = New System.Drawing.Point(8, 48)
		Me.optQtdeFracionaria.TabIndex = 13
		Me.optQtdeFracionaria.CheckAlign = System.Drawing.ContentAlignment.MiddleLeft
		Me.optQtdeFracionaria.BackColor = System.Drawing.SystemColors.Control
		Me.optQtdeFracionaria.CausesValidation = True
		Me.optQtdeFracionaria.Enabled = True
		Me.optQtdeFracionaria.ForeColor = System.Drawing.SystemColors.ControlText
		Me.optQtdeFracionaria.Cursor = System.Windows.Forms.Cursors.Default
		Me.optQtdeFracionaria.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.optQtdeFracionaria.Appearance = System.Windows.Forms.Appearance.Normal
		Me.optQtdeFracionaria.TabStop = True
		Me.optQtdeFracionaria.Checked = False
		Me.optQtdeFracionaria.Visible = True
		Me.optQtdeFracionaria.Name = "optQtdeFracionaria"
		Me.txtQtde.AutoSize = False
		Me.txtQtde.Size = New System.Drawing.Size(89, 19)
		Me.txtQtde.Location = New System.Drawing.Point(40, 72)
		Me.txtQtde.Maxlength = 29
		Me.txtQtde.TabIndex = 12
		Me.txtQtde.Text = "1"
		Me.txtQtde.AcceptsReturn = True
		Me.txtQtde.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
		Me.txtQtde.BackColor = System.Drawing.SystemColors.Window
		Me.txtQtde.CausesValidation = True
		Me.txtQtde.Enabled = True
		Me.txtQtde.ForeColor = System.Drawing.SystemColors.WindowText
		Me.txtQtde.HideSelection = True
		Me.txtQtde.ReadOnly = False
		Me.txtQtde.Cursor = System.Windows.Forms.Cursors.IBeam
		Me.txtQtde.MultiLine = False
		Me.txtQtde.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.txtQtde.ScrollBars = System.Windows.Forms.ScrollBars.None
		Me.txtQtde.TabStop = True
		Me.txtQtde.Visible = True
		Me.txtQtde.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
		Me.txtQtde.Name = "txtQtde"
		Me.Label4.Text = "Ctd:"
		Me.Label4.Size = New System.Drawing.Size(19, 13)
		Me.Label4.Location = New System.Drawing.Point(8, 76)
		Me.Label4.TabIndex = 15
		Me.Label4.TextAlign = System.Drawing.ContentAlignment.TopLeft
		Me.Label4.BackColor = System.Drawing.SystemColors.Control
		Me.Label4.Enabled = True
		Me.Label4.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label4.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label4.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label4.UseMnemonic = True
		Me.Label4.Visible = True
		Me.Label4.AutoSize = True
		Me.Label4.BorderStyle = System.Windows.Forms.BorderStyle.None
		Me.Label4.Name = "Label4"
		Me.Frame3.Text = "Valor Unitario"
		Me.Frame3.Size = New System.Drawing.Size(137, 97)
		Me.Frame3.Location = New System.Drawing.Point(152, 112)
		Me.Frame3.TabIndex = 6
		Me.Frame3.BackColor = System.Drawing.SystemColors.Control
		Me.Frame3.Enabled = True
		Me.Frame3.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Frame3.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Frame3.Visible = True
		Me.Frame3.Padding = New System.Windows.Forms.Padding(0)
		Me.Frame3.Name = "Frame3"
		Me.txtValorUnitario.AutoSize = False
		Me.txtValorUnitario.Size = New System.Drawing.Size(89, 19)
		Me.txtValorUnitario.Location = New System.Drawing.Point(40, 72)
		Me.txtValorUnitario.Maxlength = 29
		Me.txtValorUnitario.TabIndex = 9
		Me.txtValorUnitario.Text = "0,10"
		Me.txtValorUnitario.AcceptsReturn = True
		Me.txtValorUnitario.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
		Me.txtValorUnitario.BackColor = System.Drawing.SystemColors.Window
		Me.txtValorUnitario.CausesValidation = True
		Me.txtValorUnitario.Enabled = True
		Me.txtValorUnitario.ForeColor = System.Drawing.SystemColors.WindowText
		Me.txtValorUnitario.HideSelection = True
		Me.txtValorUnitario.ReadOnly = False
		Me.txtValorUnitario.Cursor = System.Windows.Forms.Cursors.IBeam
		Me.txtValorUnitario.MultiLine = False
		Me.txtValorUnitario.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.txtValorUnitario.ScrollBars = System.Windows.Forms.ScrollBars.None
		Me.txtValorUnitario.TabStop = True
		Me.txtValorUnitario.Visible = True
		Me.txtValorUnitario.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
		Me.txtValorUnitario.Name = "txtValorUnitario"
		Me.opt3casas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
		Me.opt3casas.Text = "3 casas decimales"
		Me.opt3casas.Size = New System.Drawing.Size(113, 17)
		Me.opt3casas.Location = New System.Drawing.Point(8, 48)
		Me.opt3casas.TabIndex = 8
		Me.opt3casas.CheckAlign = System.Drawing.ContentAlignment.MiddleLeft
		Me.opt3casas.BackColor = System.Drawing.SystemColors.Control
		Me.opt3casas.CausesValidation = True
		Me.opt3casas.Enabled = True
		Me.opt3casas.ForeColor = System.Drawing.SystemColors.ControlText
		Me.opt3casas.Cursor = System.Windows.Forms.Cursors.Default
		Me.opt3casas.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.opt3casas.Appearance = System.Windows.Forms.Appearance.Normal
		Me.opt3casas.TabStop = True
		Me.opt3casas.Checked = False
		Me.opt3casas.Visible = True
		Me.opt3casas.Name = "opt3casas"
		Me.opt2casas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
		Me.opt2casas.Text = "2 casas decimales"
		Me.opt2casas.Size = New System.Drawing.Size(113, 17)
		Me.opt2casas.Location = New System.Drawing.Point(8, 24)
		Me.opt2casas.TabIndex = 7
		Me.opt2casas.Checked = True
		Me.opt2casas.CheckAlign = System.Drawing.ContentAlignment.MiddleLeft
		Me.opt2casas.BackColor = System.Drawing.SystemColors.Control
		Me.opt2casas.CausesValidation = True
		Me.opt2casas.Enabled = True
		Me.opt2casas.ForeColor = System.Drawing.SystemColors.ControlText
		Me.opt2casas.Cursor = System.Windows.Forms.Cursors.Default
		Me.opt2casas.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.opt2casas.Appearance = System.Windows.Forms.Appearance.Normal
		Me.opt2casas.TabStop = True
		Me.opt2casas.Visible = True
		Me.opt2casas.Name = "opt2casas"
		Me.Label5.Text = "Valor:"
		Me.Label5.Size = New System.Drawing.Size(27, 13)
		Me.Label5.Location = New System.Drawing.Point(8, 76)
		Me.Label5.TabIndex = 10
		Me.Label5.TextAlign = System.Drawing.ContentAlignment.TopLeft
		Me.Label5.BackColor = System.Drawing.SystemColors.Control
		Me.Label5.Enabled = True
		Me.Label5.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label5.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label5.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label5.UseMnemonic = True
		Me.Label5.Visible = True
		Me.Label5.AutoSize = True
		Me.Label5.BorderStyle = System.Windows.Forms.BorderStyle.None
		Me.Label5.Name = "Label5"
		Me.Frame4.Text = "Descuento"
		Me.Frame4.Size = New System.Drawing.Size(137, 97)
		Me.Frame4.Location = New System.Drawing.Point(296, 112)
		Me.Frame4.TabIndex = 1
		Me.Frame4.BackColor = System.Drawing.SystemColors.Control
		Me.Frame4.Enabled = True
		Me.Frame4.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Frame4.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Frame4.Visible = True
		Me.Frame4.Padding = New System.Windows.Forms.Padding(0)
		Me.Frame4.Name = "Frame4"
		Me.optDescValor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
		Me.optDescValor.Text = "Por valor"
		Me.optDescValor.Size = New System.Drawing.Size(113, 17)
		Me.optDescValor.Location = New System.Drawing.Point(8, 24)
		Me.optDescValor.TabIndex = 4
		Me.optDescValor.Checked = True
		Me.optDescValor.CheckAlign = System.Drawing.ContentAlignment.MiddleLeft
		Me.optDescValor.BackColor = System.Drawing.SystemColors.Control
		Me.optDescValor.CausesValidation = True
		Me.optDescValor.Enabled = True
		Me.optDescValor.ForeColor = System.Drawing.SystemColors.ControlText
		Me.optDescValor.Cursor = System.Windows.Forms.Cursors.Default
		Me.optDescValor.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.optDescValor.Appearance = System.Windows.Forms.Appearance.Normal
		Me.optDescValor.TabStop = True
		Me.optDescValor.Visible = True
		Me.optDescValor.Name = "optDescValor"
		Me.optDescPercentual.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
		Me.optDescPercentual.Text = "Porcentual"
		Me.optDescPercentual.Size = New System.Drawing.Size(105, 17)
		Me.optDescPercentual.Location = New System.Drawing.Point(8, 48)
		Me.optDescPercentual.TabIndex = 3
		Me.optDescPercentual.CheckAlign = System.Drawing.ContentAlignment.MiddleLeft
		Me.optDescPercentual.BackColor = System.Drawing.SystemColors.Control
		Me.optDescPercentual.CausesValidation = True
		Me.optDescPercentual.Enabled = True
		Me.optDescPercentual.ForeColor = System.Drawing.SystemColors.ControlText
		Me.optDescPercentual.Cursor = System.Windows.Forms.Cursors.Default
		Me.optDescPercentual.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.optDescPercentual.Appearance = System.Windows.Forms.Appearance.Normal
		Me.optDescPercentual.TabStop = True
		Me.optDescPercentual.Checked = False
		Me.optDescPercentual.Visible = True
		Me.optDescPercentual.Name = "optDescPercentual"
		Me.txtDesconto.AutoSize = False
		Me.txtDesconto.Size = New System.Drawing.Size(89, 19)
		Me.txtDesconto.Location = New System.Drawing.Point(40, 72)
		Me.txtDesconto.Maxlength = 29
		Me.txtDesconto.TabIndex = 2
		Me.txtDesconto.Text = "0,00"
		Me.txtDesconto.AcceptsReturn = True
		Me.txtDesconto.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
		Me.txtDesconto.BackColor = System.Drawing.SystemColors.Window
		Me.txtDesconto.CausesValidation = True
		Me.txtDesconto.Enabled = True
		Me.txtDesconto.ForeColor = System.Drawing.SystemColors.WindowText
		Me.txtDesconto.HideSelection = True
		Me.txtDesconto.ReadOnly = False
		Me.txtDesconto.Cursor = System.Windows.Forms.Cursors.IBeam
		Me.txtDesconto.MultiLine = False
		Me.txtDesconto.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.txtDesconto.ScrollBars = System.Windows.Forms.ScrollBars.None
		Me.txtDesconto.TabStop = True
		Me.txtDesconto.Visible = True
		Me.txtDesconto.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
		Me.txtDesconto.Name = "txtDesconto"
		Me.Label6.Text = "Valor:"
		Me.Label6.Size = New System.Drawing.Size(27, 13)
		Me.Label6.Location = New System.Drawing.Point(8, 76)
		Me.Label6.TabIndex = 5
		Me.Label6.TextAlign = System.Drawing.ContentAlignment.TopLeft
		Me.Label6.BackColor = System.Drawing.SystemColors.Control
		Me.Label6.Enabled = True
		Me.Label6.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label6.Cursor = System.Windows.Forms.Cursors.Default
		Me.Label6.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Label6.UseMnemonic = True
		Me.Label6.Visible = True
		Me.Label6.AutoSize = True
		Me.Label6.BorderStyle = System.Windows.Forms.BorderStyle.None
		Me.Label6.Name = "Label6"
		Me.Label3.Text = "Alicuota:"
		Me.Label3.Size = New System.Drawing.Size(41, 13)
		Me.Label3.Location = New System.Drawing.Point(8, 76)
		Me.Label3.TabIndex = 21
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
		Me.Label2.Text = "Descripción:"
		Me.Label2.Size = New System.Drawing.Size(59, 13)
		Me.Label2.Location = New System.Drawing.Point(8, 52)
		Me.Label2.TabIndex = 20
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
		Me.Label1.Text = "Código:"
		Me.Label1.Size = New System.Drawing.Size(36, 13)
		Me.Label1.Location = New System.Drawing.Point(8, 28)
		Me.Label1.TabIndex = 19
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
		Me.Controls.Add(cmdFechar)
		Me.Controls.Add(cmdOK)
		Me.Controls.Add(Frame1)
		Me.Frame1.Controls.Add(txtAliquota)
		Me.Frame1.Controls.Add(txtDescricao)
		Me.Frame1.Controls.Add(txtCodigo)
		Me.Frame1.Controls.Add(Frame2)
		Me.Frame1.Controls.Add(Frame3)
		Me.Frame1.Controls.Add(Frame4)
		Me.Frame1.Controls.Add(Label3)
		Me.Frame1.Controls.Add(Label2)
		Me.Frame1.Controls.Add(Label1)
		Me.Frame2.Controls.Add(optQtdeInteira)
		Me.Frame2.Controls.Add(optQtdeFracionaria)
		Me.Frame2.Controls.Add(txtQtde)
		Me.Frame2.Controls.Add(Label4)
		Me.Frame3.Controls.Add(txtValorUnitario)
		Me.Frame3.Controls.Add(opt3casas)
		Me.Frame3.Controls.Add(opt2casas)
		Me.Frame3.Controls.Add(Label5)
		Me.Frame4.Controls.Add(optDescValor)
		Me.Frame4.Controls.Add(optDescPercentual)
		Me.Frame4.Controls.Add(txtDesconto)
		Me.Frame4.Controls.Add(Label6)
		Me.Frame1.ResumeLayout(False)
		Me.Frame2.ResumeLayout(False)
		Me.Frame3.ResumeLayout(False)
		Me.Frame4.ResumeLayout(False)
		Me.ResumeLayout(False)
		Me.PerformLayout()
	End Sub
#End Region 
End Class