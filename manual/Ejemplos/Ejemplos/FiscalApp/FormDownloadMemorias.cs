using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FiscalApp
{
    public partial class FormDownloadMemorias : Form
    {
        public FormDownloadMemorias()
        {
            InitializeComponent();
        }

        private void btBuscar_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            if( !rbMF.Checked )
                saveFileDialog1.Filter = "Memoria de Rollo Auditoria|*.MRA";
            else
                saveFileDialog1.Filter = "Memoria Fiscal|*.MF";
            saveFileDialog1.ShowDialog();

            if (saveFileDialog1.FileName != "")
            {
                tbArchivo.Text = saveFileDialog1.FileName;
            }
        }

        private void btObtener_Click(object sender, EventArgs e)
        {
            int ret = 0;
            if (rbMA.Checked)
            {
                string data1 = "", data2 = "";
                data1 = tmFecha1.Value.ToShortDateString();
                data2 = tmFecha2.Value.ToShortDateString();
                ret = BemaMFD2PY.BemaDownloadMFD(Configuracion.Puerto, tbArchivo.Text, "1", data1, data2, "1");
            }
            else if (rbMA_Logic.Checked)
            {
                ret = BemaMFD2PY.BemaDownloadMFD(Configuracion.Puerto, tbArchivo.Text, "0", "", "", "");
            }
            else if (rbMA_Fisic.Checked)
            {
                ret = BemaMFD2PY.BemaDownloadMFD(Configuracion.Puerto, tbArchivo.Text, "F", "", "", "");
            }
            else
            {
                ret = BemaMFD2PY.BemaDownloadMF(Configuracion.Puerto, tbArchivo.Text);
            }
            if (ret == 0)
            {
                MessageBox.Show("Download completado!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error en el download!\nRet: " + ret, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormDownloadMemorias_Load(object sender, EventArgs e)
        {
            rbMA.Checked = true;
        }

        private void ChangeMemoria(object sender, EventArgs e)
        {
            if (rbMA.Checked)
            {
                tmFecha1.Enabled = true;
                tmFecha2.Enabled = true;
            }
            else
            {
                tmFecha1.Enabled = false;
                tmFecha2.Enabled = false;
            }
        }
    }
}
