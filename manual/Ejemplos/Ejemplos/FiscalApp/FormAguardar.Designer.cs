namespace FiscalApp
{
    partial class FormAguardar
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
            this.pbBarra = new System.Windows.Forms.ProgressBar();
            this.SuspendLayout();
            // 
            // pbBarra
            // 
            this.pbBarra.Location = new System.Drawing.Point(12, 24);
            this.pbBarra.Name = "pbBarra";
            this.pbBarra.Size = new System.Drawing.Size(274, 23);
            this.pbBarra.TabIndex = 0;
            // 
            // FormAguardar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(298, 69);
            this.Controls.Add(this.pbBarra);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormAguardar";
            this.Text = "FormAguardar";
            this.Load += new System.EventHandler(this.FormAguardar_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ProgressBar pbBarra;
    }
}