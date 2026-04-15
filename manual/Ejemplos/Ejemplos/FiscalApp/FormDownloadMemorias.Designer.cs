namespace FiscalApp
{
    partial class FormDownloadMemorias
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
            this.btSalir = new System.Windows.Forms.Button();
            this.btObtener = new System.Windows.Forms.Button();
            this.btBuscar = new System.Windows.Forms.Button();
            this.tbArchivo = new System.Windows.Forms.TextBox();
            this.tmFecha2 = new System.Windows.Forms.DateTimePicker();
            this.tmFecha1 = new System.Windows.Forms.DateTimePicker();
            this.lbSalida = new System.Windows.Forms.Label();
            this.lbFecha2 = new System.Windows.Forms.Label();
            this.lbFecha1 = new System.Windows.Forms.Label();
            this.gbInformeTipo = new System.Windows.Forms.GroupBox();
            this.rbMA = new System.Windows.Forms.RadioButton();
            this.rbMF = new System.Windows.Forms.RadioButton();
            this.rbMA_Logic = new System.Windows.Forms.RadioButton();
            this.rbMA_Fisic = new System.Windows.Forms.RadioButton();
            this.gbInformeTipo.SuspendLayout();
            this.SuspendLayout();
            // 
            // btSalir
            // 
            this.btSalir.Location = new System.Drawing.Point(345, 207);
            this.btSalir.Name = "btSalir";
            this.btSalir.Size = new System.Drawing.Size(75, 23);
            this.btSalir.TabIndex = 19;
            this.btSalir.Text = "Salir";
            this.btSalir.UseVisualStyleBackColor = true;
            this.btSalir.Click += new System.EventHandler(this.btSalir_Click);
            // 
            // btObtener
            // 
            this.btObtener.Location = new System.Drawing.Point(237, 207);
            this.btObtener.Name = "btObtener";
            this.btObtener.Size = new System.Drawing.Size(75, 23);
            this.btObtener.TabIndex = 18;
            this.btObtener.Text = "Download";
            this.btObtener.UseVisualStyleBackColor = true;
            this.btObtener.Click += new System.EventHandler(this.btObtener_Click);
            // 
            // btBuscar
            // 
            this.btBuscar.Location = new System.Drawing.Point(654, 168);
            this.btBuscar.Name = "btBuscar";
            this.btBuscar.Size = new System.Drawing.Size(29, 21);
            this.btBuscar.TabIndex = 17;
            this.btBuscar.Text = "...";
            this.btBuscar.UseVisualStyleBackColor = true;
            this.btBuscar.Click += new System.EventHandler(this.btBuscar_Click);
            // 
            // tbArchivo
            // 
            this.tbArchivo.Location = new System.Drawing.Point(89, 169);
            this.tbArchivo.Name = "tbArchivo";
            this.tbArchivo.Size = new System.Drawing.Size(559, 20);
            this.tbArchivo.TabIndex = 16;
            // 
            // tmFecha2
            // 
            this.tmFecha2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.tmFecha2.Location = new System.Drawing.Point(319, 53);
            this.tmFecha2.Name = "tmFecha2";
            this.tmFecha2.Size = new System.Drawing.Size(101, 20);
            this.tmFecha2.TabIndex = 15;
            // 
            // tmFecha1
            // 
            this.tmFecha1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.tmFecha1.Location = new System.Drawing.Point(319, 27);
            this.tmFecha1.Name = "tmFecha1";
            this.tmFecha1.Size = new System.Drawing.Size(101, 20);
            this.tmFecha1.TabIndex = 14;
            // 
            // lbSalida
            // 
            this.lbSalida.AutoSize = true;
            this.lbSalida.Location = new System.Drawing.Point(5, 173);
            this.lbSalida.Name = "lbSalida";
            this.lbSalida.Size = new System.Drawing.Size(78, 13);
            this.lbSalida.TabIndex = 13;
            this.lbSalida.Text = "Archivo Salida:";
            // 
            // lbFecha2
            // 
            this.lbFecha2.AutoSize = true;
            this.lbFecha2.Location = new System.Drawing.Point(241, 59);
            this.lbFecha2.Name = "lbFecha2";
            this.lbFecha2.Size = new System.Drawing.Size(71, 13);
            this.lbFecha2.TabIndex = 12;
            this.lbFecha2.Text = "Fecha Hasta:";
            // 
            // lbFecha1
            // 
            this.lbFecha1.AutoSize = true;
            this.lbFecha1.Location = new System.Drawing.Point(238, 33);
            this.lbFecha1.Name = "lbFecha1";
            this.lbFecha1.Size = new System.Drawing.Size(74, 13);
            this.lbFecha1.TabIndex = 11;
            this.lbFecha1.Text = "Fecha Desde:";
            // 
            // gbInformeTipo
            // 
            this.gbInformeTipo.Controls.Add(this.rbMA_Fisic);
            this.gbInformeTipo.Controls.Add(this.rbMA_Logic);
            this.gbInformeTipo.Controls.Add(this.rbMA);
            this.gbInformeTipo.Controls.Add(this.rbMF);
            this.gbInformeTipo.Location = new System.Drawing.Point(12, 12);
            this.gbInformeTipo.Name = "gbInformeTipo";
            this.gbInformeTipo.Size = new System.Drawing.Size(199, 115);
            this.gbInformeTipo.TabIndex = 10;
            this.gbInformeTipo.TabStop = false;
            this.gbInformeTipo.Text = "Memoria";
            // 
            // rbMA
            // 
            this.rbMA.AutoSize = true;
            this.rbMA.Location = new System.Drawing.Point(21, 44);
            this.rbMA.Name = "rbMA";
            this.rbMA.Size = new System.Drawing.Size(148, 17);
            this.rbMA.TabIndex = 1;
            this.rbMA.TabStop = true;
            this.rbMA.Text = "Memoria Auditoria (Fecha)";
            this.rbMA.UseVisualStyleBackColor = true;
            // 
            // rbMF
            // 
            this.rbMF.AutoSize = true;
            this.rbMF.Location = new System.Drawing.Point(21, 21);
            this.rbMF.Name = "rbMF";
            this.rbMF.Size = new System.Drawing.Size(95, 17);
            this.rbMF.TabIndex = 0;
            this.rbMF.TabStop = true;
            this.rbMF.Text = "Memoria Fiscal";
            this.rbMF.UseVisualStyleBackColor = true;
            this.rbMF.CheckedChanged += new System.EventHandler(this.ChangeMemoria);
            // 
            // rbMA_Logic
            // 
            this.rbMA_Logic.AutoSize = true;
            this.rbMA_Logic.Location = new System.Drawing.Point(21, 67);
            this.rbMA_Logic.Name = "rbMA_Logic";
            this.rbMA_Logic.Size = new System.Drawing.Size(150, 17);
            this.rbMA_Logic.TabIndex = 2;
            this.rbMA_Logic.TabStop = true;
            this.rbMA_Logic.Text = "Memoria Auditoria (Logico)";
            this.rbMA_Logic.UseVisualStyleBackColor = true;
            this.rbMA_Logic.CheckedChanged += new System.EventHandler(this.ChangeMemoria);
            // 
            // rbMA_Fisic
            // 
            this.rbMA_Fisic.AutoSize = true;
            this.rbMA_Fisic.Location = new System.Drawing.Point(21, 90);
            this.rbMA_Fisic.Name = "rbMA_Fisic";
            this.rbMA_Fisic.Size = new System.Drawing.Size(145, 17);
            this.rbMA_Fisic.TabIndex = 3;
            this.rbMA_Fisic.TabStop = true;
            this.rbMA_Fisic.Text = "Memoria Auditoria (Fisico)";
            this.rbMA_Fisic.UseVisualStyleBackColor = true;
            this.rbMA_Fisic.CheckedChanged += new System.EventHandler(this.ChangeMemoria);
            // 
            // FormDownloadMemorias
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(698, 239);
            this.Controls.Add(this.btSalir);
            this.Controls.Add(this.btObtener);
            this.Controls.Add(this.btBuscar);
            this.Controls.Add(this.tbArchivo);
            this.Controls.Add(this.tmFecha2);
            this.Controls.Add(this.tmFecha1);
            this.Controls.Add(this.lbSalida);
            this.Controls.Add(this.lbFecha2);
            this.Controls.Add(this.lbFecha1);
            this.Controls.Add(this.gbInformeTipo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.ImeMode = System.Windows.Forms.ImeMode.Off;
            this.Name = "FormDownloadMemorias";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormDownloadMemorias";
            this.Load += new System.EventHandler(this.FormDownloadMemorias_Load);
            this.gbInformeTipo.ResumeLayout(false);
            this.gbInformeTipo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btSalir;
        private System.Windows.Forms.Button btObtener;
        private System.Windows.Forms.Button btBuscar;
        private System.Windows.Forms.TextBox tbArchivo;
        private System.Windows.Forms.DateTimePicker tmFecha2;
        private System.Windows.Forms.DateTimePicker tmFecha1;
        private System.Windows.Forms.Label lbSalida;
        private System.Windows.Forms.Label lbFecha2;
        private System.Windows.Forms.Label lbFecha1;
        private System.Windows.Forms.GroupBox gbInformeTipo;
        private System.Windows.Forms.RadioButton rbMA;
        private System.Windows.Forms.RadioButton rbMF;
        private System.Windows.Forms.RadioButton rbMA_Fisic;
        private System.Windows.Forms.RadioButton rbMA_Logic;
    }
}