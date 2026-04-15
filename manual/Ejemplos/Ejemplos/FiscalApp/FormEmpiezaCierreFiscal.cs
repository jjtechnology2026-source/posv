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
    public partial class FormEmpiezaCierreFiscal : Form
    {
        public FormEmpiezaCierreFiscal()
        {
            InitializeComponent();
        }

        private void btAnula_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btOK_Click(object sender, EventArgs e)
        {
            string opcion, tipo_valor, valor = "0,00";
            if (rbCargo.Checked)
            {
                opcion = "A";
            }
            else
            {
                opcion = "D";
            }
            if (rbValor.Checked)
            {
                tipo_valor = "$";
            }
            else
            {
                tipo_valor = "%";
            }
            if (tbValor.Text.Length > 0)
                valor = tbValor.Text;

            int retorno = BemaFI32.Bematech_FI_IniciaCierreCupon(opcion, tipo_valor, valor);
            if( BemaFI32.AnalisaRetorno(retorno) )
                this.Close();
        }

        private void FormEmpiezaCierreFiscal_Load(object sender, EventArgs e)
        {
            rbCargo.Checked = true;
            rbValor.Checked = true;
        }

        private void tbValor_KeyPress(object sender, KeyPressEventArgs e)
        {
            Utils.FiltraValoresFinanceiros(sender, e);
        }
    }
}
