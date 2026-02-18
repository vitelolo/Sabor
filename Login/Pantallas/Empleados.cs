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
    public partial class Empleados : Form
    {
        public Empleados()
        {
            InitializeComponent();
            txtCodigoEmpleado.Enabled = false;
            txtNombreEmpleado.Enabled = false;
            txtCorreo.Enabled = false;
            txtPassword.Enabled = false;
            comboBox1.Enabled = false;
            txtSalario.Enabled = false;
            txtTelefono.Enabled = false;
            txtUsuario.Enabled = false;
            chkActivo.Enabled = false;
            btnCancelar.Enabled = false;
            btnGuardar.Enabled = false;
            txtNumeroIdentidad.Enabled = false;
            txtBuscar.Enabled = false;
            
        }

        int puesto = 0;
        int rol = 0;
        int estado = 1;
        

        private void txtCodigoEmpleado_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validar v = new Validar();
            v.SoloNumeros(e);
        }

        private void txtNombreEmpleado_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txtNombreEmpleado_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validar v = new Validar();
            v.LetrasEspacio(e);
        }

        private void txtCorreo_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validar v = new Validar();
            v.TodoMEspacio(e);
        }

        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validar v = new Validar();
            v.NumeroSolamente(e);
        }

        private void txtSalario_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validar v = new Validar();
            v.SoloNumSimSinE(e);
        }

        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validar v = new Validar();
            v.TodoMEspacio(e);
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void btnTodo_Click(object sender, EventArgs e)
        {
            Conexion c = new Conexion();
            c.VisualizarEmpleados(dgv);

            
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgv.RowCount > 0)
            {
                if (MessageBox.Show("¿Desea eliminar a este Empleado?\n" + dgv.CurrentRow.Cells[1].Value.ToString(), "Sabor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Conexion c = new Conexion();
                    MessageBox.Show(c.EliminarEmpleado(float.Parse(dgv.CurrentRow.Cells[0].Value.ToString())));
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
                txtNombreEmpleado.Enabled = true;
                txtPassword.Enabled = false;
                txtNumeroIdentidad.Enabled = true;
                txtCorreo.Enabled = true;
                comboBox1.Enabled = true;
                txtSalario.Enabled = true;
                txtTelefono.Enabled = true;
               
                btnCancelar.Enabled = true;
                btnGuardar.Enabled = true;
                btnEliminar.Enabled = false;
                btnAgregar.Enabled = false;
                btnBuscar.Enabled = false;
                txtBuscar.Enabled = false;
                cmbBusqueda.Enabled = false;
                btnTodo.Enabled = false;
                chkActivo.Enabled = true;

                txtCodigoEmpleado.Text = dgv.CurrentRow.Cells[0].Value.ToString();
                txtNombreEmpleado.Text = dgv.CurrentRow.Cells[1].Value.ToString();
                txtTelefono.Text = dgv.CurrentRow.Cells[6].Value.ToString();
                txtCorreo.Text = dgv.CurrentRow.Cells[5].Value.ToString();
                txtSalario.Text = dgv.CurrentRow.Cells[7].Value.ToString();
                txtUsuario.Text = dgv.CurrentRow.Cells[8].Value.ToString();
                comboBox1.Text = dgv.CurrentRow.Cells[3].Value.ToString();
                txtNumeroIdentidad.Text = dgv.CurrentRow.Cells[2].Value.ToString();

                if( dgv.CurrentRow.Cells[9].Value.ToString() == "Activo")
                {
                    txtUsuario.Enabled = false;
                    chkActivo.Checked = true;
                }
                else if(dgv.CurrentRow.Cells[9].Value.ToString() == "Primera Sesion")
                {
                    chkActivo.Enabled = false;
                }
               

            }
            else
            {
                MessageBox.Show("ERROR! Buscar un registro para continuar proceso", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            txtNombreEmpleado.Enabled = true;
            txtPassword.Enabled = true;
            txtNumeroIdentidad.Enabled = true;
            txtCorreo.Enabled = true;
            comboBox1.Enabled = true;
            txtSalario.Enabled = true;
            txtTelefono.Enabled = true;
            txtUsuario.Enabled = true;
            btnCancelar.Enabled = true;
            btnGuardar.Enabled = true;
            btnEliminar.Enabled = false;
            btnModificar.Enabled = false;
            btnBuscar.Enabled = false;
            txtBuscar.Enabled = false;
            cmbBusqueda.Enabled = false;
            btnTodo.Enabled = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Conexion c = new Conexion();

            if (string.IsNullOrEmpty(txtCodigoEmpleado.Text))
            {
                //f.Cancel =true;
                if (string.IsNullOrEmpty(txtNombreEmpleado.Text))
                {
                 
                    errorNombre.SetError(txtNombreEmpleado, "Ingresar el nombre del Empleado");
                }
               else  if (string.IsNullOrEmpty(txtNumeroIdentidad.Text))
                {
                    errorNumeroIdentidad.SetError(txtNumeroIdentidad, "Ingresar el numero de identidad del Empleado");
                }
                else if (string.IsNullOrEmpty(comboBox1.Text))
                {
                    errorPuesto.SetError(comboBox1, "Seleccionar el puesto del empleado");
                }
                else  if (string.IsNullOrEmpty(txtTelefono.Text))
                {
                    errorTelefono.SetError(txtTelefono, "Ingresar el telefono del Empleado");
                }
                else if (string.IsNullOrEmpty(txtSalario.Text))
                {
                    errorSalario.SetError(txtSalario, "Ingresar el salario del Empleado");
                }
                else if (string.IsNullOrEmpty(txtUsuario.Text))
                {
                    errorUsuario.SetError(txtUsuario, "Ingresar el usuario del Empleado");
                }
                else if (string.IsNullOrEmpty(txtPassword.Text))
                {
                    errorContraseña.SetError(txtPassword, "Ingresar la contraseña temporal del Empleado");
                }
                
                else 
                {
                    if(c.ValidarEmpleadoNombreUsuario(txtUsuario.Text) == 1)
                    {

                        errorUsuario.Clear();
                        errorUsuario.SetError(txtUsuario, "Usuario ya existe");
                        txtUsuario.Text = "";
                        txtUsuario.Focus();
                    }
                    else
                    {

                        errorUsuario.Clear();
                        errorContraseña.Clear();
                        errorSalario.Clear();
                        errorTelefono.Clear();
                        errorPuesto.Clear();
                        errorNumeroIdentidad.Clear();
                        errorNombre.Clear();

                        MessageBox.Show(c.agregar_Empleado(txtNombreEmpleado.Text, txtTelefono.Text, txtCorreo.Text, Convert.ToDouble(txtSalario.Text), puesto, 2, txtUsuario.Text, txtPassword.Text, DateTime.Now.ToString(), txtNumeroIdentidad.Text));
                        txtCodigoEmpleado.Text = "";
                        txtNombreEmpleado.Text = "";
                        txtPassword.Text = "";
                        txtSalario.Text = "";
                        txtCorreo.Text = "";
                        txtTelefono.Text = "";
                        txtUsuario.Text = "";
                        txtNumeroIdentidad.Text = "";
                        chkActivo.Checked = false;
                        comboBox1.SelectedIndex = -1;
                        txtCodigoEmpleado.Enabled = false;
                        txtNombreEmpleado.Enabled = false;
                        txtCorreo.Enabled = false;
                        txtPassword.Enabled = false;
                        comboBox1.Enabled = false;
                        txtSalario.Enabled = false;
                        txtTelefono.Enabled = false;
                        txtUsuario.Enabled = false;
                        chkActivo.Enabled = false;
                        btnCancelar.Enabled = false;
                        btnGuardar.Enabled = false;
                        txtNumeroIdentidad.Enabled = false;
                        btnBuscar.Enabled = true;
                        cmbBusqueda.Enabled = true;
                        btnEliminar.Enabled = true;
                        btnModificar.Enabled = true;
                        btnAgregar.Enabled = true;
                        btnTodo.Enabled = true;
                        txtBuscar.Enabled = true;
                    }
                }
            }
            else 
            {
                if (string.IsNullOrEmpty(txtNombreEmpleado.Text))
                {
                    errorNombre.SetError(txtNombreEmpleado, "Ingresar el nombre del Empleado");
                }
                else if (string.IsNullOrEmpty(txtTelefono.Text))
                {
                    errorTelefono.SetError(txtTelefono, "Ingresar el telefono del Empleado");
                }
                else if (string.IsNullOrEmpty(txtSalario.Text))
                {
                    errorSalario.SetError(txtSalario, "Ingresar el salario del Empleado");
                }
               
                else if (string.IsNullOrEmpty(comboBox1.Text))
                {
                    errorPuesto.SetError(comboBox1, "Seleccionar el puesto del empleado");
                }
                else
                {
                        errorUsuario.Clear();
                        errorContraseña.Clear();
                        errorSalario.Clear();
                        errorTelefono.Clear();
                        errorPuesto.Clear();
                        errorNumeroIdentidad.Clear();
                        errorNombre.Clear();
                        MessageBox.Show(c.ModificarEmpleado(Convert.ToDouble(txtCodigoEmpleado.Text),txtNombreEmpleado.Text,txtNumeroIdentidad.Text,puesto,rol,txtCorreo.Text,txtTelefono.Text,Convert.ToDouble(txtSalario.Text),estado));
                        txtCodigoEmpleado.Text = "";
                        txtNombreEmpleado.Text = "";
                        txtPassword.Text = "";
                        txtSalario.Text = "";
                        txtCorreo.Text = "";
                        txtTelefono.Text = "";
                        txtUsuario.Text = "";
                        txtNumeroIdentidad.Text = "";
                        chkActivo.Checked = false;
                        comboBox1.SelectedIndex = -1;
                        txtCodigoEmpleado.Enabled = false;
                        txtNombreEmpleado.Enabled = false;
                        txtCorreo.Enabled = false;
                        txtPassword.Enabled = false;
                        comboBox1.Enabled = false;
                        txtSalario.Enabled = false;
                        txtTelefono.Enabled = false;
                        txtUsuario.Enabled = false;
                        chkActivo.Enabled = false;
                        btnCancelar.Enabled = false;
                        btnGuardar.Enabled = false;
                        txtNumeroIdentidad.Enabled = false;
                        btnBuscar.Enabled = true;
                        cmbBusqueda.Enabled = true;
                        btnEliminar.Enabled = true;
                        btnModificar.Enabled = true;
                        btnAgregar.Enabled = true;
                        btnTodo.Enabled = true;
                        txtBuscar.Enabled = true;
                    
                }
            }





        }

        private void dtpFechaI_ValueChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(comboBox1.SelectedIndex == 0)
            {
                puesto = 1;
                rol = 1;
            }
            else
            {
                puesto = 2;
                rol = 2;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            txtCodigoEmpleado.Text = "";
            txtNombreEmpleado.Text = "";
            txtPassword.Text = "";
            txtSalario.Text = "";
            txtCorreo.Text = "";
            txtTelefono.Text = "";
            txtUsuario.Text = "";
            txtNumeroIdentidad.Text = "";
            comboBox1.SelectedIndex = -1;
            btnBuscar.Enabled = true;
            txtBuscar.Enabled = true;
            cmbBusqueda.Enabled = true;
            btnEliminar.Enabled = true;
            btnModificar.Enabled = true;
            btnTodo.Enabled = true;
            txtCodigoEmpleado.Enabled = false;
            txtNombreEmpleado.Enabled = false;
            txtCorreo.Enabled = false;
            txtPassword.Enabled = false;
            comboBox1.Enabled = false;
            txtSalario.Enabled = false;
            txtTelefono.Enabled = false;
            txtUsuario.Enabled = false;
            chkActivo.Enabled = false;
            btnCancelar.Enabled = false;
            btnGuardar.Enabled = false;
            txtNumeroIdentidad.Enabled = false;
            txtBuscar.Enabled = true;
            btnAgregar.Enabled = true;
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
               c.BusquedaEmpleadoCodigo(dgv,txtBuscar.Text);
            }
            else if(cmbBusqueda.SelectedIndex == 1)
            {
                c.BusquedaEmpleadoNombre(dgv,txtBuscar.Text);
            }
            else if(cmbBusqueda.SelectedIndex == 2)
            {
                c.BusquedaEmpleadoUsuario(dgv, txtBuscar.Text);
            }
            else
            {
                MessageBox.Show("Seleccionar una opcion para buscar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            txtBuscar.Text = "";
        }

        private void chkActivo_CheckedChanged(object sender, EventArgs e)
        {
            if(chkActivo.Checked)
            {
                estado = 2;
            }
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
            if (cmbBusqueda.SelectedIndex != -1)
            {
                txtBuscar.Enabled = true;
            }
            

           
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void txtNumeroIdentidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validar v = new Validar();
            v.NumeroSolamente(e);
        }

        private void cmbBusqueda_SelectionChangeCommitted(object sender, EventArgs e)
        {
            txtBuscar.Clear();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            frmLogin log = new frmLogin();
            log.Show();
            this.Hide();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            MenuGerente mg = new MenuGerente();
            mg.Show();
            this.Hide();
        }
    }
}
   

