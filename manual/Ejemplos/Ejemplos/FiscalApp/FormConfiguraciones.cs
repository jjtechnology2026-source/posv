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
    public partial class FormConfiguraciones : Form
    {
        public FormConfiguraciones()
        {
            InitializeComponent();
        }

        private void btSalir_Click(object sender, EventArgs e)
        {
            Configuracion.Puerto = cbPuerto.SelectedItem.ToString();
            Configuracion.Marca = tbMarca.Text;
            Configuracion.Modelo = tbModelo.Text;
            Configuracion.SaveToFile();
            
            this.Close();
        }

        private void FormConfiguraciones_Load(object sender, EventArgs e)
        {
            Configuracion.LoadFromFile();

            for (int i = 0; i < cbPuerto.Items.Count; i++ )
            {
                if (cbPuerto.Items[i].ToString() == Configuracion.Puerto)
                {
                    cbPuerto.SelectedIndex = i;
                }
            }
            tbMarca.Text = Configuracion.Marca;
            tbModelo.Text = Configuracion.Modelo;
        }
    }
}
