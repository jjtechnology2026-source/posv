namespace FiscalApp
{
    partial class FormTerminaCierreFiscal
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
            this.tbMensajePromocional = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btOK = new System.Windows.Forms.Button();
            this.btAnula = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // tbMensajePromocional
            // 
            this.tbMensajePromocional.Location = new System.Drawing.Point(12, 33);
            this.tbMensajePromocional.Multiline = true;
            this.tbMensajePromocional.Name = "tbMensajePromocional";
            this.tbMensajePromocional.Size = new System.Drawing.Size(314, 68);
            this.tbMensajePromocional.TabIndex = 2;
            this.tbMensajePromocional.Text = "Gracias por su preferencia!!!";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(111, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Mensaje Promocional:";
            // 
            // btOK
            // 
            this.btOK.Location = new System.Drawing.Point(72, 99);
            this.btOK.Name = "btOK";
            this.btOK.Size = new System.Drawing.Size(75, 23);
            this.btOK.TabIndex = 0;
            this.btOK.Text = "OK";
            this.btOK.Click += new System.EventHandler(this.btOK_Click);
            // 
            // btAnula
            // 
            this.btAnula.Location = new System.Drawing.Point(163, 99);
            this.btAnula.Name = "btAnula";
            this.btAnula.Size = new System.Drawing.Size(75, 23);
            this.btAnula.TabIndex = 1;
            this.btAnula.Text = "Anula";
            this.btAnula.Click += new System.EventHandler(this.btAnula_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(111, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Mensaje Promocional:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(15, 25);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(314, 68);
            this.textBox1.TabIndex = 6;
            this.textBox1.Text = "Gracias por su preferencia!!!";
            // 
            // FormTerminaCierreFiscal
            // 
            this.ClientSize = new System.Drawing.Size(340, 143);
            this.Controls.Add(this.btOK);
            this.Controls.Add(this.btAnula);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "FormTerminaCierreFiscal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Termina el Cierre de Comprobante";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbMensajePromocional;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btOK;
        private System.Windows.Forms.Button btAnula;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox1;
    }
}