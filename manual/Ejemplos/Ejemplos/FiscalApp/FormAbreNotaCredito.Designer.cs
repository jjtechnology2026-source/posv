namespace FiscalApp
{
    partial class FormAbreNotaCredito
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
            this.btAnula = new System.Windows.Forms.Button();
            this.btOK = new System.Windows.Forms.Button();
            this.gbCliente = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tbNombre = new System.Windows.Forms.TextBox();
            this.tbRUC = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.gbComprobanteOriginal = new System.Windows.Forms.GroupBox();
            this.tbCOO = new System.Windows.Forms.TextBox();
            this.tbFechaHora = new System.Windows.Forms.DateTimePicker();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.tbSerial = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.gbCliente.SuspendLayout();
            this.gbComprobanteOriginal.SuspendLayout();
            this.SuspendLayout();
            // 
            // btAnula
            // 
            this.btAnula.Location = new System.Drawing.Point(279, 233);
            this.btAnula.Name = "btAnula";
            this.btAnula.Size = new System.Drawing.Size(75, 23);
            this.btAnula.TabIndex = 18;
            this.btAnula.Text = "Anula";
            this.btAnula.UseVisualStyleBackColor = true;
            this.btAnula.Click += new System.EventHandler(this.btAnula_Click);
            // 
            // btOK
            // 
            this.btOK.Location = new System.Drawing.Point(198, 233);
            this.btOK.Name = "btOK";
            this.btOK.Size = new System.Drawing.Size(75, 23);
            this.btOK.TabIndex = 17;
            this.btOK.Text = "OK";
            this.btOK.UseVisualStyleBackColor = true;
            this.btOK.Click += new System.EventHandler(this.btOK_Click);
            // 
            // gbCliente
            // 
            this.gbCliente.Controls.Add(this.label1);
            this.gbCliente.Controls.Add(this.tbNombre);
            this.gbCliente.Controls.Add(this.tbRUC);
            this.gbCliente.Controls.Add(this.label2);
            this.gbCliente.Location = new System.Drawing.Point(12, 12);
            this.gbCliente.Name = "gbCliente";
            this.gbCliente.Size = new System.Drawing.Size(489, 90);
            this.gbCliente.TabIndex = 19;
            this.gbCliente.TabStop = false;
            this.gbCliente.Text = "Cliente";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Nombre Cliente:";
            // 
            // tbNombre
            // 
            this.tbNombre.Location = new System.Drawing.Point(104, 27);
            this.tbNombre.MaxLength = 150;
            this.tbNombre.Name = "tbNombre";
            this.tbNombre.Size = new System.Drawing.Size(345, 20);
            this.tbNombre.TabIndex = 0;
            this.tbNombre.Text = "Arnaldo Sosa";
            // 
            // tbRUC
            // 
            this.tbRUC.Location = new System.Drawing.Point(104, 56);
            this.tbRUC.MaxLength = 18;
            this.tbRUC.Name = "tbRUC";
            this.tbRUC.Size = new System.Drawing.Size(100, 20);
            this.tbRUC.TabIndex = 1;
            this.tbRUC.Text = "12345678";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(65, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(27, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "RIF:";
            // 
            // gbComprobanteOriginal
            // 
            this.gbComprobanteOriginal.Controls.Add(this.tbCOO);
            this.gbComprobanteOriginal.Controls.Add(this.tbFechaHora);
            this.gbComprobanteOriginal.Controls.Add(this.label11);
            this.gbComprobanteOriginal.Controls.Add(this.label12);
            this.gbComprobanteOriginal.Controls.Add(this.tbSerial);
            this.gbComprobanteOriginal.Controls.Add(this.label13);
            this.gbComprobanteOriginal.Location = new System.Drawing.Point(12, 108);
            this.gbComprobanteOriginal.Name = "gbComprobanteOriginal";
            this.gbComprobanteOriginal.Size = new System.Drawing.Size(489, 115);
            this.gbComprobanteOriginal.TabIndex = 20;
            this.gbComprobanteOriginal.TabStop = false;
            this.gbComprobanteOriginal.Text = "Comprobante Original";
            // 
            // tbCOO
            // 
            this.tbCOO.Location = new System.Drawing.Point(94, 76);
            this.tbCOO.MaxLength = 6;
            this.tbCOO.Name = "tbCOO";
            this.tbCOO.Size = new System.Drawing.Size(100, 20);
            this.tbCOO.TabIndex = 18;
            this.tbCOO.Text = "123456";
            // 
            // tbFechaHora
            // 
            this.tbFechaHora.CustomFormat = "dd/MM/yyyy hh:mm:ss";
            this.tbFechaHora.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tbFechaHora.Location = new System.Drawing.Point(94, 50);
            this.tbFechaHora.Name = "tbFechaHora";
            this.tbFechaHora.Size = new System.Drawing.Size(151, 20);
            this.tbFechaHora.TabIndex = 17;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(55, 79);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(33, 13);
            this.label11.TabIndex = 15;
            this.label11.Text = "COO:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(14, 56);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(74, 13);
            this.label12.TabIndex = 13;
            this.label12.Text = "Fecha y Hora:";
            // 
            // tbSerial
            // 
            this.tbSerial.Location = new System.Drawing.Point(94, 24);
            this.tbSerial.MaxLength = 15;
            this.tbSerial.Name = "tbSerial";
            this.tbSerial.Size = new System.Drawing.Size(116, 20);
            this.tbSerial.TabIndex = 9;
            this.tbSerial.Text = "SET001120000001";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(6, 27);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(85, 13);
            this.label13.TabIndex = 11;
            this.label13.Text = "Serial Impresora:";
            // 
            // FormAbreNotaCredito
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(528, 268);
            this.Controls.Add(this.gbComprobanteOriginal);
            this.Controls.Add(this.btAnula);
            this.Controls.Add(this.btOK);
            this.Controls.Add(this.gbCliente);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "FormAbreNotaCredito";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Abre Nota de Credito";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gbCliente.ResumeLayout(false);
            this.gbCliente.PerformLayout();
            this.gbComprobanteOriginal.ResumeLayout(false);
            this.gbComprobanteOriginal.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btAnula;
        private System.Windows.Forms.Button btOK;
        private System.Windows.Forms.GroupBox gbCliente;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbNombre;
        private System.Windows.Forms.TextBox tbRUC;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox gbComprobanteOriginal;
        private System.Windows.Forms.DateTimePicker tbFechaHora;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox tbSerial;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox tbCOO;

    }
}