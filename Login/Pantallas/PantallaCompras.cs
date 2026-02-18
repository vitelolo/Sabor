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
    public partial class PantallaCompras : Form
    {
        public PantallaCompras()
        {
            InitializeComponent();
            btnAgregar.Enabled = true;
            btnEliminar.Enabled = true;
            btnModificar.Enabled = true;
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void btnTodo_Click(object sender, EventArgs e)
        {
            Conexion c = new Conexion();
            c.VisualizarFacturas(dgv);
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Conexion c = new Conexion();
            
            if (cmbBusqueda.SelectedIndex == 0 && txtBuscar.Text!=null)
            {
                if (string.IsNullOrEmpty(txtBuscar.Text))
                {
                    //txtBuscar.Text = "0";
                    btnAgregar.Enabled = true;
                    btnEliminar.Enabled = true;
                    btnModificar.Enabled = true;
                    c.VisualizarFacturas(dgv);
                }
                else if(txtBuscar.Text!=null)
                {
                    btnAgregar.Enabled = true;
                    btnEliminar.Enabled = true;
                    btnModificar.Enabled = true;
                    c.Buscar_Factura_Codigo(dgv, Convert.ToDouble(txtBuscar.Text));
                    txtBuscar.Focus();
                }
            }
            else if (cmbBusqueda.SelectedIndex == 1)
            {
                c.Buscar_Factura_Nombre(dgv, txtBuscar.Text);
                btnAgregar.Enabled = true;
                btnEliminar.Enabled = true;
                btnModificar.Enabled = true;
                txtBuscar.Focus();
            }

            else
            {
                MessageBox.Show("Seleccione una opción");
                c.VisualizarFacturas(dgv);
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Conexion c = new Conexion();
           

            if (dgv.RowCount > 0)
            {
                if (MessageBox.Show("¿Desea eliminar a este Producto?\n" + dgv.CurrentRow.Cells[1].Value.ToString(), "Sabor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    MessageBox.Show(c.EliminarFactura(Convert.ToInt32( dgv.CurrentRow.Cells[0].Value)));
                }

            }
            else
            {
                MessageBox.Show("ERROR! Buscar un registro para continuar proceso", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBuscar.Text))
            {
                btnBuscar.Enabled = false;
            }
            else
                btnBuscar.Enabled = true;
        }

        private void txtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            btnBuscar.Enabled = true;
            if (txtBuscar.Text == null)
            {
                Conexion c = new Conexion();
                c.VisualizarFacturas(dgv);
            }
            if (cmbBusqueda.SelectedIndex == 0)
            {
                Validacion v = new Validacion();
                v.NumerosSOLAMENTE(e);
            }
            else
            {
                Validacion v = new Validacion();
                v.SoloLetras(e);
            }
        }

        private void cmbBusqueda_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBusqueda.SelectedIndex == 0 || cmbBusqueda.SelectedIndex == 1)
                txtBuscar.Enabled = true;

        }

        private void cmbBusqueda_SelectionChangeCommitted(object sender, EventArgs e)
        {
            txtBuscar.Clear();
        }

        private void txtCodigo_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validacion v = new Validacion();
            v.NumerosSOLAMENTE(e);
        }

        private void txtPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {

            Validacion val = new Validacion();
            val.NumerosSOLAMENTE(e);
        }

        private void txtCan_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validacion v = new Validacion();
            v.NumerosSOLAMENTE(e);
        }

        private void cmbProveedor_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void PantallaCompras_Load(object sender, EventArgs e)
        {
            Conexion c = new Conexion();
            c.LlenarcmbProveedores(cmbProveedor);
            c.LlenarcmbTipoPago(cmbTipo);
            c.LlenarcmbProducto(cmbProducto);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void cmbImpuesto_SelectedIndexChanged(object sender, EventArgs e)
        {
                    }

        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            int existe;
            
            if (txtCodigo.Text == "" || txtCodigo.Enabled == true)
            {
                Conexion c = new Conexion();

                if (string.IsNullOrEmpty(txtCodigo.Text))
                {
                    errorCodigo.SetError(txtCodigo, "Ingresar el codigo de Factura");
                }
                else if (string.IsNullOrEmpty(dtpFechaI.Text))
                {
                    errorFecha.SetError(dtpFechaI, "Ingresar la fecha de la Factura");
                }
                else if (string.IsNullOrEmpty(cmbProveedor.Text))
                {
                    errorProveedor.SetError(cmbProveedor, "Seleccionar el proveedor");
                }
                else if (string.IsNullOrEmpty(cmbProducto.Text))
                {
                    errorProducto.SetError(cmbProducto, "Seleccionar el producto");
                }
                else if (string.IsNullOrEmpty(cmbTipo.Text))
                {
                    errorTipoPago.SetError(cmbTipo, "Seleccionar el Tipo de Pago");
                }
                else if (string.IsNullOrEmpty(txtPrecio.Text))
                {
                    errorPrecio.SetError(txtPrecio, "Ingresar el precio");
                }
                else if (string.IsNullOrEmpty(txtCan.Text))
                {
                    errorCantidad.SetError(txtCan, "Ingresar la cantidad");
                }
                else
                {
                    existe = c.ValidarFacturaCod(Convert.ToInt32(txtCodigo.Text));
                    if (existe == 0)
                    {
                        errorCodigo.Clear();
                        errorFecha.Clear();
                        errorProveedor.Clear();
                        errorProducto.Clear();
                        errorTipoPago.Clear();
                        errorPrecio.Clear();
                        errorCantidad.Clear();

                        int codProveedor = c.CodigoProveedor(cmbProveedor.Text);
                        int codPro = c.CodigoProducto(cmbProducto.Text);
                        int codPago = c.CodigoTipoPago(cmbTipo.Text);
                       
                        DateTime fecha;
                        DateTime.TryParse(dtpFechaI.Text, out fecha);
                        c.agregar_FacturaCompra(int.Parse(txtCodigo.Text), fecha, codPago,codProveedor);
                        MessageBox.Show(c.Agregar_FacturaCompraDetalle(int.Parse(txtCodigo.Text), codPro, float.Parse(txtPrecio.Text), int.Parse(txtCan.Text)));
                        
                        cmbProducto.Text = null;
                        txtPrecio.Text = null;
                        txtCan.Text = null;
                        txtCodigo.Text = null;
                        cmbProveedor.Text = null;
                        cmbTipo.Text = null;
                     
                        cmbProducto.Enabled = false;
                        txtCodigo.Enabled = false;
                        cmbProveedor.Enabled = false;
                        cmbTipo.Enabled = false;
                        txtPrecio.Enabled = false;
                        txtCan.Enabled = false;
                        dtpFechaI.Enabled = false;
                        btnCancelar.Enabled = false;
                        btnTodo.Enabled = true;
                        btnAgregar.Enabled = true;
                        btnBuscar.Enabled = true;
                        btnEliminar.Enabled = true;
                        btnModificar.Enabled = true;
                        txtBuscar.Enabled = true;
                        cmbBusqueda.Enabled = true;
                        btnGuardar.Enabled = false;
                    }
                    else if (existe == 1)
                    {

                        errorCodigo.SetError(txtCodigo, "Codigo de Factura ya existe");
                    }

                }  
            }
            else
            {
                Conexion c = new Conexion();
                if (string.IsNullOrEmpty(dtpFechaI.Text))
                {
                    errorFecha.SetError(dtpFechaI, "Ingresar la fecha de la Factura");
                }
                else if (string.IsNullOrEmpty(cmbProveedor.Text))
                {
                    errorProveedor.SetError(cmbProveedor, "Seleccionar el proveedor");
                }
                else if (string.IsNullOrEmpty(cmbProducto.Text))
                {
                    errorProducto.SetError(cmbProducto, "Seleccionar el producto");
                }
                else if (string.IsNullOrEmpty(cmbTipo.Text))
                {
                    errorTipoPago.SetError(cmbTipo, "Seleccionar el Tipo de Pago");
                }
                else if (string.IsNullOrEmpty(txtPrecio.Text))
                {
                    errorPrecio.SetError(txtPrecio, "Ingresar el precio");
                }
                else if (string.IsNullOrEmpty(txtCan.Text))
                {
                    errorCantidad.SetError(txtCan, "Ingresar la cantidad");
                }
                else
                {
                    int cod = c.CodigoProducto(cmbProducto.Text);
                    int codTipoP = c.CodigoTipoPago(cmbTipo.Text);
                    int codProveedor = c.CodigoProveedor(cmbProveedor.Text);

                    errorFecha.Clear();
                    errorProveedor.Clear();
                    errorProducto.Clear();
                    errorTipoPago.Clear();
                    errorPrecio.Clear();
                    errorCantidad.Clear();

                    MessageBox.Show(dtpFechaI.Text + " "  + codTipoP.ToString()+ " " + codProveedor.ToString()+ " " + txtCodigo.Text);
                    c.ModificarResumenFactura(Convert.ToDateTime(dtpFechaI.Text),codTipoP,codProveedor,Convert.ToInt32(txtCodigo.Text));
                    MessageBox.Show(c.ModificarDetalleFactura(Convert.ToDouble(txtPrecio.Text),Convert.ToInt32(txtCan.Text), Convert.ToInt32(txtCodigo.Text),cod));
               
                    cmbProducto.Text = null;
                    txtPrecio.Text = null;
                    txtCan.Text = null;
                    txtCodigo.Text = null;
                    cmbProveedor.Text = null;
                    cmbTipo.Text = null;
            
                    cmbProducto.Enabled = false;
                    txtCodigo.Enabled = false;
                    cmbProveedor.Enabled = false;
                    cmbTipo.Enabled = false;
                    txtPrecio.Enabled = false;
                    txtCan.Enabled = false;
                    btnCancelar.Enabled = false;
                    btnTodo.Enabled = true;
                    btnGuardar.Enabled = false;
                    btnTodo.Enabled = true;
                    btnAgregar.Enabled = true;
                    btnBuscar.Enabled = true;
                    btnEliminar.Enabled = true;
                    btnModificar.Enabled = true;
                    txtBuscar.Enabled = true;
                    cmbBusqueda.Enabled = true;
                }
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            Conexion c = new Conexion();

            if (dgv.RowCount > 0)
            {
                btnTodo.Enabled = false;
                btnEliminar.Enabled = false;
                btnAgregar.Enabled = false;
                btnModificar.Enabled = false;
                txtBuscar.Enabled = false;
                cmbBusqueda.Enabled = false;
                txtCodigo.Enabled = false;
                cmbProveedor.Enabled = true;
                cmbTipo.Enabled = true;
                txtPrecio.Enabled = true;
                txtCan.Enabled = true;
                btnCancelar.Enabled = true;
                btnGuardar.Enabled = true;
                btnTodo.Enabled = false;
                cmbProducto.Enabled = true;
                dtpFechaI.Enabled = true;

                txtCodigo.Text = dgv.CurrentRow.Cells[0].Value.ToString();
                cmbProducto.Text = dgv.CurrentRow.Cells[3].Value.ToString();
                txtPrecio.Text = dgv.CurrentRow.Cells[5].Value.ToString();
                txtCan.Text = dgv.CurrentRow.Cells[6].Value.ToString();
                cmbProveedor.Text = dgv.CurrentRow.Cells[4].Value.ToString();
                cmbTipo.Text = dgv.CurrentRow.Cells[2].Value.ToString();
                dtpFechaI.Text = dgv.CurrentRow.Cells[1].Value.ToString();
              
            }
            else
            {
                MessageBox.Show("ERROR! Buscar un registro para continuar proceso", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            cmbProducto.Text = null;
            txtPrecio.Text = null;
            txtCan.Text = null;
            txtCodigo.Text = null;
            cmbProveedor.Text = null;
            cmbTipo.Text = null;
            dtpFechaI.Text = null;

            txtCodigo.Enabled = false;
            cmbProveedor.Enabled = false;
            cmbTipo.Enabled = false;
            txtPrecio.Enabled = false;
            txtCan.Enabled = false;
            cmbProducto.Enabled = false;
            dtpFechaI.Enabled = false;
            btnCancelar.Enabled = false;
            btnGuardar.Enabled = false;
            btnTodo.Enabled = true;
            btnAgregar.Enabled = true;
            btnBuscar.Enabled = true;
            btnEliminar.Enabled = true;
            btnModificar.Enabled = true;
            txtBuscar.Enabled = true;
            cmbBusqueda.Enabled = true;

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            txtCodigo.Enabled = true;
            cmbProducto.Enabled = true;
            cmbProveedor.Enabled = true;
            cmbTipo.Enabled = true;
            txtPrecio.Enabled = true;
            txtCan.Enabled = true;
            btnCancelar.Enabled = true;
            btnGuardar.Enabled = true;
            btnTodo.Enabled = false;
            btnAgregar.Enabled = false;
            btnEliminar.Enabled = false;
            btnModificar.Enabled = false;
            dtpFechaI.Enabled = true;
            cmbBusqueda.Enabled = false;
        }

        private void txtpro_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbProducto_SelectionChangeCommitted(object sender, EventArgs e)
        {
            
        }

        private void txtCodProM_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPrecio_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            MenuGerente mg = new MenuGerente();
            mg.Show();
            this.Hide();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            frmLogin log = new frmLogin();
            log.Show();
            this.Hide();
        }
    }
}

