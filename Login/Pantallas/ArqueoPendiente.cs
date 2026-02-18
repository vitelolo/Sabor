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
    public partial class ArqueoPendiente : Form
    {
        Conexion c = new Conexion();

        public ArqueoPendiente()
        {
            InitializeComponent();
           
           c.BusquedaCodigoUsuario(txtcod, txtCodCajero, Compartir.Usuario);
           c.LlenarArquePendiente(dtpFechaIncial_ArqueoPendiente, txtMontoDado);
           c.BuscarFacturas(dgvMovimientosCaja, c.BuscarFechaInicial());
        }

        private void txtMontoIngreso_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validacion val = new Validacion();
            val.NumerosSOLAMENTE(e);
        }

        private void txtMontoIngreso_TextChanged(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txtMontoIngreso.Text))
            {
                
            }
            else
            {
                txtDiferencia_ArqueoPendiente.Text = Convert.ToString(Convert.ToDouble(txtMontoIngreso.Text) - Convert.ToDouble(txtMontoDado.Text));
            }

        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (txtMontoIngreso.Text == "")
                MessageBox.Show("EL CAMPO NO PUEDE QUEDAR VACIO ");
            else
            {
                if (MessageBox.Show("¿Desae confirmar el monto recibido?\n" + txtMontoDado.Text + "\n Diferencia de : " + txtDiferencia_ArqueoPendiente.Text, "Sabor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Conexion c = new Conexion();
                    MessageBox.Show(c.IngresarArqueoPendiente(int.Parse(txtcod.Text), double.Parse(txtMontoIngreso.Text), dtpFechaFinal.Text));
                    MenuCajero mc = new MenuCajero();
                    mc.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Debe Cerrar el arqueo pendiente pra realizar alguna accion","Arqueo Pendiente",MessageBoxButtons.OK,MessageBoxIcon.Error);
                }
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            MenuCajero l = new MenuCajero();
            l.Show();
            this.Close();
            
        }

        private void dtpFechaIncial_ArqueoPendiente_ValueChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void ArqueoPendiente_Load(object sender, EventArgs e)
        {

        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            MenuCajero mc = new MenuCajero();
            this.Hide();
            mc.Show();
        }
    }
}
