using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace FiscalApp
{
    public partial class FormGenerarBD : Form
    {
        public FormGenerarBD()
        {
            InitializeComponent();
            textBox1.Enabled = true;
        }

        public FormGenerarBD(string archivo_download)
        {
            InitializeComponent();
            textBox1.Text = archivo_download;
            textBox1.Enabled = false;
        }

        private void btBuscar_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "Archivo SQlite|*.sqlite";
            saveFileDialog1.ShowDialog();

            if (saveFileDialog1.FileName != "")
            {
                tbArchivo.Text = saveFileDialog1.FileName;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "Archivo MA|*.mra";
            openFileDialog1.ShowDialog();

            if (openFileDialog1.FileName != "")
            {
                textBox1.Text = openFileDialog1.FileName;
            }
        }

        private void btSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btObtener_Click(object sender, EventArgs e)
        {
            if (tbArchivo.Text.Length > 0 && textBox1.Text.Length > 0)
            {
                if (BemaMFD2PY.BemaGeneraBDTotal(textBox1.Text, tbArchivo.Text) == 0)
                {
                    MessageBox.Show("Base de Datos generada!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if( File.Exists("sqlitestudio.exe") )
                        System.Diagnostics.Process.Start("sqlitestudio.exe", tbArchivo.Text);
                    return;
                }
            }
            MessageBox.Show("Error en la generación de la Base de Datos!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void FormGenerarBD_Load(object sender, EventArgs e)
        {
            button1_Click(sender, e);
        }
    }
}
