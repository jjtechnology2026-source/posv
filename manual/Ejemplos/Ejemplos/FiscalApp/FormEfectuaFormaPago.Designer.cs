namespace FiscalApp
{
    partial class FormEfectuaFormaPago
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
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tbValor = new System.Windows.Forms.TextBox();
            this.btAnula = new System.Windows.Forms.Button();
            this.btOK = new System.Windows.Forms.Button();
            this.cbForma = new System.Windows.Forms.TextBox();
            this.tbDescripcion = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(44, 12);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(82, 13);
            this.label5.TabIndex = 40;
            this.label5.Text = "Forma de Pago:";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(32, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 13);
            this.label1.TabIndex = 39;
            this.label1.Text = "Valor Forma Pago:";
            // 
            // tbValor
            // 
            this.tbValor.Location = new System.Drawing.Point(132, 35);
            this.tbValor.MaxLength = 14;
            this.tbValor.Name = "tbValor";
            this.tbValor.Size = new System.Drawing.Size(92, 20);
            this.tbValor.TabIndex = 38;
            this.tbValor.Text = "2000";
            this.tbValor.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbValor_KeyPress);
            // 
            // btAnula
            // 
            this.btAnula.Location = new System.Drawing.Point(167, 177);
            this.btAnula.Name = "btAnula";
            this.btAnula.Size = new System.Drawing.Size(75, 23);
            this.btAnula.TabIndex = 47;
            this.btAnula.Text = "Anula";
            this.btAnula.UseVisualStyleBackColor = true;
            this.btAnula.Click += new System.EventHandler(this.btAnula_Click);
            // 
            // btOK
            // 
            this.btOK.Location = new System.Drawing.Point(86, 177);
            this.btOK.Name = "btOK";
            this.btOK.Size = new System.Drawing.Size(75, 23);
            this.btOK.TabIndex = 46;
            this.btOK.Text = "OK";
            this.btOK.UseVisualStyleBackColor = true;
            this.btOK.Click += new System.EventHandler(this.btOK_Click);
            // 
            // cbForma
            // 
            this.cbForma.Location = new System.Drawing.Point(132, 9);
            this.cbForma.MaxLength = 16;
            this.cbForma.Name = "cbForma";
            this.cbForma.Size = new System.Drawing.Size(126, 20);
            this.cbForma.TabIndex = 48;
            this.cbForma.Text = "Dinero";
            // 
            // tbDescripcion
            // 
            this.tbDescripcion.Location = new System.Drawing.Point(132, 61);
            this.tbDescripcion.MaxLength = 80;
            this.tbDescripcion.Multiline = true;
            this.tbDescripcion.Name = "tbDescripcion";
            this.tbDescripcion.Size = new System.Drawing.Size(242, 90);
            this.tbDescripcion.TabIndex = 49;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(60, 57);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 13);
            this.label2.TabIndex = 50;
            this.label2.Text = "Descripcion:";
            // 
            // FormEfectuaFormaPago
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(398, 217);
            this.Controls.Add(this.tbDescripcion);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbForma);
            this.Controls.Add(this.btAnula);
            this.Controls.Add(this.btOK);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbValor);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "FormEfectuaFormaPago";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Efectua Forma de Pago";
            this.Load += new System.EventHandler(this.FormEfectuaFormaPago_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbValor;
        private System.Windows.Forms.Button btAnula;
        private System.Windows.Forms.Button btOK;
        private System.Windows.Forms.TextBox cbForma;
        private System.Windows.Forms.TextBox tbDescripcion;
        private System.Windows.Forms.Label label2;
    }
}