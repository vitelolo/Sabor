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
    public partial class ConfirmarNuevoArqueo : Form
    {
        Conexion c = new Conexion();
        public ConfirmarNuevoArqueo()
        {

            InitializeComponent();

            c.BusquedaMontoArqueoActivo(txtMontoDado, Compartir.Usuario);

            c.BusquedaCodigoUsuario(txtCodigo, txtNombre, Compartir.Usuario);

        }

        private void ConfirmarNuevoArqueo_Load(object sender, EventArgs e)
        {

        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            frmLogin l = new frmLogin();
            l.Show();
            this.Close();
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desae confirmar el monto recibido?\n" + txtMontoDado.Text, "Sabor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                c.ActualizarArqueoConfirmado(txtCodigo.Text);
                MessageBox.Show("Realizado Con Exito");
                MenuCajero MN = new MenuCajero();
                this.Hide();
                MN.Show();
            }
            else
            {
                c.ActualizarArqueoDenegado(txtCodigo.Text);
                frmLogin l = new frmLogin();
                this.Hide();
                l.Show();
            }

            
           
        }
    }
}
