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
    public partial class FormAbreComprobante : Form
    {
        TipoDocumento m_Tipo;

        public FormAbreComprobante(TipoDocumento tipo)
        {

            InitializeComponent();
            m_Tipo = tipo;

            switch (m_Tipo)
            {
                case TipoDocumento.BOLETA:
                    {
                        this.Text = "ABRE BOLETA DE VENTA";
                        break;
                    }
                case TipoDocumento.FACTTURA:
                    {
                        this.Text = "ABRE FACTURA";
                        break;
                    }               
                case TipoDocumento.NDEBITO:
                    {
                        this.Text = "ABRE NOTA DE DEBITO";
                        break;
                    }
            }
        }

        private void FormAbreComprobante_Load(object sender, EventArgs e)
        {

        }

        private void btAnula_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btOK_Click(object sender, EventArgs e)
        {
            int retorno = 0;
            string nombre = " ", ruc = " ", direccion = " ";

            if (tbNombre.Text.Length > 0) nombre = tbNombre.Text;
            if (tbRUC.Text.Length > 0 ) ruc = tbRUC.Text;
            if (tbDireccion.Text.Length > 0) direccion = tbDireccion.Text;


            switch (m_Tipo)
            {
                case TipoDocumento.FACTTURA:
                    {
                        if (tbDireccion.Text.Length > 0)
                            retorno = BemaFI32.Bematech_FI_AbreComprobanteDeVentaEx(ruc, nombre, direccion);
                        else
                            retorno = BemaFI32.Bematech_FI_AbreComprobanteDeVenta(ruc, nombre);
                        break;
                    }                        
                case TipoDocumento.NDEBITO:
                    {
                        retorno = BemaFI32.Bematech_FI_AbreNotaDeDebitoMFD(" ", nombre, ruc, direccion);
                        break;
                    }
            }

            

            if (BemaFI32.AnalisaRetorno(retorno))
                this.Close();
        }

        private void tbCambio_KeyPress(object sender, KeyPressEventArgs e)
        {
            Utils.FiltraValoresFinanceiros(sender, e);
        }

        private void tbNumero_KeyPress(object sender, KeyPressEventArgs e)
        {
            Utils.FiltraNumeros(sender, e);
        }
    }
}
