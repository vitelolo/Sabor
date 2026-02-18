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
    public partial class ProductosTerminados : Form
    {
        public ProductosTerminados()
        {
            InitializeComponent();
        }

        Conexion c = new Conexion();
        int categoria = 0;
        

        private void btnTodo_Click_1(object sender, EventArgs e)
        {
            c.VisualizarProductoTerminado(dgv);
        }

        private void btnBuscar_Click_1(object sender, EventArgs e)
        {
            Conexion c = new Conexion();

            if (string.IsNullOrEmpty(txtBuscar.Text))
            {
                MessageBox.Show("Escribir una opcion para buscar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (cmbBusqueda.SelectedIndex == 0)
            {
                c.BuscarPorCodigo(dgv, Convert.ToInt32(txtBuscar.Text));
            }
            else if (cmbBusqueda.SelectedIndex == 1)
            {
                c.BuscarPorNombre(dgv, txtBuscar.Text);
            }
            else if (cmbBusqueda.SelectedIndex == 2)
            {

            }
            else
            {
                MessageBox.Show("Seleccionar una opcion para buscar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            txtBuscar.Text = "";
        }

        private void txtBuscar_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            Validar v = new Validar();

            if (cmbBusqueda.SelectedIndex == 0)
            {
                v.NumeroSolamente(e);
            }
            else if (cmbBusqueda.SelectedIndex == 1)
            {
                v.SoloLetSim(e);
            }
        }

        private void cmbBusqueda_SelectionChangeCommitted_1(object sender, EventArgs e)
        {
            txtBuscar.Clear();
        }

        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            if (dgv.RowCount > 0)
            {
                txtNombrePT.Enabled = true;
                txtPrecioVentaPT.Enabled = true;
                txtDescripcionPT.Enabled = true;
                cmbCategoria.Enabled = true;
                btnGuardar.Enabled = true;
                btnCancelar.Enabled = true;
                btnModificar.Enabled = false;
                btnAgregar.Enabled = false;
                btnBuscar.Enabled = false;
                txtBuscar.Enabled = false;
                cmbBusqueda.Enabled = false;
                btnTodo.Enabled = false;
                txtCodigoPT.Text = dgv.CurrentRow.Cells[0].Value.ToString();
                txtNombrePT.Text = dgv.CurrentRow.Cells[1].Value.ToString();
                txtPrecioVentaPT.Text = dgv.CurrentRow.Cells[2].Value.ToString();
                txtDescripcionPT.Text = dgv.CurrentRow.Cells[3].Value.ToString();

                if (dgv.CurrentRow.Cells[4].Value.ToString() == "Refresco")
                {
                    cmbCategoria.SelectedIndex = 1;
                }
                else
                {
                    cmbCategoria.SelectedIndex = 0;
                }

            }
            else
            {
                MessageBox.Show("ERROR! Buscar un registro para continuar proceso", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAgregar_Click_1(object sender, EventArgs e)
        {
            txtNombrePT.Enabled = true;
            txtPrecioVentaPT.Enabled = true;
            txtDescripcionPT.Enabled = true;
            cmbCategoria.Enabled = true;
            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;
            btnAgregar.Enabled = false;
            btnModificar.Enabled = false;
            btnBuscar.Enabled = false;
            txtBuscar.Enabled = false;
            cmbBusqueda.Enabled = false;
            btnTodo.Enabled = false;
        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtCodigoPT.Text))
            {

                MessageBox.Show(c.Agregar_Producto_Terminado(txtNombrePT.Text, Convert.ToDouble(txtPrecioVentaPT.Text), txtDescripcionPT.Text, categoria));
                txtNombrePT.Text = "";
                txtPrecioVentaPT.Text = "";
                txtDescripcionPT.Text = "";
                cmbCategoria.SelectedIndex = -1;
                txtNombrePT.Enabled = false;
                txtPrecioVentaPT.Enabled = false;
                txtDescripcionPT.Enabled = false;
                cmbCategoria.Enabled = false;
                btnGuardar.Enabled = false;
                btnCancelar.Enabled = false;
                btnAgregar.Enabled = true;
                btnModificar.Enabled = true;
                btnBuscar.Enabled = true;
                txtBuscar.Enabled = true;
                cmbBusqueda.Enabled = true;
                btnTodo.Enabled = true;




            }
            else
            {
                MessageBox.Show(c.Modificar_Producto_Terminado(Convert.ToInt32(txtCodigoPT.Text), txtNombrePT.Text, Convert.ToDouble(txtPrecioVentaPT.Text), txtDescripcionPT.Text, Convert.ToInt32(categoria)));
                txtNombrePT.Text = "";
                txtPrecioVentaPT.Text = "";
                txtDescripcionPT.Text = "";
                cmbCategoria.SelectedIndex = -1;
                txtCodigoPT.Text = "";
                txtNombrePT.Enabled = false;
                txtPrecioVentaPT.Enabled = false;
                txtDescripcionPT.Enabled = false;
                cmbCategoria.Enabled = false;
                btnGuardar.Enabled = false;
                btnCancelar.Enabled = false;
                btnAgregar.Enabled = true;
                btnModificar.Enabled = true;
                btnBuscar.Enabled = true;
                txtBuscar.Enabled = true;
                cmbBusqueda.Enabled = true;
                btnTodo.Enabled = true;

            }
        }

        private void btnCancelar_Click_1(object sender, EventArgs e)
        {
            txtNombrePT.Text = "";
            txtPrecioVentaPT.Text = "";
            txtDescripcionPT.Text = "";
            txtCodigoPT.Text = "";
            cmbCategoria.SelectedIndex = -1;
            txtNombrePT.Enabled = false;
            txtPrecioVentaPT.Enabled = false;
            txtDescripcionPT.Enabled = false;
            cmbCategoria.Enabled = false;
            btnGuardar.Enabled = false;
            btnCancelar.Enabled = false;
            btnAgregar.Enabled = true;
            btnModificar.Enabled = true;
            btnBuscar.Enabled = true;
            txtBuscar.Enabled = true;
            cmbBusqueda.Enabled = true;
            btnTodo.Enabled = true;
        }

        private void cmbBusqueda_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cmbBusqueda.SelectedIndex != -1)
            {
                txtBuscar.Enabled = true;
            }
        }

        private void cmbCategoria_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cmbCategoria.SelectedIndex == 0)
            {
                categoria = 5;
            }
            else
            {
                categoria = 4;
            }
        }

        private void txtNombrePT_Validating_1(object sender, CancelEventArgs e)
        {

            if (string.IsNullOrEmpty(txtNombrePT.Text))
            {
                e.Cancel = true;
                errorNombre.SetError(txtNombrePT, "Ingresar el nombre del producto");

            }
            else
            {
                e.Cancel = false;
                errorNombre.SetError(txtNombrePT, null);

            }
        }

        private void txtPrecioVentaPT_Validating_1(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPrecioVentaPT.Text))
            {
                e.Cancel = true;
                errorNombre.SetError(txtPrecioVentaPT, "Ingresar el nombre del producto");

            }
            else
            {
                e.Cancel = false;
                errorNombre.SetError(txtPrecioVentaPT, null);

            }
        }

        private void cmbCategoria_Validating_1(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(cmbCategoria.Text))
            {
                e.Cancel = true;
                errorNombre.SetError(cmbCategoria, "Ingresar el nombre del producto");

            }
            else
            {
                e.Cancel = false;
                errorNombre.SetError(cmbCategoria, null);

            }
        }

        private void txtPrecioVentaPT_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            Validar v = new Validar();
            v.SoloNumSimSinE(e);
        }

        private void txtBuscar_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            frmLogin log = new frmLogin();
            log.Show();
            this.Close();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            MenuGerente mg = new MenuGerente();
            mg.Show();
            this.Close();
        }
    }
}
