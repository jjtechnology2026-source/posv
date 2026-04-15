namespace FiscalApp
{
    partial class FormReporteMF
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
            this.rbRZ = new System.Windows.Forms.RadioButton();
            this.rbFecha = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tbFecha1 = new System.Windows.Forms.DateTimePicker();
            this.tbRZ1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tbRZ2 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbFecha2 = new System.Windows.Forms.DateTimePicker();
            this.btAnula = new System.Windows.Forms.Button();
            this.btOK = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rbCompleto = new System.Windows.Forms.RadioButton();
            this.rbSimplificado = new System.Windows.Forms.RadioButton();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // rbRZ
            // 
            this.rbRZ.AutoSize = true;
            this.rbRZ.Location = new System.Drawing.Point(6, 19);
            this.rbRZ.Name = "rbRZ";
            this.rbRZ.Size = new System.Drawing.Size(123, 17);
            this.rbRZ.TabIndex = 0;
            this.rbRZ.TabStop = true;
            this.rbRZ.Text = "Rango de Reporte Z";
            this.rbRZ.UseVisualStyleBackColor = true;
            this.rbRZ.CheckedChanged += new System.EventHandler(this.ChangeTipoParametro);
            // 
            // rbFecha
            // 
            this.rbFecha.AutoSize = true;
            this.rbFecha.Location = new System.Drawing.Point(245, 19);
            this.rbFecha.Name = "rbFecha";
            this.rbFecha.Size = new System.Drawing.Size(110, 17);
            this.rbFecha.TabIndex = 1;
            this.rbFecha.TabStop = true;
            this.rbFecha.Text = "Rango de Fechas";
            this.rbFecha.UseVisualStyleBackColor = true;
            this.rbFecha.CheckedChanged += new System.EventHandler(this.ChangeTipoParametro);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbRZ);
            this.groupBox1.Controls.Add(this.rbFecha);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(409, 52);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Tipo Parámetro";
            // 
            // tbFecha1
            // 
            this.tbFecha1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.tbFecha1.Location = new System.Drawing.Point(285, 125);
            this.tbFecha1.Name = "tbFecha1";
            this.tbFecha1.Size = new System.Drawing.Size(104, 20);
            this.tbFecha1.TabIndex = 3;
            // 
            // tbRZ1
            // 
            this.tbRZ1.Location = new System.Drawing.Point(80, 126);
            this.tbRZ1.MaxLength = 4;
            this.tbRZ1.Name = "tbRZ1";
            this.tbRZ1.Size = new System.Drawing.Size(52, 20);
            this.tbRZ1.TabIndex = 4;
            this.tbRZ1.Text = "0001";
            this.tbRZ1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.FiltroNumero);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(222, 155);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Fecha Fin:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(21, 129);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "RZ Inicio:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(21, 155);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(42, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "RZ Fin:";
            // 
            // tbRZ2
            // 
            this.tbRZ2.Location = new System.Drawing.Point(80, 152);
            this.tbRZ2.MaxLength = 4;
            this.tbRZ2.Name = "tbRZ2";
            this.tbRZ2.Size = new System.Drawing.Size(52, 20);
            this.tbRZ2.TabIndex = 8;
            this.tbRZ2.Text = "0010";
            this.tbRZ2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.FiltroNumero);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(211, 129);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(68, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "Fecha Inicio:";
            // 
            // tbFecha2
            // 
            this.tbFecha2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.tbFecha2.Location = new System.Drawing.Point(285, 151);
            this.tbFecha2.Name = "tbFecha2";
            this.tbFecha2.Size = new System.Drawing.Size(104, 20);
            this.tbFecha2.TabIndex = 10;
            // 
            // btAnula
            // 
            this.btAnula.Location = new System.Drawing.Point(219, 197);
            this.btAnula.Name = "btAnula";
            this.btAnula.Size = new System.Drawing.Size(75, 23);
            this.btAnula.TabIndex = 12;
            this.btAnula.Text = "Anula";
            this.btAnula.UseVisualStyleBackColor = true;
            this.btAnula.Click += new System.EventHandler(this.btAnula_Click);
            // 
            // btOK
            // 
            this.btOK.Location = new System.Drawing.Point(138, 197);
            this.btOK.Name = "btOK";
            this.btOK.Size = new System.Drawing.Size(75, 23);
            this.btOK.TabIndex = 11;
            this.btOK.Text = "OK";
            this.btOK.UseVisualStyleBackColor = true;
            this.btOK.Click += new System.EventHandler(this.btOK_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rbCompleto);
            this.groupBox2.Controls.Add(this.rbSimplificado);
            this.groupBox2.Location = new System.Drawing.Point(14, 70);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(199, 52);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Tipo Reporte";
            // 
            // rbCompleto
            // 
            this.rbCompleto.AutoSize = true;
            this.rbCompleto.Location = new System.Drawing.Point(6, 19);
            this.rbCompleto.Name = "rbCompleto";
            this.rbCompleto.Size = new System.Drawing.Size(69, 17);
            this.rbCompleto.TabIndex = 0;
            this.rbCompleto.TabStop = true;
            this.rbCompleto.Text = "Completo";
            this.rbCompleto.UseVisualStyleBackColor = true;
            // 
            // rbSimplificado
            // 
            this.rbSimplificado.AutoSize = true;
            this.rbSimplificado.Location = new System.Drawing.Point(96, 19);
            this.rbSimplificado.Name = "rbSimplificado";
            this.rbSimplificado.Size = new System.Drawing.Size(81, 17);
            this.rbSimplificado.TabIndex = 1;
            this.rbSimplificado.TabStop = true;
            this.rbSimplificado.Text = "Simplificado";
            this.rbSimplificado.UseVisualStyleBackColor = true;
            // 
            // FormReporteMF
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(435, 234);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.btAnula);
            this.Controls.Add(this.btOK);
            this.Controls.Add(this.tbFecha2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tbRZ2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbRZ1);
            this.Controls.Add(this.tbFecha1);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "FormReporteMF";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reporte de la MF";
            this.Load += new System.EventHandler(this.FormReporteMF_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton rbRZ;
        private System.Windows.Forms.RadioButton rbFecha;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DateTimePicker tbFecha1;
        private System.Windows.Forms.TextBox tbRZ1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbRZ2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker tbFecha2;
        private System.Windows.Forms.Button btAnula;
        private System.Windows.Forms.Button btOK;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rbCompleto;
        private System.Windows.Forms.RadioButton rbSimplificado;
    }
}