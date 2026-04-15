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
    public partial class FormTerminaCierreFiscal : Form
    {
        public FormTerminaCierreFiscal()
        {
            InitializeComponent();
        }

        private void btOK_Click(object sender, EventArgs e)
        {
            int retorno = BemaFI32.Bematech_FI_FinalizarCierreCupon(tbMensajePromocional.Text);
            if (BemaFI32.AnalisaRetorno(retorno))
                this.Close();
        }

        private void btAnula_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       
       
    }
}
