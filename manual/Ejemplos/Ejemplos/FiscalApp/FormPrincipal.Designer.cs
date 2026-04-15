namespace FiscalApp
{
    partial class FormPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPrincipal));
            this.menuPrincipal = new System.Windows.Forms.MenuStrip();
            this.archivoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.configuracionesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.funcionesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.verificarConexiónToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.testesBemaFIToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gbComprobantes = new System.Windows.Forms.GroupBox();
            this.btEfetuaFormaPago = new System.Windows.Forms.Button();
            this.btAnulacionArticulo = new System.Windows.Forms.Button();
            this.btAnulacionComprobante = new System.Windows.Forms.Button();
            this.btTerminaCierre = new System.Windows.Forms.Button();
            this.btEmpiezaCierre = new System.Windows.Forms.Button();
            this.btArticulo = new System.Windows.Forms.Button();
            this.btAbreCredito = new System.Windows.Forms.Button();
            this.btAbreFactura = new System.Windows.Forms.Button();
            this.gbInformes = new System.Windows.Forms.GroupBox();
            this.btReporteMF = new System.Windows.Forms.Button();
            this.btReporteZ = new System.Windows.Forms.Button();
            this.btLecturaX = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.grbActual = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tbIVANoIncluido = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tbIVAIncluido = new System.Windows.Forms.TextBox();
            this.lbCOO = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tbSubtotal = new System.Windows.Forms.TextBox();
            this.btAbreDebito = new System.Windows.Forms.Button();
            this.gbComprobantes.SuspendLayout();
            this.gbInformes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.grbActual.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuPrincipal
            // 
            this.menuPrincipal.Location = new System.Drawing.Point(0, 0);
            this.menuPrincipal.Name = "menuPrincipal";
            this.menuPrincipal.Size = new System.Drawing.Size(459, 24);
            this.menuPrincipal.TabIndex = 0;
            this.menuPrincipal.Text = "menuStrip1";
            // 
            // archivoToolStripMenuItem
            // 
            this.archivoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.configuracionesToolStripMenuItem});
            this.archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            this.archivoToolStripMenuItem.Size = new System.Drawing.Size(60, 20);
            this.archivoToolStripMenuItem.Text = "Archivo";
            // 
            // configuracionesToolStripMenuItem
            // 
            this.configuracionesToolStripMenuItem.Name = "configuracionesToolStripMenuItem";
            this.configuracionesToolStripMenuItem.Size = new System.Drawing.Size(161, 22);
            this.configuracionesToolStripMenuItem.Text = "Configuraciones";
            this.configuracionesToolStripMenuItem.Click += new System.EventHandler(this.configuracionesToolStripMenuItem_Click);
            // 
            // funcionesToolStripMenuItem
            // 
            this.funcionesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.verificarConexiónToolStripMenuItem,
            this.testesBemaFIToolStripMenuItem});
            this.funcionesToolStripMenuItem.Name = "funcionesToolStripMenuItem";
            this.funcionesToolStripMenuItem.Size = new System.Drawing.Size(85, 20);
            this.funcionesToolStripMenuItem.Text = "Operaciones";
            // 
            // verificarConexiónToolStripMenuItem
            // 
            this.verificarConexiónToolStripMenuItem.Name = "verificarConexiónToolStripMenuItem";
            this.verificarConexiónToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.verificarConexiónToolStripMenuItem.Text = "Verificar Conexión";
            this.verificarConexiónToolStripMenuItem.Click += new System.EventHandler(this.verificarConexiónToolStripMenuItem_Click);
            // 
            // testesBemaFIToolStripMenuItem
            // 
            this.testesBemaFIToolStripMenuItem.Name = "testesBemaFIToolStripMenuItem";
            this.testesBemaFIToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.testesBemaFIToolStripMenuItem.Text = "Testes BemaFI";
            this.testesBemaFIToolStripMenuItem.Visible = false;
            this.testesBemaFIToolStripMenuItem.Click += new System.EventHandler(this.testesBemaFIToolStripMenuItem_Click);
            // 
            // gbComprobantes
            // 
            this.gbComprobantes.Controls.Add(this.btAbreDebito);
            this.gbComprobantes.Controls.Add(this.btEfetuaFormaPago);
            this.gbComprobantes.Controls.Add(this.btAnulacionArticulo);
            this.gbComprobantes.Controls.Add(this.btAnulacionComprobante);
            this.gbComprobantes.Controls.Add(this.btTerminaCierre);
            this.gbComprobantes.Controls.Add(this.btEmpiezaCierre);
            this.gbComprobantes.Controls.Add(this.btArticulo);
            this.gbComprobantes.Controls.Add(this.btAbreCredito);
            this.gbComprobantes.Controls.Add(this.btAbreFactura);
            this.gbComprobantes.Location = new System.Drawing.Point(21, 85);
            this.gbComprobantes.Name = "gbComprobantes";
            this.gbComprobantes.Size = new System.Drawing.Size(419, 268);
            this.gbComprobantes.TabIndex = 1;
            this.gbComprobantes.TabStop = false;
            this.gbComprobantes.Text = "Comprobantes Fiscales";
            // 
            // btEfetuaFormaPago
            // 
            this.btEfetuaFormaPago.Location = new System.Drawing.Point(109, 106);
            this.btEfetuaFormaPago.Name = "btEfetuaFormaPago";
            this.btEfetuaFormaPago.Size = new System.Drawing.Size(200, 23);
            this.btEfetuaFormaPago.TabIndex = 12;
            this.btEfetuaFormaPago.Text = "Efectua Forma de Pago";
            this.btEfetuaFormaPago.UseVisualStyleBackColor = true;
            this.btEfetuaFormaPago.Click += new System.EventHandler(this.btEfetuaFormaPago_Click);
            // 
            // btAnulacionArticulo
            // 
            this.btAnulacionArticulo.Location = new System.Drawing.Point(6, 230);
            this.btAnulacionArticulo.Name = "btAnulacionArticulo";
            this.btAnulacionArticulo.Size = new System.Drawing.Size(200, 23);
            this.btAnulacionArticulo.TabIndex = 8;
            this.btAnulacionArticulo.Text = "Anulación de Artículo";
            this.btAnulacionArticulo.UseVisualStyleBackColor = true;
            this.btAnulacionArticulo.Click += new System.EventHandler(this.btAnulacionArticulo_Click);
            // 
            // btAnulacionComprobante
            // 
            this.btAnulacionComprobante.Location = new System.Drawing.Point(6, 202);
            this.btAnulacionComprobante.Name = "btAnulacionComprobante";
            this.btAnulacionComprobante.Size = new System.Drawing.Size(200, 23);
            this.btAnulacionComprobante.TabIndex = 7;
            this.btAnulacionComprobante.Text = "Anulación del Comprobante";
            this.btAnulacionComprobante.UseVisualStyleBackColor = true;
            this.btAnulacionComprobante.Click += new System.EventHandler(this.btAnulacionComprobante_Click);
            // 
            // btTerminaCierre
            // 
            this.btTerminaCierre.Location = new System.Drawing.Point(109, 135);
            this.btTerminaCierre.Name = "btTerminaCierre";
            this.btTerminaCierre.Size = new System.Drawing.Size(200, 23);
            this.btTerminaCierre.TabIndex = 6;
            this.btTerminaCierre.Text = "Termina el Cierre del Comprobante";
            this.btTerminaCierre.UseVisualStyleBackColor = true;
            this.btTerminaCierre.Click += new System.EventHandler(this.btTerminaCierre_Click);
            // 
            // btEmpiezaCierre
            // 
            this.btEmpiezaCierre.Location = new System.Drawing.Point(109, 77);
            this.btEmpiezaCierre.Name = "btEmpiezaCierre";
            this.btEmpiezaCierre.Size = new System.Drawing.Size(200, 23);
            this.btEmpiezaCierre.TabIndex = 5;
            this.btEmpiezaCierre.Text = "Empieza el Cierre del Comprobante";
            this.btEmpiezaCierre.UseVisualStyleBackColor = true;
            this.btEmpiezaCierre.Click += new System.EventHandler(this.btEmpiezaCierre_Click);
            // 
            // btArticulo
            // 
            this.btArticulo.Location = new System.Drawing.Point(109, 48);
            this.btArticulo.Name = "btArticulo";
            this.btArticulo.Size = new System.Drawing.Size(200, 23);
            this.btArticulo.TabIndex = 4;
            this.btArticulo.Text = "Venta de Artículo";
            this.btArticulo.UseVisualStyleBackColor = true;
            this.btArticulo.Click += new System.EventHandler(this.btArticulo_Click);
            // 
            // btAbreCredito
            // 
            this.btAbreCredito.Location = new System.Drawing.Point(109, 19);
            this.btAbreCredito.Name = "btAbreCredito";
            this.btAbreCredito.Size = new System.Drawing.Size(97, 23);
            this.btAbreCredito.TabIndex = 2;
            this.btAbreCredito.Text = "Abre N. Credito";
            this.btAbreCredito.UseVisualStyleBackColor = true;
            this.btAbreCredito.Click += new System.EventHandler(this.btAbreCredito_Click);
            // 
            // btAbreFactura
            // 
            this.btAbreFactura.Location = new System.Drawing.Point(6, 19);
            this.btAbreFactura.Name = "btAbreFactura";
            this.btAbreFactura.Size = new System.Drawing.Size(97, 23);
            this.btAbreFactura.TabIndex = 0;
            this.btAbreFactura.Text = "Abre Factura";
            this.btAbreFactura.UseVisualStyleBackColor = true;
            this.btAbreFactura.Click += new System.EventHandler(this.btAbreFactura_Click);
            // 
            // gbInformes
            // 
            this.gbInformes.Controls.Add(this.btReporteMF);
            this.gbInformes.Controls.Add(this.btReporteZ);
            this.gbInformes.Controls.Add(this.btLecturaX);
            this.gbInformes.Location = new System.Drawing.Point(21, 481);
            this.gbInformes.Name = "gbInformes";
            this.gbInformes.Size = new System.Drawing.Size(419, 56);
            this.gbInformes.TabIndex = 2;
            this.gbInformes.TabStop = false;
            this.gbInformes.Text = "Informes Fiscales";
            // 
            // btReporteMF
            // 
            this.btReporteMF.Enabled = false;
            this.btReporteMF.Location = new System.Drawing.Point(292, 19);
            this.btReporteMF.Name = "btReporteMF";
            this.btReporteMF.Size = new System.Drawing.Size(97, 23);
            this.btReporteMF.TabIndex = 9;
            this.btReporteMF.Text = "Reporte MF";
            this.btReporteMF.UseVisualStyleBackColor = true;
            this.btReporteMF.Click += new System.EventHandler(this.btReporteMF_Click);
            // 
            // btReporteZ
            // 
            this.btReporteZ.Location = new System.Drawing.Point(177, 19);
            this.btReporteZ.Name = "btReporteZ";
            this.btReporteZ.Size = new System.Drawing.Size(97, 23);
            this.btReporteZ.TabIndex = 8;
            this.btReporteZ.Text = "Reporte \"Z\"";
            this.btReporteZ.UseVisualStyleBackColor = true;
            this.btReporteZ.Click += new System.EventHandler(this.btReporteZ_Click);
            // 
            // btLecturaX
            // 
            this.btLecturaX.Location = new System.Drawing.Point(61, 19);
            this.btLecturaX.Name = "btLecturaX";
            this.btLecturaX.Size = new System.Drawing.Size(97, 23);
            this.btLecturaX.TabIndex = 7;
            this.btLecturaX.Text = "Lectura \"X\"";
            this.btLecturaX.UseVisualStyleBackColor = true;
            this.btLecturaX.Click += new System.EventHandler(this.btLecturaX_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.White;
            this.pictureBox2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBox2.Image = global::FiscalApp.Properties.Resources.logo_bema;
            this.pictureBox2.Location = new System.Drawing.Point(21, 12);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(115, 67);
            this.pictureBox2.TabIndex = 12;
            this.pictureBox2.TabStop = false;
            // 
            // grbActual
            // 
            this.grbActual.Controls.Add(this.label3);
            this.grbActual.Controls.Add(this.tbIVANoIncluido);
            this.grbActual.Controls.Add(this.label2);
            this.grbActual.Controls.Add(this.tbIVAIncluido);
            this.grbActual.Controls.Add(this.lbCOO);
            this.grbActual.Controls.Add(this.label1);
            this.grbActual.Controls.Add(this.tbSubtotal);
            this.grbActual.Location = new System.Drawing.Point(21, 359);
            this.grbActual.Name = "grbActual";
            this.grbActual.Size = new System.Drawing.Size(419, 116);
            this.grbActual.TabIndex = 19;
            this.grbActual.TabStop = false;
            this.grbActual.Text = "Comprobante Actual";
            this.grbActual.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 81);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 13);
            this.label3.TabIndex = 25;
            this.label3.Text = "IVA No Incluido:";
            // 
            // tbIVANoIncluido
            // 
            this.tbIVANoIncluido.Location = new System.Drawing.Point(98, 78);
            this.tbIVANoIncluido.Name = "tbIVANoIncluido";
            this.tbIVANoIncluido.ReadOnly = true;
            this.tbIVANoIncluido.Size = new System.Drawing.Size(100, 20);
            this.tbIVANoIncluido.TabIndex = 24;
            this.tbIVANoIncluido.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(23, 55);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 13);
            this.label2.TabIndex = 23;
            this.label2.Text = "IVA Subtotal:";
            // 
            // tbIVAIncluido
            // 
            this.tbIVAIncluido.Location = new System.Drawing.Point(98, 52);
            this.tbIVAIncluido.Name = "tbIVAIncluido";
            this.tbIVAIncluido.ReadOnly = true;
            this.tbIVAIncluido.Size = new System.Drawing.Size(100, 20);
            this.tbIVAIncluido.TabIndex = 22;
            this.tbIVAIncluido.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lbCOO
            // 
            this.lbCOO.AutoSize = true;
            this.lbCOO.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCOO.Location = new System.Drawing.Point(289, 26);
            this.lbCOO.Name = "lbCOO";
            this.lbCOO.Size = new System.Drawing.Size(90, 13);
            this.lbCOO.TabIndex = 21;
            this.lbCOO.Text = "COO: 0000001";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(43, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 13);
            this.label1.TabIndex = 19;
            this.label1.Text = "Subtotal:";
            // 
            // tbSubtotal
            // 
            this.tbSubtotal.Location = new System.Drawing.Point(98, 26);
            this.tbSubtotal.Name = "tbSubtotal";
            this.tbSubtotal.ReadOnly = true;
            this.tbSubtotal.Size = new System.Drawing.Size(100, 20);
            this.tbSubtotal.TabIndex = 18;
            this.tbSubtotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // btAbreDebito
            // 
            this.btAbreDebito.Location = new System.Drawing.Point(212, 19);
            this.btAbreDebito.Name = "btAbreDebito";
            this.btAbreDebito.Size = new System.Drawing.Size(97, 23);
            this.btAbreDebito.TabIndex = 13;
            this.btAbreDebito.Text = "Abre N. Debito";
            this.btAbreDebito.UseVisualStyleBackColor = true;
            this.btAbreDebito.Click += new System.EventHandler(this.btAbreDebito_Click_1);
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(459, 546);
            this.Controls.Add(this.grbActual);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.gbInformes);
            this.Controls.Add(this.gbComprobantes);
            this.Controls.Add(this.menuPrincipal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuPrincipal;
            this.Name = "FormPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MP-4000 TH FI Test Application - v0.0.0.1";
            this.Load += new System.EventHandler(this.FormPrincipal_Load);
            this.gbComprobantes.ResumeLayout(false);
            this.gbInformes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.grbActual.ResumeLayout(false);
            this.grbActual.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuPrincipal;
        private System.Windows.Forms.ToolStripMenuItem archivoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem funcionesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem verificarConexiónToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem configuracionesToolStripMenuItem;
        private System.Windows.Forms.GroupBox gbComprobantes;
        private System.Windows.Forms.Button btEmpiezaCierre;
        private System.Windows.Forms.Button btArticulo;
        private System.Windows.Forms.Button btAbreCredito;
        private System.Windows.Forms.Button btAbreFactura;
        private System.Windows.Forms.Button btTerminaCierre;
        private System.Windows.Forms.GroupBox gbInformes;
        private System.Windows.Forms.Button btReporteMF;
        private System.Windows.Forms.Button btReporteZ;
        private System.Windows.Forms.Button btLecturaX;
        private System.Windows.Forms.Button btAnulacionArticulo;
        private System.Windows.Forms.Button btAnulacionComprobante;
        private System.Windows.Forms.Button btEfetuaFormaPago;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.ToolStripMenuItem testesBemaFIToolStripMenuItem;
        private System.Windows.Forms.GroupBox grbActual;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbSubtotal;
        private System.Windows.Forms.Label lbCOO;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbIVAIncluido;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbIVANoIncluido;
        private System.Windows.Forms.Button btAbreDebito;
    }
}

