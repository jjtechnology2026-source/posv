namespace FiscalApp
{
    partial class FormReporteZ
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
            this.label1 = new System.Windows.Forms.Label();
            this.btAnula = new System.Windows.Forms.Button();
            this.btOK = new System.Windows.Forms.Button();
            this.tbDataHora = new System.Windows.Forms.DateTimePicker();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 13);
            this.label1.TabIndex = 24;
            this.label1.Text = "Fecha y Hora:";
            // 
            // btAnula
            // 
            this.btAnula.Location = new System.Drawing.Point(156, 65);
            this.btAnula.Name = "btAnula";
            this.btAnula.Size = new System.Drawing.Size(75, 23);
            this.btAnula.TabIndex = 23;
            this.btAnula.Text = "Anula";
            this.btAnula.UseVisualStyleBackColor = true;
            this.btAnula.Click += new System.EventHandler(this.btAnula_Click);
            // 
            // btOK
            // 
            this.btOK.Location = new System.Drawing.Point(54, 65);
            this.btOK.Name = "btOK";
            this.btOK.Size = new System.Drawing.Size(75, 23);
            this.btOK.TabIndex = 22;
            this.btOK.Text = "OK";
            this.btOK.UseVisualStyleBackColor = true;
            this.btOK.Click += new System.EventHandler(this.btOK_Click);
            // 
            // tbDataHora
            // 
            this.tbDataHora.CustomFormat = "dd/MM/yyyy hh:mm:ss";
            this.tbDataHora.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.tbDataHora.Location = new System.Drawing.Point(91, 26);
            this.tbDataHora.Name = "tbDataHora";
            this.tbDataHora.Size = new System.Drawing.Size(150, 20);
            this.tbDataHora.TabIndex = 25;
            // 
            // FormReporteZ
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 114);
            this.Controls.Add(this.tbDataHora);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btAnula);
            this.Controls.Add(this.btOK);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "FormReporteZ";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reporte Z";
            this.Load += new System.EventHandler(this.FormReporteZ_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btAnula;
        private System.Windows.Forms.Button btOK;
        private System.Windows.Forms.DateTimePicker tbDataHora;
    }
}