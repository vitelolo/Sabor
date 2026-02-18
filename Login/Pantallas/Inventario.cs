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
    public partial class Inventario : Form
    {
        public Inventario()
        {
            InitializeComponent();
            txtCodigoProducto.Enabled = false;
            txtNombreProducto.Enabled = false;
            txtCantidadProducto.Enabled = false;
            txtCantidadMinimaProducto.Enabled = false;
            txtPrecioCompraProducto.Enabled = false;
            txtBuscar.Enabled = false;
            cmdCategoriaProducto.Enabled = false;
            btnGuardar.Enabled = false;
            btnCancelar.Enabled = false;
            chkActivo.Enabled = false;
        }

        int categoria = 0;

        private void btnTodo_Click(object sender, EventArgs e)
        {
            Conexion c = new Conexion();
            c.VisualizarInventario(dgv);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgv.RowCount > 0)
            {
                if (MessageBox.Show("¿Desea eliminar a este Producto?\n" + dgv.CurrentRow.Cells[1].Value.ToString(), "Sabor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Conexion c = new Conexion();
                    MessageBox.Show(c.EliminarProducto(Convert.ToInt32(dgv.CurrentRow.Cells[0].Value.ToString())));
                }

            }
            else
            {
                MessageBox.Show("ERROR! Buscar un registro para continuar proceso", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            btnModificar.Enabled = false;
            btnEliminar.Enabled = false;
            btnBuscar.Enabled = false;
            btnTodo.Enabled = false;
            cmbBusqueda.Enabled = false;
            txtBuscar.Enabled = false;
            txtNombreProducto.Enabled = true;
            txtCantidadProducto.Enabled = true;
            txtCantidadMinimaProducto.Enabled = true;
            txtPrecioCompraProducto.Enabled = true;
            cmdCategoriaProducto.Enabled = true;
            cmbUnidades.Enabled = true;
            btnCancelar.Enabled = true;
            btnGuardar.Enabled = true;
            
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txtCodigoProducto.Text))
            {
                if (string.IsNullOrEmpty(txtNombreProducto.Text))
                {
                    errorNombre.SetError(txtNombreProducto, "Ingresar el nombre del Producto");
                }
                else if (string.IsNullOrEmpty(cmdCategoriaProducto.Text))
                {
                    errorCategoria.SetError(cmdCategoriaProducto, "Seleccionar la categoria del Producto");
                }
                else if (string.IsNullOrEmpty(txtCantidadProducto.Text))
                {
                    errorCantidadDisponible.SetError(txtCantidadProducto, "Ingresar la cantidad disponible para el Producto");
                }
                else if (string.IsNullOrEmpty(txtCantidadMinimaProducto.Text))
                {
                    errorCantidadMinima.SetError(txtCantidadMinimaProducto, "Ingresar la cantidad minima para el Producto");
                }
                else if (string.IsNullOrEmpty(cmbUnidades.Text))
                {
                    errorUnidades.SetError(cmbUnidades, "Seleccionar la unidad del producto");
                }
                else if (string.IsNullOrEmpty(txtPrecioCompraProducto.Text))
                {
                    errorPrecioCompra.SetError(txtPrecioCompraProducto, "Ingresar el precio de compra del Producto");
                }
                else 
                {
                    errorNombre.Clear();
                    errorCantidadDisponible.Clear();
                    errorCantidadMinima.Clear();
                    errorPrecioCompra.Clear();
                    errorCategoria.Clear();
                    errorUnidades.Clear();

                    Conexion c = new Conexion();
                    MessageBox.Show(c.agregarProducto(txtNombreProducto.Text,Convert.ToInt32(txtCantidadProducto.Text),Convert.ToDouble(txtPrecioCompraProducto.Text),categoria,Convert.ToInt32(txtCantidadMinimaProducto.Text),cmbUnidades.Text));
                    txtCodigoProducto.Enabled = false;
                    txtNombreProducto.Enabled = false;
                    txtCantidadProducto.Enabled = false;
                    txtCantidadMinimaProducto.Enabled = false;
                    txtPrecioCompraProducto.Enabled = false;
                    cmdCategoriaProducto.Enabled = false;
                    cmbUnidades.Enabled = false;
                    btnGuardar.Enabled = false;
                    btnCancelar.Enabled = false;
                    txtCantidadMinimaProducto.Text = "";
                    txtCantidadProducto.Text = "";
                    txtCodigoProducto.Text = "";
                    txtNombreProducto.Text = "";
                    txtPrecioCompraProducto.Text = "";
                    cmdCategoriaProducto.SelectedIndex = -1;
                    cmbUnidades.SelectedIndex = -1;
                    btnModificar.Enabled = true;
                    btnEliminar.Enabled = true;
                    btnAgregar.Enabled = true;
                    btnBuscar.Enabled = true;
                    btnTodo.Enabled = true;
                    cmbBusqueda.Enabled = true;
                    txtBuscar.Enabled = true;
                    chkActivo.Checked = false;
                    chkActivo.Enabled = false;
                    
                }
            }
            else
            {
                if (string.IsNullOrEmpty(txtNombreProducto.Text))
                {
                    errorNombre.SetError(txtNombreProducto, "Ingresar el nombre del Producto");
                }
                else if (string.IsNullOrEmpty(cmdCategoriaProducto.Text))
                {
                    errorCategoria.SetError(cmdCategoriaProducto, "Seleccionar la categoria del Producto");
                }
                else if (string.IsNullOrEmpty(txtCantidadProducto.Text))
                {
                    errorCantidadDisponible.SetError(txtCantidadProducto, "Ingresar la cantidad disponible para el Producto");
                }
                else if (string.IsNullOrEmpty(txtCantidadMinimaProducto.Text))
                {
                    errorCantidadMinima.SetError(txtCantidadMinimaProducto, "Ingresar la cantidad minima para el Producto");
                }
                else if (string.IsNullOrEmpty(cmbUnidades.Text))
                {
                    errorUnidades.SetError(cmbUnidades, "Seleccionar la unidad del producto");
                }
                else if (string.IsNullOrEmpty(txtPrecioCompraProducto.Text))
                {
                    errorPrecioCompra.SetError(txtPrecioCompraProducto, "Ingresar el precio de compra del Producto");
                }
                else
                {
                    errorNombre.Clear();
                    errorCantidadDisponible.Clear();
                    errorCantidadMinima.Clear();
                    errorPrecioCompra.Clear();
                    errorCategoria.Clear();
                    errorUnidades.Clear();

                    Conexion c = new Conexion();
                    MessageBox.Show(c.ModificarProducto(Convert.ToInt32(txtCodigoProducto.Text), txtNombreProducto.Text, Convert.ToInt32(txtCantidadProducto.Text), Convert.ToDouble(txtPrecioCompraProducto.Text), categoria, Convert.ToInt32(txtCantidadMinimaProducto.Text), cmbUnidades.Text));
                    txtCodigoProducto.Enabled = false;
                    txtNombreProducto.Enabled = false;
                    txtCantidadProducto.Enabled = false;
                    txtCantidadMinimaProducto.Enabled = false;
                    txtPrecioCompraProducto.Enabled = false;
                    cmdCategoriaProducto.Enabled = false;
                    cmbUnidades.Enabled = false;
                    btnGuardar.Enabled = false;
                    btnCancelar.Enabled = false;
                    txtCantidadMinimaProducto.Text = "";
                    txtCantidadProducto.Text = "";
                    txtCodigoProducto.Text = "";
                    txtNombreProducto.Text = "";
                    txtPrecioCompraProducto.Text = "";
                    cmdCategoriaProducto.SelectedIndex = -1;
                    cmbUnidades.SelectedIndex = -1;
                    btnModificar.Enabled = true;
                    btnEliminar.Enabled = true;
                    btnAgregar.Enabled = true;
                    btnBuscar.Enabled = true;
                    btnTodo.Enabled = true;
                    cmbBusqueda.Enabled = true;
                    txtBuscar.Enabled = true;
                    chkActivo.Checked = false;
                    chkActivo.Enabled = false;
                }
            }
        }

        private void txtCantidadMinimaProducto_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmdCategoriaProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cmdCategoriaProducto.SelectedIndex == 0)
            {
                categoria = 1;
            }
            else if(cmdCategoriaProducto.SelectedIndex == 1)
            {
                categoria = 2;

            }
            else if (cmdCategoriaProducto.SelectedIndex == 2)
            {
                categoria = 3;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            txtCodigoProducto.Enabled = false;
            txtNombreProducto.Enabled = false;
            txtCantidadProducto.Enabled = false;
            txtCantidadMinimaProducto.Enabled = false;
            txtPrecioCompraProducto.Enabled = false;
            cmdCategoriaProducto.Enabled = false;
            cmbUnidades.Enabled = false; 
            btnGuardar.Enabled = false;
            btnCancelar.Enabled = false;
            txtCantidadMinimaProducto.Text = "";
            txtCantidadProducto.Text = "";
            txtCodigoProducto.Text = "";
            txtNombreProducto.Text = "";
            txtPrecioCompraProducto.Text = "";
            cmdCategoriaProducto.SelectedIndex = -1;
            cmbUnidades.SelectedIndex = -1;
            btnModificar.Enabled = true;
            btnEliminar.Enabled = true;
            btnBuscar.Enabled = true;
            btnTodo.Enabled = true;
            cmbBusqueda.Enabled = true;
            txtBuscar.Enabled = true;
            chkActivo.Checked = false;
            chkActivo.Enabled = false;
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgv.RowCount > 0)
            {

                btnModificar.Enabled = false;
                btnEliminar.Enabled = false;
                btnAgregar.Enabled = false;
                btnBuscar.Enabled = false;
                btnTodo.Enabled = false;
                cmbBusqueda.Enabled = false;
                txtBuscar.Enabled = false;
                txtNombreProducto.Enabled = true;
                txtCantidadProducto.Enabled = true;
                txtCantidadMinimaProducto.Enabled = true;
                txtPrecioCompraProducto.Enabled = true;
                cmdCategoriaProducto.Enabled = true;
                cmbUnidades.Enabled = true;
                btnCancelar.Enabled = true;
                btnGuardar.Enabled = true;
                chkActivo.Enabled = true;

                txtCodigoProducto.Text = dgv.CurrentRow.Cells[0].Value.ToString();
                txtNombreProducto.Text = dgv.CurrentRow.Cells[1].Value.ToString();
                txtCantidadProducto.Text = dgv.CurrentRow.Cells[2].Value.ToString();
                txtCantidadMinimaProducto.Text = dgv.CurrentRow.Cells[3].Value.ToString();
                txtPrecioCompraProducto.Text = dgv.CurrentRow.Cells[5].Value.ToString();
                if (dgv.CurrentRow.Cells[6].Value.ToString() == "Activo")
                {
                    chkActivo.Checked = true;
                }
                if (dgv.CurrentRow.Cells[7].Value.ToString() == "Lacteos")
                {
                    cmdCategoriaProducto.Text = "Lacteos";
                }
                else if (dgv.CurrentRow.Cells[7].Value.ToString() == "Vegetales")
                {
                    cmdCategoriaProducto.Text = "Vegetales";
                }
                else if (dgv.CurrentRow.Cells[7].Value.ToString() == "Carnes/Pollos")
                {
                    cmdCategoriaProducto.Text = "Carnes/Pollos";
                }


                if (dgv.CurrentRow.Cells[4].Value.ToString() == "Libras")
                {
                    cmbUnidades.Text = "Libras";
                }
                else if (dgv.CurrentRow.Cells[4].Value.ToString() == "Gramos")
                {
                    cmbUnidades.Text = "Gramos";
                }
                else if (dgv.CurrentRow.Cells[4].Value.ToString() == "Unidades")
                {
                    cmbUnidades.Text = "Unidades";
                }
            }
            else
            {
                MessageBox.Show("ERROR! Buscar un registro para continuar proceso", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Conexion c = new Conexion();

            if (string.IsNullOrEmpty(txtBuscar.Text))
            {
                MessageBox.Show("Escribir una opcion para buscar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (cmbBusqueda.SelectedIndex == 0)
            {
                c.buscarProductoCodigo(dgv,Convert.ToInt32(txtBuscar.Text));
            }
            else if (cmbBusqueda.SelectedIndex == 1)
            {
                c.buscarProductoNombre(dgv, txtBuscar.Text);
            }
            else if (cmbBusqueda.SelectedIndex == 2)
            {
                c.buscarProductoCategoria(dgv,txtBuscar.Text);
            }
            else
            {
                MessageBox.Show("Seleccionar una opcion para buscar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            txtBuscar.Text = "";
        }

        private void txtNombreProducto_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNombreProducto_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validar v = new Validar();
            v.LetrasEspacio(e);
        }

        private void txtCantidadProducto_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validar v = new Validar();
            v.SoloNumSimSinE(e);
        }

        private void txtCantidadMinimaProducto_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validar v = new Validar();
            v.SoloNumSimSinE(e);
        }

        private void txtPrecioCompraProducto_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validar v = new Validar();
            v.SoloNumSimSinE(e);
        }

        private void txtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cmbBusqueda.SelectedIndex == 0)
            {
                Validar v = new Validar();
                v.NumeroSolamente(e);
            }
            else if (cmbBusqueda.SelectedIndex == 1)
            {
                Validar v = new Validar();
                v.SoloLetSim(e);
            }
           

        }

        private void cmbBusqueda_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cmbBusqueda.SelectedIndex != -1)
            {
                txtBuscar.Enabled = true;
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            frmLogin log = new frmLogin();
            log.Show();
            this.Hide();
        }

        private void cmbBusqueda_SelectionChangeCommitted(object sender, EventArgs e)
        {
            txtBuscar.Clear();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            MenuGerente mg = new MenuGerente();
            mg.Show();
            this.Hide();
        }
    }
}
