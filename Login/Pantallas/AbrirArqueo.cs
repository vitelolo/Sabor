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
    public partial class AbrirArqueo : Form
    {
        Conexion c = new Conexion();
        public AbrirArqueo()
        {
            InitializeComponent();

            if (c.EstadoArqueoDenegado() == 1)
            {
                c.LlenarArqueoDengado(dtpFechaIncial, txtMontoInicial, txtNomCajeroInicial,txtCodigoArqueo);
                cmbBusqueda.Items.Add("Código");
                cmbBusqueda.Items.Add("Fecha");
                txtMontoInicial.Enabled = true;
                txtMontoFinal.Enabled = false;
                txtCodigoArqueo.Enabled = false;
                txtNomCajeroInicial.Enabled = false;
                txtNomCajeroFinal.Enabled = false;
                dtpFechaIncial.Enabled = false;
                dtpFechaFinal.Enabled = false;
                txtMontoInicial.Enabled = false;
                txtMontoFinal.Enabled = false;
                txtDiferencia.Enabled = false;
                btnGuardar.Enabled = false;
                btnCancelar.Enabled = false;
                txtBuscar.Enabled = false;
                btnAgregar.Enabled=false;
            }
            else
            {
                txtCodigoArqueo.Enabled = false;
                txtNomCajeroInicial.Enabled = false;
                txtNomCajeroFinal.Enabled = false;
                dtpFechaIncial.Enabled = false;
                dtpFechaFinal.Enabled = false;
                txtMontoInicial.Enabled = false;
                txtMontoFinal.Enabled = false;
                txtDiferencia.Enabled = false;
                btnGuardar.Enabled = false;
                btnCancelar.Enabled = false;
                cmbBusqueda.Items.Add("Código");
                cmbBusqueda.Items.Add("Fecha");
                txtBuscar.Enabled = false;
                btnModificar.Enabled = false;
            }
  
        }

        


        private void btnTodo_Click(object sender, EventArgs e)
        {
            c.VisualizarArqueo(dgv);
            
        }

        private void txtMontoInicial_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validar val = new Validar();
            val.SoloNumSimSinE(e);
        }
 
        private void btnBuscar_Click_1(object sender, EventArgs e)
        {
            
            //MessageBox.Show(FechaBusqueda.Text);
            if (string.IsNullOrEmpty(txtBuscar.Text) && dtpFecha.Visible == false)
            {
                MessageBox.Show("Escribir una opcion para buscar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (cmbBusqueda.Text == "Fecha")
            {
                c.BusquedaArqueo(dgv, dtpFecha.Text);
            }
            else if(cmbBusqueda.Text == "Código")
            {
                c.BusquedaArqueoCodigo(dgv, txtBuscar.Text);
            }
            else
            {
                MessageBox.Show("Seleccionar una opcion para buscar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAgregar_Click_1(object sender, EventArgs e)
        {
            c.BusquedaCodigoUsuario(txtcod, txtNomCajeroInicial, Compartir.Usuario);
            txtNomCajeroInicial.Enabled = false;
            txtMontoInicial.Enabled = true;
            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;
            btnModificar.Enabled = false;
            btnAgregar.Enabled = false; 
            
        }

        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            if (dgv.RowCount > 0 && dgv.CurrentRow.Cells[7].Value.ToString() == "PendienteConfirmacionGerente")
            {
                txtMontoInicial.Enabled = true;
                txtMontoFinal.Enabled = false;
                btnGuardar.Enabled = true;
                btnCancelar.Enabled = true;
                btnModificar.Enabled = false;
                btnAgregar.Enabled = false;
                dtpFechaIncial.Enabled = true;
                txtCodigoArqueo.Text = dgv.CurrentRow.Cells[0].Value.ToString();
                txtNomCajeroInicial.Text = dgv.CurrentRow.Cells[1].Value.ToString();
                txtNomCajeroFinal.Text = dgv.CurrentRow.Cells[2].Value.ToString();
                dtpFechaIncial.Text = dgv.CurrentRow.Cells[3].Value.ToString();
                dtpFechaFinal.Text = dgv.CurrentRow.Cells[4].Value.ToString();
                txtMontoInicial.Text = dgv.CurrentRow.Cells[5].Value.ToString();
                txtMontoFinal.Text = dgv.CurrentRow.Cells[6].Value.ToString();
                txtEstado.Text = dgv.CurrentRow.Cells[7].Value.ToString();
            }
            else if (txtMontoInicial.Text != "")
            {
                txtMontoInicial.Enabled = true;
                txtMontoFinal.Enabled = false;
                btnGuardar.Enabled = true;
                btnCancelar.Enabled = true;
                btnModificar.Enabled = false;
                btnAgregar.Enabled = false;
                dtpFechaIncial.Enabled = true;
            }
            else
            {
                MessageBox.Show("ERROR! No puede Modificar ", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void txtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validar val = new Validar();
            val.SoloNumSimSinE(e);
        }

        private void btnRegresar_Click_1(object sender, EventArgs e)
        {
            MenuGerente me = new MenuGerente();
            Hide();
            me.Show();
        }

        private void btnCerrarSesion_Click_1(object sender, EventArgs e)
        {
            frmLogin lo = new frmLogin();
            this.Hide();
            lo.Show();
        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            if (txtCodigoArqueo.Text == "")
            {
                if (c.ValidarArqueoEstado() == 5)
                {
                    MessageBox.Show("Ya existe un arqueo pendiente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (txtMontoInicial.Text == "")
                {
                    MessageBox.Show("No tiene monto inicial.");
                }
                else
                {
                    MessageBox.Show(c.AgregarArqueo(Convert.ToInt32(txtcod.Text), Convert.ToDouble(txtMontoInicial.Text)));
                }
               
            }
            else
            {
                if (txtMontoInicial.Text == "")
                {
                    MessageBox.Show("No tiene monto inicial.");
                }
                else
                {
                    c.ModificarArqueo(Convert.ToDouble(txtMontoInicial.Text));
                }
            }

           
           

            if (txtMontoInicial.Text == "")
            {
                MessageBox.Show("No tiene monto inicial.");
            }

            c.VisualizarArqueo(dgv);
            dtpFechaIncial.Enabled = false;
            txtMontoInicial.Enabled = false;
            txtMontoInicial.Enabled = false;
            btnGuardar.Enabled = false;
            btnCancelar.Enabled = false;
            btnAgregar.Enabled = true;
            btnModificar.Enabled = true;
            txtCodigoArqueo.Text = "";
            txtNomCajeroInicial.Text = "";
            txtNomCajeroFinal.Text = "";
            dtpFechaIncial.Text = "";
            dtpFechaFinal.Text = "";
            txtMontoInicial.Text = "";
            txtMontoFinal.Text = "";
            txtDiferencia.Text = "";

        }

        private void btnCancelar_Click_1(object sender, EventArgs e)
        {
            txtCodigoArqueo.Text = "";
            txtNomCajeroInicial.Text = "";
            txtNomCajeroFinal.Text = "";
            dtpFechaIncial.Text = "";
            dtpFechaFinal.Text = "";
            txtMontoInicial.Text = "";
            txtMontoFinal.Text = "";
            txtDiferencia.Text = "";
            txtNomCajeroInicial.Enabled = false;
            txtNomCajeroFinal.Enabled = false;
            dtpFechaIncial.Enabled = false;
            dtpFechaFinal.Enabled = false;
            txtMontoInicial.Enabled = false;
            txtMontoFinal.Enabled = false;
            txtDiferencia.Enabled = false;
            btnGuardar.Enabled = false;
            btnCancelar.Enabled = false;
            btnAgregar.Enabled = true;
            btnModificar.Enabled = true;
           
        }

        private void cmbBusqueda_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cmbBusqueda.SelectedIndex == 1)
            {
                txtBuscar.Visible = false;
                dtpFecha.Visible = true;
            }
            else
            {
                txtBuscar.Visible = true;
                dtpFecha.Visible = false;
            }
            
            if(cmbBusqueda.SelectedIndex!=-1)
            {
               
                txtBuscar.Enabled = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            

        }

        private void cmbBusqueda_SelectionChangeCommitted(object sender, EventArgs e)
        {
            txtBuscar.Clear();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMontoFinal_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validar val = new Validar();
            val.SoloNumSimSinE(e);
        }
    }
}
