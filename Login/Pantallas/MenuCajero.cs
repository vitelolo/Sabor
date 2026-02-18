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
    public partial class MenuCajero : Form
    {
        public MenuCajero()
        {
            InitializeComponent();
            Conexion c = new Conexion();
            if (c.EstadoArqueoPendiente() == 1)
            {
                btnArqueoCaja.Enabled = true;
            }
            else
            {
                btnArqueoCaja.Enabled = false;
            }          
        }

       
     
        private void btnCerrarSesionCajero_Click(object sender, EventArgs e)
        {
            frmLogin l = new frmLogin();
            l.Show();
            this.Close();
        }

        private void btnCerrarSesionGerente_Click(object sender, EventArgs e)
        {
            frmLogin l = new frmLogin();
            l.Show();
            this.Close();

        }

        private void btnNuevaOrden_Click(object sender, EventArgs e)
        {
            Facturas f = new Facturas();
            this.Hide();
            f.Show();
        }

        private void btnArqueoCaja_Click(object sender, EventArgs e)
        {
            ArqueoPendiente nuevo = new ArqueoPendiente();
            nuevo.Show();
            this.Hide();
        }
    }
}
