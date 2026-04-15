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
    public partial class FormAbreNotaCredito : Form
    {
        public FormAbreNotaCredito()
        {
            InitializeComponent();
        }

        private void btOK_Click(object sender, EventArgs e)
        {
            int retorno = 0;
            string nombre = " ", ruc = " ", direccion = " ", serial = " ", coo = " ", 
                   dia = " ", mes = " ", ano = " ", horas = " ", minutos = " ", segundos = " ";

            if (tbNombre.Text.Length > 0) nombre = tbNombre.Text;
            if (tbRUC.Text.Length > 0) ruc = tbRUC.Text;
            if (tbSerial.Text.Length > 0) serial = tbSerial.Text;
            if (tbCOO.Text.Length > 0) coo = tbCOO.Text;
            if (tbFechaHora.Text.Length > 0)
            {
                dia = tbFechaHora.Value.ToString("dd");
                mes = tbFechaHora.Value.ToString("MM");
                ano = tbFechaHora.Value.ToString("yy");
                horas = tbFechaHora.Value.ToString("hh");
                minutos = tbFechaHora.Value.ToString("mm");
                segundos = tbFechaHora.Value.ToString("ss");
            }


            retorno = BemaFI32.Bematech_FI_AbreNotaDeCredito(nombre, serial, ruc,  dia, mes, ano, horas, minutos, segundos, coo);
            
            if (BemaFI32.AnalisaRetorno(retorno))
                this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btAnula_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

