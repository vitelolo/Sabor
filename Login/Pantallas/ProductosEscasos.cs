using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data.Sql;
using Sabor;

namespace Login
{
    public partial class ProductosEscasos : Form
    {
        public ProductosEscasos()
        {
            InitializeComponent();
          
            c.ProductosEscasos(dgv);
        }

        Conexion c = new Conexion();

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            MenuGerente MG = new MenuGerente();
            this.Hide();
            MG.Show();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            frmLogin l = new frmLogin();
            l.Show();
            this.Hide();
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Imprimiendo... ");
        }
    }
}
