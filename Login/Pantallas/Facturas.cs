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
    public partial class Facturas : Form
    {
        int TipoPago=1;
        public Facturas()
        {
            InitializeComponent();
            btnCancelar.Enabled = false;
            btnNuevaFactura.Enabled = true;
            btnAgregar.Enabled = false;
            btnTodo.Enabled = false;
            btnGuardar.Enabled = false;
            btnQuitar.Enabled = false;
            gbCampos.Enabled = false;
            gbOpciones.Enabled = false;
            chkDescuento.Checked = false;
        }



        private void cmbBusqueda_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void gbCampos_Enter(object sender, EventArgs e)
        {

        }

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Conexion c = new Conexion();

            if (txtBuscar.Text == "")
            {
                MessageBox.Show("Escribir el producto a buscar","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            else
            {
                c.BuscarProductoNom(dgvProductos, 2, txtBuscar.Text);
                txtBuscar.Focus();
            }
           
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            Conexion c = new Conexion();

            int tipo = c.BuscarTipoEmpleado(Compartir.Usuario);
            if(tipo==1)
            {
                MenuGerente Men = new MenuGerente();
                Men.Show();
                this.Close();
            }
            else
            {
                MenuCajero Menu = new MenuCajero();
                Menu.Show();
                this.Close();
            }
            
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            frmLogin l = new frmLogin();
            l.Show();
            this.Close();
        }
        private void btnAgregar_Click(object sender, EventArgs e)
        {

      

            if (dgvProductos.SelectedCells.Count > 0 )
            {
                if(txtCantidad.Text == "")
                {
                        epCantidad.SetError(txtCantidad, "Ingrese cantidad");
                }
                else
                {

                    dgv.Rows.Add();
                    int contfilas = dgv.Rows.Count - 1;
                    btnQuitar.Enabled = true;
                    btnGuardar.Enabled = true;
                    btnCancelar.Enabled = true;

                    dgv[0, contfilas].Value = dgvProductos.CurrentRow.Cells[0].Value.ToString();
                    dgv[1, contfilas].Value = dgvProductos.CurrentRow.Cells[1].Value.ToString();
                    dgv[2, contfilas].Value = txtCantidad.Text;

                    //Sumar columnas
                    double sum = 0;

                    for (int i = 0; i < dgv.RowCount; i++)
                    {
                        sum = sum + (double.Parse(dgv.Rows[i].Cells[1].Value.ToString()) * double.Parse(dgv.Rows[i].Cells[2].Value.ToString()));

                    }

                    txtSubtotal.Text = sum.ToString();
                }
                    
            }
            else 
            {
                MessageBox.Show("Buscar el Producto a Vender", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            txtCantidad.Text = "";
        }
        
        private void txtSubtotal_TextChanged(object sender, EventArgs e)
        {
            if(txtSubtotal.Text!="")
            {
                txtImpuesto.Text = Convert.ToString(double.Parse(txtSubtotal.Text) * 0.15);
            }
        }

        private void txtImpuesto_TextChanged(object sender, EventArgs e)
        {
            if(txtSubtotal.Text!="")
            {
                if(chkDescuento.Checked)
                {
                    txtDescuento.Text = Convert.ToString(double.Parse(txtSubtotal.Text) * 0.25);
                    txtTotal.Text = Convert.ToString(double.Parse(txtSubtotal.Text) + double.Parse(txtImpuesto.Text)-double.Parse(txtDescuento.Text));
                }
                else
                {
                    txtDescuento.Text = "";
                    txtTotal.Text = Convert.ToString(double.Parse(txtSubtotal.Text) + double.Parse(txtImpuesto.Text));
                }
            }
        }

        private void chkDescuento_CheckedChanged(object sender, EventArgs e)
        {
            if(chkDescuento.Checked)
            {
                double sum = 0;

                for (int i = 0; i < dgv.RowCount; i++)
                {
                    sum = sum + (double.Parse(dgv.Rows[i].Cells[1].Value.ToString()) * double.Parse(dgv.Rows[i].Cells[2].Value.ToString()));

                }

                txtSubtotal.Text = sum.ToString();

                if (txtSubtotal.Text != "")
                {
                        txtDescuento.Text = Convert.ToString(double.Parse(txtSubtotal.Text) * 0.25);
                        txtTotal.Text = Convert.ToString(double.Parse(txtSubtotal.Text) + double.Parse(txtImpuesto.Text) - double.Parse(txtDescuento.Text));
                }
            }
            else
            {
                double sum = 0;

                for (int i = 0; i < dgv.RowCount; i++)
                {
                    sum = sum + (double.Parse(dgv.Rows[i].Cells[1].Value.ToString()) * double.Parse(dgv.Rows[i].Cells[2].Value.ToString()));
                }

                txtSubtotal.Text = sum.ToString();

                if (txtSubtotal.Text != "")
                {
                    txtDescuento.Text = "";
                    txtTotal.Text = Convert.ToString(double.Parse(txtSubtotal.Text) + double.Parse(txtImpuesto.Text));

                }

            }
            
        }

        private void txtCantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
                Validar v = new Validar();
                v.NumeroSolamente(e);
            }


        private void txtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validacion v = new Validacion();
            v.SoloLetras(e);
        }

        private void btnNuevaFactura_Click(object sender, EventArgs e)
        {
            Conexion c = new Conexion();
            Compartir com = new Compartir();

            ///
            double guardar;
            Compartir.PrimCai = c.PrimerosCai();
            Compartir.RangoMaxCai = c.RMaxCai();
            Compartir.ActualCai = c.ActualCai();
            c.BuscarCodigoCAI(txtCAI);


            if (Compartir.ActualCai > Compartir.RangoMaxCai)
            {
                c.CaiActualizaRegi();
            }
            else
            {
                guardar = Compartir.ActualCai;
                guardar += 1;
                c.CaiActualizaRegi2(guardar);

            }
            lblCai.Text = String.Concat(Compartir.PrimCai, Compartir.ActualCai);
            txtNombreEmpleado.Text = c.BuscarCodigoUsuario(Compartir.Usuario);
            c.BuscarCodigoArqueo(txtArqueo);
 

            ///

            gbCampos.Enabled = true;
            gbOpciones.Enabled = true;
            btnRegresar.Enabled = false;
            btnSalir.Enabled = false;
            
            
            btnNuevaFactura.Enabled = false;
            btnAgregar.Enabled = true;
            btnTodo.Enabled = true;
          

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Conexion c = new Conexion();
            ///
            double guardar;
            guardar = Compartir.ActualCai;
            c.CaiActualizaRegi2(guardar);

            //


            btnCancelar.Enabled = false;
            btnNuevaFactura.Enabled = true;
            btnAgregar.Enabled = false;
            btnTodo.Enabled = false;
            btnGuardar.Enabled = false;
            btnQuitar.Enabled = false;
            btnRegresar.Enabled = true;
            btnSalir.Enabled = true;
            gbCampos.Enabled = false;
            gbOpciones.Enabled = false;
            lblCai.Text = null;
            txtNombreEmpleado.Text = null;
            txtArqueo.Text = null;
            txtBuscar.Text = null;
            txtCantidad.Text = null;
            txtSubtotal.Text = null;
            txtImpuesto.Text = null;
            txtDescuento.Text = null;
            txtTotal.Text = null;
          
            chkDescuento.Checked = false;
            

            dgv.Rows.Clear();
            dgvProductos.DataSource = null;




        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (dgv.RowCount > 0)
            {
                dgv.Rows.Remove(dgv.CurrentRow);
            }
            else
            {
                MessageBox.Show("ERROR! Buscar un registro para continuar proceso", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Conexion c = new Conexion();

            if (dgv.Rows.Count != 0)
            {
                if(c.EstadoArqueoPendiente() == 1)
                { 
                   

                    MessageBox.Show(c.AgregarResumenFactura(txtNombreEmpleado.Text, txtCAI.Text, txtArqueo.Text, TipoPago, lblCai.Text));



                    string nombreProducto = "";
                    double cantidad = 0;

                    double precio = 0;

                    foreach (DataGridViewRow row in dgv.Rows)
                    {

                        nombreProducto = row.Cells[0].Value.ToString();


                        precio = double.Parse((row.Cells[1].Value.ToString()));
                        cantidad = double.Parse(row.Cells[2].Value.ToString());


                        c.AgregarDetalleFactura(nombreProducto, precio, cantidad);

                    }

                    btnCancelar.Enabled = false;
                    btnNuevaFactura.Enabled = true;
                    btnAgregar.Enabled = false;
                    btnTodo.Enabled = false;
                    btnGuardar.Enabled = false;
                    btnQuitar.Enabled = false;
                    btnRegresar.Enabled = true;
                    btnSalir.Enabled = true;
                    gbCampos.Enabled = false;
                    gbOpciones.Enabled = false;
                    lblCai.Text = null;
                    txtBuscar.Text = null;
                    txtCantidad.Text = null;
                    txtSubtotal.Text = null;
                    txtImpuesto.Text = null;
                    txtDescuento.Text = null;
                    txtTotal.Text = null;

                    chkDescuento.Checked = false;
                    chkTarjeta.Checked = false;

                    dgv.Rows.Clear();
                    dgvProductos.DataSource = null;
                }
                else
                {
                    MessageBox.Show("ERROR! Se necesita un Arqueo Activo", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                epDGV.SetError(dgv, "Debe agregar un item");
            }  
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnTodo_Click(object sender, EventArgs e)
        {
            Conexion c = new Conexion();
            c.BuscarCombo(dgvProductos);
        }

        private void Facturas_Load(object sender, EventArgs e)
        {
            Conexion c = new Conexion();

        }

        private void chkTarjeta_CheckedChanged(object sender, EventArgs e)
        {
            if(chkTarjeta.Checked==true)
            {
                TipoPago = 2;
            }
            else
            {
                TipoPago = 1;
            }
            
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
