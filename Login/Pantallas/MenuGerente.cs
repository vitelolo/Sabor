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
    public partial class MenuGerente : Form
    {
        public MenuGerente()
        {
            InitializeComponent();
            Conexion c = new Conexion();
            c.CantidadFilas(txtRows);
            if (int.Parse(txtRows.Text) == 0)
            {

            }
            else
            {
                gbNotificacionProductos.Visible = true;
            }
        }

        private void MenuGerente_Load(object sender, EventArgs e)
        {

        }

        private void gbNotificacionProductos_Enter(object sender, EventArgs e)
        {

        }

        private void btnCerrarSesionGerente_Click(object sender, EventArgs e)
        {
            frmLogin l = new frmLogin();
            l.Show();
            this.Close();
           

        }

        private void btnInventarios_Click(object sender, EventArgs e)
        {
           Inventario I = new Inventario();
            I.Show();
            this.Close();

        }

        private void btnNotificacionProductos_Click(object sender, EventArgs e)
        {
            ProductosEscasos i = new ProductosEscasos();
            i.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnEmpleados_Click(object sender, EventArgs e)
        {
            Empleados em = new Empleados();
            this.Hide();
            em.Show();
        }

        private void btnProveedores_Click(object sender, EventArgs e)
        {
            Proveedores pro = new Proveedores();
            Hide();
            pro.Show();
        }

        private void btnArqueos_Click(object sender, EventArgs e)
        {

            AbrirArqueo arqueoso = new AbrirArqueo();
            arqueoso.Show();
            Hide();
        }

        private void btnFVentas_Click(object sender, EventArgs e)
        {
            Facturas fac = new Facturas();
            fac.Show();
            this.Hide();
        }

        private void btnFCompras_Click(object sender, EventArgs e)
        {
            PantallaCompras pc = new PantallaCompras();
            this.Hide();
            pc.Show();
        }

        private void btnProductoTerminado_Click(object sender, EventArgs e)
        {
            ProductosTerminados pt = new ProductosTerminados();
            pt.Show();
            this.Hide();
        }
    }
}

