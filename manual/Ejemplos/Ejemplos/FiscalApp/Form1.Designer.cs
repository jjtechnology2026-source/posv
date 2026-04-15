namespace FiscalApp
{
    partial class FormAbreNotaDedito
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
            this.tbDireccion = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.gbCliente.SuspendLayout();
            this.SuspendLayout();
            // 
            // btAnula
            // 
            this.btAnula.Location = new System.Drawing.Point(263, 144);
            this.btAnula.Name = "btAnula";
            this.btAnula.Size = new System.Drawing.Size(73, 23);
            this.btAnula.TabIndex = 18;
            this.btAnula.Text = "Anula";
            this.btAnula.UseVisualStyleBackColor = true;
            // 
            // btOK
            // 
            this.btOK.Location = new System.Drawing.Point(182, 144);
            this.btOK.Name = "btOK";
            this.btOK.Size = new System.Drawing.Size(73, 23);
            this.btOK.TabIndex = 17;
            this.btOK.Text = "OK";
            this.btOK.UseVisualStyleBackColor = true;
            // 
            // gbCliente
            // 
            this.gbCliente.Controls.Add(this.label1);
            this.gbCliente.Controls.Add(this.tbNombre);
            this.gbCliente.Controls.Add(this.tbRUC);
            this.gbCliente.Controls.Add(this.label2);
            this.gbCliente.Controls.Add(this.tbDireccion);
            this.gbCliente.Controls.Add(this.label4);
            this.gbCliente.Location = new System.Drawing.Point(15, 12);
            this.gbCliente.Name = "gbCliente";
            this.gbCliente.Size = new System.Drawing.Size(487, 124);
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
            this.tbNombre.MaxLength = 151;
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
            this.label2.Size = new System.Drawing.Size(33, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "RUC:";
            // 
            // tbDireccion
            // 
            this.tbDireccion.Location = new System.Drawing.Point(104, 88);
            this.tbDireccion.MaxLength = 133;
            this.tbDireccion.Name = "tbDireccion";
            this.tbDireccion.Size = new System.Drawing.Size(345, 20);
            this.tbDireccion.TabIndex = 3;
            this.tbDireccion.Text = "Av. Aviadores del Chaco, 436";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(43, 88);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Dirección:";
            // 
            // FormAbreNotaDedito
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(522, 181);
            this.Controls.Add(this.btAnula);
            this.Controls.Add(this.btOK);
            this.Controls.Add(this.gbCliente);
            this.Name = "FormAbreNotaDedito";
            this.Text = "Form1";
            this.gbCliente.ResumeLayout(false);
            this.gbCliente.PerformLayout();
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
        private System.Windows.Forms.TextBox tbDireccion;
        private System.Windows.Forms.Label label4;

    }
}