using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Configuration;

namespace FiscalApp
{
    public partial class FormLeermemorias : Form
    {
        string m_ArchivoBinario = "";
        public FormLeermemorias(int memoria, string archivo_binario)
        {
            InitializeComponent();
            if (memoria == 1)
            {
                rbMF.Checked = true;
                rbMF.Enabled = true;
                rbMA.Checked = false;
                rbMA.Enabled = false;
            }
            else
            {
                rbMF.Checked = false;
                rbMF.Enabled = false;
                rbMA.Checked = true;
                rbMA.Enabled = true;
            }
            m_ArchivoBinario = archivo_binario;
        }

        private void FormLeermemorias_Load(object sender, EventArgs e)
        {

        }

        private void btBuscar_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "Archivo Texto|*.txt";
            saveFileDialog1.ShowDialog();

            if (saveFileDialog1.FileName != "")
            {
               tbArchivo.Text = saveFileDialog1.FileName;
            }
        }

        private void btSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btObtener_Click(object sender, EventArgs e)
        {
            try
            {
                if (tbArchivo.Text.Length > 0)
                {
                    int ret = 0;
                    string fechaDesde, fechaHasta;
                    string marca = ConfigurationManager.AppSettings["Marca"];
                    string modelo = ConfigurationManager.AppSettings["Modelo"];
                    fechaDesde = tmFecha1.Value.ToString("dd/MM/yyyy");
                    fechaHasta = tmFecha2.Value.ToString("dd/MM/yyyy");

                    if (rbMF.Checked)
                    {
                        ret = BemaMFD2PY.leerMemoriaFiscalArchivo(marca, modelo, fechaDesde, fechaHasta, tbArchivo.Text, m_ArchivoBinario);
                    }
                    else
                    {
                        ret = BemaMFD2PY.leerMemoriaAuditoriaArchivo(marca, modelo, fechaDesde, fechaHasta, tbArchivo.Text, m_ArchivoBinario);
                    }

                    if (ret == 1)
                    {
                        System.Diagnostics.Process.Start("notepad.exe", tbArchivo.Text);
                    }
                    else
                    {
                        MessageBox.Show("Error en la generación del reporte\nRet: " + ret, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tbArchivo_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbSalida_Click(object sender, EventArgs e)
        {

        }
    }
}
