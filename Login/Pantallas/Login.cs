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
using System.Security.Cryptography;

namespace Login
{
    public partial class frmLogin : Form
    {
        string a;
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        int contador;
        public static string Llave = "jwey89e89ewhfo24";

        private void btnIngresar_Click(object sender, EventArgs e)
        {

            Conexion c = new Conexion();
            Encripcion encr = new Encripcion();

            Boolean salidaVal = ValidarEprovider();
            if (salidaVal)
            {
                if (contador == 3)
                {
                    MessageBox.Show(c.Bloqueo(txtUsuario.Text), "USUARIO BLOQUEADO", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

                else
                {
                    a = txtContrasenia.Text;
                    c.BuscarIntentos(txtIntentos, txtUsuario.Text);
                    //txtIntentos.Text = "0";

                    contador = int.Parse(txtIntentos.Text);


                    int resp;
                    int resp2;
                    int resp3;
                    int resp4;
                    int resp5;
                    int resp6;
                    int resp7;


                    resp = c.Estado(txtUsuario.Text, txtContrasenia.Text, "Primera Sesion");
                    resp2 = c.UsuarioRegistrado(txtUsuario.Text, a);

                    resp3 = c.Estado(txtUsuario.Text, a, "Bloqueado");
                    resp4 = c.Puesto(txtUsuario.Text, a, "Gerente");
                    resp5 = c.Puesto(txtUsuario.Text, a, "Cajero");
                    resp6 = c.EstadoArqueoPendiente();
                    resp7 = c.EstadoArqueoDenegado();

                    if (resp == 1)
                    {
                        Compartir.ContraseñaPrimeraSesion = txtContrasenia.Text;
                        Compartir.UsuarioPrimeraSesion = txtUsuario.Text;
                        PrimerLogin PriL = new PrimerLogin();
                        PriL.Show();
                        this.Hide();
                    }

                    else if (resp3 == 1)
                    {
                        MessageBox.Show("Usuario Bloqueado, Consultar al Gerente.", "Bloqueado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtUsuario.Text = "";
                        txtContrasenia.Text = "";
                        txtIntentos.Text = "0";
                       // contador = 0;
                        txtUsuario.Focus();
                    }
                    else if (resp2 == 0)
                    {
                        //---------------------------------------------------------------------------------------esto
                        int existe;
                        existe = c.UsuarioExistente(txtUsuario.Text);

                        if (existe == 0)
                        {

                            MessageBox.Show("Usuario no valido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtUsuario.Text = "";
                            txtContrasenia.Text = "";
                            txtIntentos.Text = "0";
                            //contador = 0;
                            txtUsuario.Focus();
                        }
                        else if (existe == 1)
                        {
                            if (contador >= 3)
                            {
                                MessageBox.Show("Usuario Bloqueado, Consultar al Gerente.", "Bloqueado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                txtUsuario.Text = "";
                                txtContrasenia.Text = "";
                                txtIntentos.Text = "0";
                                //contador = 0;
                                txtUsuario.Focus();
                            }
                            else
                            {

                                contador++;
                                c.GuardarIntentos(Convert.ToString(contador), txtUsuario.Text);
                                //c.Add_intentos(contador);
                                MessageBox.Show("Contraseña incorrecta", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                txtUsuario.Text = "";
                                txtContrasenia.Text = "";
                                txtIntentos.Text = "0";
                                txtUsuario.Focus();
                            }

                        }


                    }
                    else if (resp4 == 1)
                    {
                        if (resp7 == 1)
                        {

                            MessageBox.Show("Cajero denego el monto recibido, por favor modificar", "Arqueo Denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            this.Hide();
                            AbrirArqueo ap = new AbrirArqueo();
                            ap.Show();
                        }
                        else
                        {
                            c.ReinicioIntentos(txtUsuario.Text);
                            Compartir.Usuario = txtUsuario.Text;
                            MenuGerente men = new MenuGerente();
                            men.Show();
                            this.Hide();
                        }

                    }

                    else if (resp5 == 1 && resp6 == 0)
                    {
                        int estado = c.BusquedaEstadoArqueo();

                        if (estado == 1)
                        {
                            Compartir.Usuario = txtUsuario.Text;
                            ConfirmarNuevoArqueo CNA = new ConfirmarNuevoArqueo();
                            MessageBox.Show("Confirmacion de Monto Recibido", "Confirmar Arqueo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            this.Hide();
                            CNA.Show();
                        }
                        else if (resp7 == 1)
                        {

                            MessageBox.Show("Comunicarse con en Gerente,Monto Recibido Denegado", "Arqueo Denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        }
                        else
                        {
                            c.ReinicioIntentos(txtUsuario.Text);
                            Compartir.Usuario = txtUsuario.Text;
                            MenuCajero menc = new MenuCajero();
                            menc.Show();
                            this.Hide();

                        }

                    }
                    else if (resp6 == 1)
                    {
                        Compartir.Usuario = txtUsuario.Text;
                        MenuCajero men = new MenuCajero();
                        men.Show();
                        men.Hide();
                        MessageBox.Show("Tiene un arqueo pendiente, hacer el cierre de arqueo.", "Arqueo Pendiente", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        ArqueoPendiente ar = new ArqueoPendiente();
                        ar.Show();


                    }
                }


            }
            else if (txtUsuario.Text != "")
            {
                BorrarEProviderU();
            }
            else if (txtContrasenia.Text != "")
            {
                BorrarEProviderc();
            }
           
        }
        private bool ValidarEprovider()
        {
            bool ok = true;
            if (txtUsuario.Text == "")
            {
                epLogin.SetError(txtUsuario, "Ingrese Su Nombre deUsuario");
                ok = false;
            }
            if (txtContrasenia.Text == "")
            {
                epLogin.SetError(txtContrasenia, "Ingrese la contraseña");
                ok = false;
            }
            return ok;
        }
        private void BorrarEProviderU()
        {
            epLogin.SetError(txtUsuario, "");
            
        }
        private void BorrarEProviderc()
        {
           
            epLogin.SetError(txtContrasenia, "");
        }
        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtContrasenia_TextChanged(object sender, EventArgs e)
        {
            txtContrasenia.PasswordChar = '*';
        }

        private void txtContrasenia_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validacion val = new Validacion();
            val.SoloLetrasNumeros(e);
        }

        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validacion val = new Validacion();
            val.TodoMEspacio(e);
        }

        private void txtUsuario_MouseDown(object sender, MouseEventArgs e)
        {
            Clipboard.Clear();
        }

        private void txtContrasenia_MouseDown(object sender, MouseEventArgs e)
        {
            Clipboard.Clear();
        }

        private void lOlvidado_Click(object sender, EventArgs e)
        {
            int cod = 0;

            Conexion c = new Conexion();
            cod = c.EstadoPrimerLogin(txtUsuario.Text);

            if (cod == 1)
            {
                MessageBox.Show("Opcion No Validad");
            }
            else
            {
                PreguntaSeguridad ps = new PreguntaSeguridad();
                ps.Show();
                this.Hide();
            }

        }
    }
}
