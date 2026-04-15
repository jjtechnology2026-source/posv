using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace FiscalApp
{
    public partial class FormEfectuaFormaPago : Form
    {
        public FormEfectuaFormaPago()
        {
            InitializeComponent();
        }

        private void btAnula_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btOK_Click(object sender, EventArgs e)
        {
            int retorno;
            if (tbDescripcion.Text.Length > 0)
                retorno = BemaFI32.Bematech_FI_EfectuaFormaPagoDescripcionForma(cbForma.Text, tbValor.Text, tbDescripcion.Text);
            else                  
                retorno = BemaFI32.Bematech_FI_EfectuaFormaPago(cbForma.Text, tbValor.Text);
            if (BemaFI32.AnalisaRetorno(retorno))
                this.Close();
        }

        private void tbValor_KeyPress(object sender, KeyPressEventArgs e)
        {
            Utils.FiltraNumeros(sender, e);
        }

        private void tbCuotas_KeyPress(object sender, KeyPressEventArgs e)
        {
            Utils.FiltraNumeros(sender, e);
        }

        private void FormEfectuaFormaPago_Load(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
