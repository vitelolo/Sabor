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
    public partial class Proveedores : Form
    {
        public Proveedores()
        {
            InitializeComponent();
            txtCodigoProveedor.Enabled = false;
            txtCorreoProv.Enabled = false;
            txtNombreProveedor.Enabled = false;
            txtTelefono.Enabled = false;
            txtDireccionProv.Enabled = false;
            chkActivo.Enabled = false;
            txtBuscar.Enabled = false;
        }

        Conexion c = new Conexion();

        private void btnTodo_Click(object sender, EventArgs e)
        {
            c.VisualizarProveedores(dgv);
        }

        private void cmbBusqueda_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtBuscar.Text = "";
            if (cmbBusqueda.SelectedIndex == -1)
            {
                txtBuscar.Enabled = false;
            }
            else
            {
                txtBuscar.Enabled = true;
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (cmbBusqueda.Text == "")
            {
                MessageBox.Show("Seleccione un dato para buscar");
            }
            else if (cmbBusqueda.Text == "Código")
            {
                if (txtBuscar.Text == "")
                {
                    MessageBox.Show("Escriba un Codigo por favor");
                }
                else if (c.ValidarProveedorCodigo(Convert.ToDouble(txtBuscar.Text)) == 0)
                {

                    MessageBox.Show("No Existe Un Registro Con Ese Codigo");
                }
                else
                {
                    c.BusquedaProveedorCod(dgv, txtBuscar.Text);
                }
            }

            else if (cmbBusqueda.Text == "Nombre")
            {
                if (txtBuscar.Text == "")
                {
                    MessageBox.Show("Escriba un Nombre por favor");
                }
                else if (c.ValidarProveedorNombre(txtBuscar.Text) == 0)
                {
                    MessageBox.Show("No Existe Un Registro Con Ese Nombre");
                }
                else
                {
                    c.BusquedaProveedorNom(dgv, txtBuscar.Text);
                }
            }

        
            txtBuscar.Text = "";
            
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgv.RowCount > 0)
            {
                if (MessageBox.Show("¿Desea eliminar a este Proveedor?\n" + dgv.CurrentRow.Cells[1].Value.ToString(), "Sabor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Conexion c = new Conexion();
                    MessageBox.Show(c.EliminarProveedor(float.Parse(dgv.CurrentRow.Cells[0].Value.ToString())));
                }

            }
            else
            {
                MessageBox.Show("ERROR! Buscar un registro para continuar proceso", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgv.RowCount > 0)
            {
                txtCodigoProveedor.Enabled = false;
                txtNombreProveedor.Enabled = true;
                txtTelefono.Enabled = true;
                txtCorreoProv.Enabled = true;
                txtDireccionProv.Enabled = true;
                chkActivo.Enabled = true;
                btnCancelar.Enabled = true;
                btnGuardar.Enabled = true;
                btnTodo.Enabled = false;
                btnBuscar.Enabled = false;
                btnAgregar.Enabled = false;
                btnEliminar.Enabled = false;
                btnModificar.Enabled = false;
                cmbBusqueda.Enabled = false;

                txtCodigoProveedor.Text = dgv.CurrentRow.Cells[0].Value.ToString();
                txtNombreProveedor.Text = dgv.CurrentRow.Cells[1].Value.ToString();
                txtTelefono.Text = dgv.CurrentRow.Cells[2].Value.ToString();
                txtDireccionProv.Text = dgv.CurrentRow.Cells[3].Value.ToString();
                txtCorreoProv.Text = dgv.CurrentRow.Cells[4].Value.ToString();

                if(dgv.CurrentRow.Cells[5].Value.ToString() == "Activo")
                {
                    chkActivo.Checked = true;
                }
                
            }
            else
            {
                MessageBox.Show("ERROR! Buscar un registro para continuar proceso", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            
            }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            txtCodigoProveedor.Enabled = false;
            txtCorreoProv.Enabled = true;
            txtNombreProveedor.Enabled = true;
            txtTelefono.Enabled = true;
            txtDireccionProv.Enabled = true;
            cmbBusqueda.Enabled = false;
            btnTodo.Enabled = false;
            btnBuscar.Enabled = false;
            txtCodigoProveedor.Text = "";
            txtNombreProveedor.Text = "";
            txtCorreoProv.Text = "";
            txtTelefono.Text = "";
            txtDireccionProv.Text = "";
            btnAgregar.Enabled = true;
            btnCancelar.Enabled = true;
            txtNombreProveedor.Focus();
            btnGuardar.Enabled = true;
            btnAgregar.Enabled = false;
            btnEliminar.Enabled = false;
            btnModificar.Enabled = false;



        }

        private bool ValidarEP()
        {
            bool correcto = true;
            if (string.IsNullOrEmpty(txtNombreProveedor.Text))
            {
                correcto = false;
                errorProvider1.SetError(txtNombreProveedor, "Ingrese Nombre del Proveedor");
            }
            if (txtTelefono.Text == "")
            {
                correcto = false;
                errorProvider1.SetError(txtTelefono, "Ingrese el Telefono del Proveedor");
            }
            if (txtCorreoProv.Text == "")
            {
                correcto = false;
                errorProvider1.SetError(txtCorreoProv, "Ingrese el Correo del Proveedor");
            }
            if (txtDireccionProv.Text == "")
            {
                correcto = false;
                errorProvider1.SetError(txtDireccionProv, "Ingrese la Direccion del Proveedor");
            }


            return correcto;

        }

        private void BorrarEP()
        {
            errorProvider1.SetError(txtNombreProveedor, "");
            errorProvider1.SetError(txtTelefono, "");
            errorProvider1.SetError(txtCorreoProv, "");
            errorProvider1.SetError(txtDireccionProv, "");

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {

            cmbBusqueda.Enabled = true;


            if (txtCodigoProveedor.Enabled == false && chkActivo.Enabled == false && txtNombreProveedor.Enabled == true)
            {
                
                int existe;
                existe = c.ProveedorExistente(txtNombreProveedor.Text);
                if (existe == 0)
                {
                    MessageBox.Show(c.agregar_proveedor(txtNombreProveedor.Text, txtTelefono.Text, txtDireccionProv.Text, txtCorreoProv.Text));
                    txtCodigoProveedor.Text = "";
                    txtNombreProveedor.Text = "";
                    txtCorreoProv.Text = "";
                    txtTelefono.Text = "";
                    txtDireccionProv.Text = "";
                    txtCodigoProveedor.Enabled = false;
                    txtNombreProveedor.Enabled = false;
                    txtCorreoProv.Enabled = false;
                    txtTelefono.Enabled = false;
                    txtDireccionProv.Enabled = false;
                    btnGuardar.Enabled = false;
                    btnCancelar.Enabled = false;
                    chkActivo.Enabled = false;
                    btnTodo.Enabled = true;
                    btnAgregar.Enabled = true;
                    btnModificar.Enabled = true;
                    btnEliminar.Enabled = true;
                    btnBuscar.Enabled = true;
                    BorrarEP();

                }
                    else if (existe == 1)
                    {

                        MessageBox.Show("Proveedor no valido ya existe", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtNombreProveedor.Text = "";
                        txtNombreProveedor.Focus();
                    }

                }
            
            else if (txtCodigoProveedor.Enabled == false && chkActivo.Enabled == true)
            {
                
                if (dgv.CurrentRow.Cells[5].Value.ToString() == "Activo")
                {

                    Datos_Compartidos.Estado = 2;
                }
                else
                {
                    chkActivo.Enabled = true;

                    if (chkActivo.Checked)
                    {
                        Datos_Compartidos.Estado = 2;
                    }
                    else if (dgv.CurrentRow.Cells[5].Value.ToString() == "Inactivo")
                    {
                        Datos_Compartidos.Estado = 3;
                    }
                }

                MessageBox.Show(c.ModificarProveedor(Convert.ToDouble(txtCodigoProveedor.Text), txtNombreProveedor.Text, txtTelefono.Text, txtCorreoProv.Text, txtDireccionProv.Text, Datos_Compartidos.Estado));
                txtCodigoProveedor.Text = "";
                txtNombreProveedor.Text = "";
                txtCorreoProv.Text = "";
                txtTelefono.Text = "";
                txtDireccionProv.Text = "";
                txtCodigoProveedor.Enabled = false;
                txtNombreProveedor.Enabled = false;
                txtCorreoProv.Enabled = false;
                txtTelefono.Enabled = false;
                txtDireccionProv.Enabled = false;
                btnGuardar.Enabled = false;
                btnCancelar.Enabled = false;
                chkActivo.Enabled = false;
                chkActivo.Checked = false;
                btnTodo.Enabled = true;
                btnAgregar.Enabled = true;
                btnModificar.Enabled = true;
                btnEliminar.Enabled = true;
                btnBuscar.Enabled = true;
                BorrarEP();


            }
            else
            {
                Datos_Compartidos.NombreProveedor = txtNombreProveedor.Text;

                string cod = txtCodigoProveedor.Text;

                if (cod == "")
                {
                    MessageBox.Show("Seleccione un registro");
                }
                else
                {
                    txtCodigoProveedor.Text = "";
                    txtNombreProveedor.Text = "";
                    txtTelefono.Text = "";
                    txtDireccionProv.Text = "";
                    txtCorreoProv.Text = "";
                    btnCancelar.Text = "";
                    txtCodigoProveedor.Enabled = false;
                    txtNombreProveedor.Enabled = false;
                    txtTelefono.Enabled = false;
                    txtDireccionProv.Enabled = false;
                    txtCorreoProv.Enabled = false;
                    chkActivo.Enabled = false;
                    btnCancelar.Enabled = false;
                    btnGuardar.Enabled = false;
                    btnTodo.Enabled = true;
                    btnAgregar.Enabled = true;
                    btnModificar.Enabled = true;
                    btnEliminar.Enabled = true;
                    btnBuscar.Enabled = true;
                    BorrarEP();

                }
            }
            if (txtNombreProveedor.Enabled == false && txtTelefono.Enabled == false && txtDireccionProv.Enabled == false && txtCorreoProv.Enabled == false)
            {
                BorrarEP();
            }
            else
            {
                ValidarEP();
            }

        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            MenuGerente me = new MenuGerente();
            Hide();
            me.Show();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            frmLogin fr = new frmLogin();
            Hide();
            fr.Show();
        }

        private void txtCodigoProveedor_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtNombreProveedor_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validar val = new Validar();
            val.SoloLetras(e);
        }

        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validar val = new Validar();
            val.SoloNumSim(e);
        }

        private void txtCorreoProv_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validar val = new Validar();
            val.TodoMEspacio(e);
        }

        private void txtBuscar_TextChanged(object sender, KeyPressEventArgs e)
        {
            if (cmbBusqueda.Text == "Código")
            {
                Validar v = new Validar();
                v.SoloNumeros(e);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            BorrarEP();
            txtCodigoProveedor.Enabled = false;
            txtNombreProveedor.Enabled = false;
            txtTelefono.Enabled = false;
            txtDireccionProv.Enabled = false;
            txtCorreoProv.Enabled = false;
            btnCancelar.Enabled = false;
            btnTodo.Enabled = true;
            btnGuardar.Enabled = false;
            cmbBusqueda.Enabled = true;
            btnBuscar.Enabled = true;
            txtCodigoProveedor.Text = "";
            txtNombreProveedor.Text = "";
            txtTelefono.Text = "";
            txtDireccionProv.Text = "";
            txtCorreoProv.Text = "";
            txtBuscar.Enabled = true;
            btnModificar.Enabled = true;
            btnAgregar.Enabled = true;
            btnEliminar.Enabled = true;
            chkActivo.Enabled = false;
            chkActivo.Checked = false;
            cmbBusqueda.Enabled = true;
            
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
                v.SoloLetras(e);
            }

            
        }

        private void cmbBusqueda_SelectionChangeCommitted(object sender, EventArgs e)
        {
            txtBuscar.Clear();
        }

        private void Proveedores_Load(object sender, EventArgs e)
        {

        }

        private void gbOpciones_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
    }
}
