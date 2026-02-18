using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Login
{
    public partial class Empleados : Form
    {
        public Empleados()
        {
            InitializeComponent();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            frmLogin lo = new frmLogin();
            this.Hide();
            lo.Show();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            MenuGerente me = new MenuGerente();
            Hide();
            me.Show();
        }
    }
}
