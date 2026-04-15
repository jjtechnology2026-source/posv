namespace FiscalApp
{
    partial class FormAnulacionArticulo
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
            this.label1 = new System.Windows.Forms.Label();
            this.tbNumeroArticulo = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btAnula
            // 
            this.btAnula.Location = new System.Drawing.Point(155, 73);
            this.btAnula.Name = "btAnula";
            this.btAnula.Size = new System.Drawing.Size(75, 23);
            this.btAnula.TabIndex = 3;
            this.btAnula.Text = "Anula";
            this.btAnula.UseVisualStyleBackColor = true;
            this.btAnula.Click += new System.EventHandler(this.btAnula_Click);
            // 
            // btOK
            // 
            this.btOK.Location = new System.Drawing.Point(53, 73);
            this.btOK.Name = "btOK";
            this.btOK.Size = new System.Drawing.Size(75, 23);
            this.btOK.TabIndex = 2;
            this.btOK.Text = "OK";
            this.btOK.UseVisualStyleBackColor = true;
            this.btOK.Click += new System.EventHandler(this.btOK_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(74, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 13);
            this.label1.TabIndex = 20;
            this.label1.Text = "Numero Articulo:";
            // 
            // tbNumeroArticulo
            // 
            this.tbNumeroArticulo.Location = new System.Drawing.Point(165, 29);
            this.tbNumeroArticulo.MaxLength = 4;
            this.tbNumeroArticulo.Name = "tbNumeroArticulo";
            this.tbNumeroArticulo.Size = new System.Drawing.Size(44, 20);
            this.tbNumeroArticulo.TabIndex = 1;
            this.tbNumeroArticulo.Text = "001";
            this.tbNumeroArticulo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbNumeroArticulo_KeyPress);
            // 
            // FormAnulacionArticulo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 115);
            this.Controls.Add(this.tbNumeroArticulo);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btAnula);
            this.Controls.Add(this.btOK);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "FormAnulacionArticulo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Anulacion Articulo";
            this.Load += new System.EventHandler(this.FormAnulacionArticulo_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btAnula;
        private System.Windows.Forms.Button btOK;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbNumeroArticulo;
    }
}