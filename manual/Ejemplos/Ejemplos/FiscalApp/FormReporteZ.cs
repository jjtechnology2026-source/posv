using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FiscalApp
{
    public partial class FormReporteZ : Form
    {
        public FormReporteZ()
        {
            InitializeComponent();
        }

        private void btAnula_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btOK_Click(object sender, EventArgs e)
        {
            string fecha, hora;
            fecha = tbDataHora.Value.ToString("ddMMyy");
            hora = tbDataHora.Value.ToString("hhmmss");

            int retorno = BemaFI32.Bematech_FI_ReduccionZ(fecha, hora);
            if (BemaFI32.AnalisaRetorno(retorno))
                this.Close();
        }

        private void FormReporteZ_Load(object sender, EventArgs e)
        {

        }
    }
}
