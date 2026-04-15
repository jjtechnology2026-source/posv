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
    public partial class FormVentaArticulo : Form
    {
        public FormVentaArticulo()
        {
            InitializeComponent();
        }

        private void btAnula_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btOK_Click(object sender, EventArgs e)
        {
            int retorno = 0;
            string tipo_desc = " ";

            if (rbValor.Checked)
            {
                tipo_desc = "$";
            }
            else
            {
                tipo_desc = "%";
            }

            retorno = BemaFI32.Bematech_FI_VendeArticulo(tbCodigo.Text, tbDescripcion.Text, tbAlicuota.Text, tbTipoCantidad.Text,
                                                         tbCantidad.Text, Convert.ToInt32(tbCasasDecimales.Text), tbValor.Text, tipo_desc, tbValorDesc.Text);

            if (BemaFI32.AnalisaRetorno(retorno))
                this.Close();
        }

        private void tbPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {
            Utils.FiltraValoresFinanceiros(sender, e);
        }
       
        private void tbDescuento_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
