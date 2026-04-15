namespace FiscalApp
{
    partial class FormVentaArticulo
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
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tbCantidad = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbTipoCantidad = new System.Windows.Forms.TextBox();
            this.tbValorDesc = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.tbCodigo = new System.Windows.Forms.TextBox();
            this.tbDescripcion = new System.Windows.Forms.TextBox();
            this.btAnula = new System.Windows.Forms.Button();
            this.btOK = new System.Windows.Forms.Button();
            this.tbAlicuota = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.tbCasasDecimales = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rbPercentual = new System.Windows.Forms.RadioButton();
            this.rbValor = new System.Windows.Forms.RadioButton();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(55, 134);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 13);
            this.label5.TabIndex = 21;
            this.label5.Text = "Alicuota:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(22, 246);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 13);
            this.label1.TabIndex = 19;
            this.label1.Text = "Precio Unitario:";
            // 
            // tbValor
            // 
            this.tbValor.Location = new System.Drawing.Point(113, 240);
            this.tbValor.MaxLength = 11;
            this.tbValor.Name = "tbValor";
            this.tbValor.Size = new System.Drawing.Size(92, 20);
            this.tbValor.TabIndex = 4;
            this.tbValor.Text = "120";
            this.tbValor.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbPrecio_KeyPress);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(40, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 13);
            this.label2.TabIndex = 23;
            this.label2.Text = "Descripcion:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(49, 187);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 13);
            this.label3.TabIndex = 25;
            this.label3.Text = "Cantidád:";
            // 
            // tbCantidad
            // 
            this.tbCantidad.Location = new System.Drawing.Point(113, 187);
            this.tbCantidad.MaxLength = 7;
            this.tbCantidad.Name = "tbCantidad";
            this.tbCantidad.Size = new System.Drawing.Size(92, 20);
            this.tbCantidad.TabIndex = 5;
            this.tbCantidad.Text = "2";
            this.tbCantidad.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbPrecio_KeyPress);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(22, 164);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 13);
            this.label4.TabIndex = 27;
            this.label4.Text = "Unidád Medida:";
            // 
            // tbTipoCantidad
            // 
            this.tbTipoCantidad.Location = new System.Drawing.Point(113, 161);
            this.tbTipoCantidad.MaxLength = 2;
            this.tbTipoCantidad.Name = "tbTipoCantidad";
            this.tbTipoCantidad.Size = new System.Drawing.Size(34, 20);
            this.tbTipoCantidad.TabIndex = 6;
            this.tbTipoCantidad.Text = "I";
            // 
            // tbValorDesc
            // 
            this.tbValorDesc.Location = new System.Drawing.Point(180, 40);
            this.tbValorDesc.MaxLength = 10;
            this.tbValorDesc.Name = "tbValorDesc";
            this.tbValorDesc.Size = new System.Drawing.Size(70, 20);
            this.tbValorDesc.TabIndex = 8;
            this.tbValorDesc.Text = "0000";
            this.tbValorDesc.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbPrecio_KeyPress);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(64, 15);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(43, 13);
            this.label8.TabIndex = 33;
            this.label8.Text = "Código:";
            // 
            // tbCodigo
            // 
            this.tbCodigo.Location = new System.Drawing.Point(113, 12);
            this.tbCodigo.MaxLength = 13;
            this.tbCodigo.Name = "tbCodigo";
            this.tbCodigo.Size = new System.Drawing.Size(126, 20);
            this.tbCodigo.TabIndex = 1;
            this.tbCodigo.Text = "1234567890123";
            // 
            // tbDescripcion
            // 
            this.tbDescripcion.Location = new System.Drawing.Point(113, 39);
            this.tbDescripcion.MaxLength = 29;
            this.tbDescripcion.Multiline = true;
            this.tbDescripcion.Name = "tbDescripcion";
            this.tbDescripcion.Size = new System.Drawing.Size(349, 90);
            this.tbDescripcion.TabIndex = 2;
            this.tbDescripcion.Text = "Caneta";
            // 
            // btAnula
            // 
            this.btAnula.Location = new System.Drawing.Point(248, 375);
            this.btAnula.Name = "btAnula";
            this.btAnula.Size = new System.Drawing.Size(75, 23);
            this.btAnula.TabIndex = 35;
            this.btAnula.Text = "Retorna";
            this.btAnula.UseVisualStyleBackColor = true;
            this.btAnula.Click += new System.EventHandler(this.btAnula_Click);
            // 
            // btOK
            // 
            this.btOK.Location = new System.Drawing.Point(146, 375);
            this.btOK.Name = "btOK";
            this.btOK.Size = new System.Drawing.Size(75, 23);
            this.btOK.TabIndex = 34;
            this.btOK.Text = "Venta";
            this.btOK.UseVisualStyleBackColor = true;
            this.btOK.Click += new System.EventHandler(this.btOK_Click);
            // 
            // tbAlicuota
            // 
            this.tbAlicuota.Location = new System.Drawing.Point(113, 135);
            this.tbAlicuota.MaxLength = 11;
            this.tbAlicuota.Name = "tbAlicuota";
            this.tbAlicuota.Size = new System.Drawing.Size(92, 20);
            this.tbAlicuota.TabIndex = 41;
            this.tbAlicuota.Text = "1200";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(10, 217);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(91, 13);
            this.label13.TabIndex = 43;
            this.label13.Text = "Casas Decimales:";
            // 
            // tbCasasDecimales
            // 
            this.tbCasasDecimales.Location = new System.Drawing.Point(113, 213);
            this.tbCasasDecimales.MaxLength = 1;
            this.tbCasasDecimales.Name = "tbCasasDecimales";
            this.tbCasasDecimales.Size = new System.Drawing.Size(92, 20);
            this.tbCasasDecimales.TabIndex = 42;
            this.tbCasasDecimales.Text = "2";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.rbPercentual);
            this.groupBox2.Controls.Add(this.rbValor);
            this.groupBox2.Controls.Add(this.tbValorDesc);
            this.groupBox2.Location = new System.Drawing.Point(25, 281);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(298, 75);
            this.groupBox2.TabIndex = 45;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Tipo Descuento";
            // 
            // rbPercentual
            // 
            this.rbPercentual.AutoSize = true;
            this.rbPercentual.Location = new System.Drawing.Point(42, 43);
            this.rbPercentual.Name = "rbPercentual";
            this.rbPercentual.Size = new System.Drawing.Size(76, 17);
            this.rbPercentual.TabIndex = 3;
            this.rbPercentual.TabStop = true;
            this.rbPercentual.Text = "Percentual";
            this.rbPercentual.UseVisualStyleBackColor = true;
            // 
            // rbValor
            // 
            this.rbValor.AutoSize = true;
            this.rbValor.Checked = true;
            this.rbValor.Location = new System.Drawing.Point(42, 20);
            this.rbValor.Name = "rbValor";
            this.rbValor.Size = new System.Drawing.Size(49, 17);
            this.rbValor.TabIndex = 2;
            this.rbValor.TabStop = true;
            this.rbValor.Text = "Valor";
            this.rbValor.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(177, 24);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(89, 13);
            this.label7.TabIndex = 32;
            this.label7.Text = "Valor Descuento:";
            // 
            // FormVentaArticulo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 422);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.tbCasasDecimales);
            this.Controls.Add(this.tbAlicuota);
            this.Controls.Add(this.btAnula);
            this.Controls.Add(this.btOK);
            this.Controls.Add(this.tbDescripcion);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.tbCodigo);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tbTipoCantidad);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tbCantidad);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbValor);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "FormVentaArticulo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Venta de Articulos";
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbValor;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbCantidad;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbTipoCantidad;
        private System.Windows.Forms.TextBox tbValorDesc;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox tbCodigo;
        private System.Windows.Forms.TextBox tbDescripcion;
        private System.Windows.Forms.Button btAnula;
        private System.Windows.Forms.Button btOK;
        private System.Windows.Forms.TextBox tbAlicuota;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox tbCasasDecimales;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rbPercentual;
        private System.Windows.Forms.RadioButton rbValor;
        private System.Windows.Forms.Label label7;
    }
}