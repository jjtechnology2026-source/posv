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
    public partial class FormTestesDLL : Form
    {
        public FormTestesDLL()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            /*
            int retorno = 0;
            retorno = BemaFI32.Bematech_FI_ActivaDesactivaRetornoExtendido(1);
            BemaFI32.AnalisaRetorno(retorno);
            retorno = BemaFI32.Bematech_FI_AbreFactura("Nombre", "123456", "8", "ccc", "US", 2, "dolar", "0,000");
            BemaFI32.AnalisaRetorno(retorno);
            retorno = BemaFI32.Bematech_FI_VentaArticulo("II", "2000,000", "2,000", "5", "0", "UN", "123456", "Yerba");
            BemaFI32.AnalisaRetorno(retorno);
            retorno = BemaFI32.Bematech_FI_EmpiezaCierreComprobanteFiscal("D", "$", "0", "5");
            BemaFI32.AnalisaRetorno(retorno);
            retorno = BemaFI32.Bematech_FI_EfetuaFormaPago("01", "4000,00", "01", null);
            BemaFI32.AnalisaRetorno(retorno);
            retorno = BemaFI32.Bematech_FI_TerminaCierreComprobanteFiscal(1, "");
            BemaFI32.AnalisaRetorno(retorno);
                //BemaFI32.Bematech_FI_AnulacionComprobanteFiscal();
             */
            //int ret = BemaMFD2PY.BemaRelatorioMFRtf("c:\\testes\\memoriafiscal.mf", "c:\\testes\\reportmf.rtf", "D", "01/12/2001", "310113");
            //int ret = BemaMFD2PY.BemaImprimeFitaDetalhe("USB", "2", "30/01/2013", "31/01/2013", "");
            //int ret = BemaMFD2PY.BemaImprimeFitaDetalhe("USB", "1", "1", "5", "1");
            int ret = BemaMFD2PY.verificarConexion("BEMATECH", "001", "USB");
            ret = BemaMFD2PY.leerMemoriaFiscalArchivo("BEMATECH", "001", "01-01-2000", "31-12-2015", "c:\\xuxu", "c:\\testes\\memoriafiscal.mf");
            MessageBox.Show("Retorno: "+ret.ToString());
        }
    }
}
