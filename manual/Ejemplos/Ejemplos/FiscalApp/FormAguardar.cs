using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;

namespace FiscalApp
{
    public partial class FormAguardar : Form
    {
        public FormAguardar()
        {
            InitializeComponent();
        }

        private void FormAguardar_Load(object sender, EventArgs e)
        {
            Waiting();
        }

        private void Waiting()
        {
            while (true)
            {
                Thread.Sleep(100);
                pbBarra.PerformStep();
            }
        }
    }
}
