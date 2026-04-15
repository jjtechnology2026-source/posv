using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FiscalApp
{
    public partial class FormReporteMF : Form
    {
        public FormReporteMF()
        {
            InitializeComponent();
        }

        private void ChangeTipoParametro(object sender, EventArgs e)
        {
            if (rbRZ.Checked)
            {
                tbRZ1.Enabled = true;
                tbRZ2.Enabled = true;
                tbFecha1.Enabled = false;
                tbFecha2.Enabled = false;
            }
            else
            {
                tbRZ1.Enabled = false;
                tbRZ2.Enabled = false;
                tbFecha1.Enabled = true;
                tbFecha2.Enabled = true;
            }
        }

        private void FiltroNumero(object sender, KeyPressEventArgs e)
        {
            Utils.FiltraNumeros(sender, e);
        }

        private void btAnula_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btOK_Click(object sender, EventArgs e)
        {
            string tipo = "C";
            int retorno;
            if (rbSimplificado.Checked)
            {
                tipo = "S";
            }

            if (rbRZ.Checked)
            {
                retorno = BemaFI32.Bematech_FI_LecturaMemoriaFiscalInforme(tbRZ1.Text, tbRZ2.Text, tipo);
            }
            else
            {
                string fecha1, fecha2;
                fecha1 = tbFecha1.Value.ToString("ddMMyy");
                fecha2 = tbFecha2.Value.ToString("ddMMyy");

                retorno = BemaFI32.Bematech_FI_LecturaMemoriaFiscalFecha(fecha1, fecha2, tipo);
            }
            if (BemaFI32.AnalisaRetorno(retorno))
            {
                this.Close();
            }

        }

        private void FormReporteMF_Load(object sender, EventArgs e)
        {
            rbRZ.Checked = true;
            rbCompleto.Checked = true;
        }
    }
}
