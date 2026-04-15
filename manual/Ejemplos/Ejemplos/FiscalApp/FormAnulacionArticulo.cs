using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FiscalApp
{
    public partial class FormAnulacionArticulo : Form
    {
        public FormAnulacionArticulo()
        {
            InitializeComponent();
        }

        private void FormAnulacionArticulo_Load(object sender, EventArgs e)
        {

        }

        private void btAnula_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btOK_Click(object sender, EventArgs e)
        {
            int retorno = BemaFI32.Bematech_FI_AnulaArticuloGenerico(tbNumeroArticulo.Text);
            if (BemaFI32.AnalisaRetorno(retorno))
                this.Close();
        }

        private void tbNumeroArticulo_KeyPress(object sender, KeyPressEventArgs e)
        {
            Utils.FiltraNumeros(sender, e);
        }
    }
}
