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
    public partial class PrimerLogin : Form
    {
        Conexion c = new Conexion();
        public static string Llave = "jwey89e89ewhfo24";
        public PrimerLogin()
        {
            InitializeComponent();
            c.IdEmpleado(Compartir.UsuarioPrimeraSesion, textId);
            Compartir.id = double.Parse(textId.Text);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        double codP1;
        double codP2;
        double codP3;
        string a;
        string b;
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Encripcion encr = new Encripcion();
            a = txtContrasenia.Text;
            

            b = txtVerificar.Text;
            
            
            int cod4;
            cod4 = c.ValidarUsuario(txtUsuario.Text);


            if (txtUsuario.Text == "")
            {
                errorProvider1.Clear();
                errorProvider1.SetError(txtUsuario, "LLenar todos los campos");
            }

            else if (cod4 == 1)
            {
                errorProvider1.Clear();
                errorProvider1.SetError(txtUsuario, "El Usuario ya existe");
            }

           else if (txtContrasenia.Text == "")
            {
                errorProvider1.Clear();
                errorProvider1.SetError(txtContrasenia, "LLenar campo contraseña");
            }

            else if (txtVerificar.Text == "")
            {
                errorProvider1.Clear();
                errorProvider1.SetError(txtVerificar, "Llenar campo verificación");
            }

            else if (txtVerificar.Text != txtContrasenia.Text)
            {
                errorProvider1.Clear();
                errorProvider1.SetError(txtVerificar, "Las contraseñas no coinciden");
            }

            else if (string.IsNullOrEmpty(cmbPregunta1.Text))
            {
                errorProvider1.Clear();
                errorProvider1.SetError(cmbPregunta1, "Seleccionar una pregunta");
            }

            else if (txtRespuesta1.Text == "")
            {
                errorProvider1.Clear();
                errorProvider1.SetError(txtRespuesta1,"Ingrese la respuesta de la primera pregunta");
            }

            else if (string.IsNullOrEmpty(cmbPregunta2.Text))
            {
                errorProvider1.Clear();
                errorProvider1.SetError(cmbPregunta2, "Seleccionar una pregunta");
            }

            else if (txtRespuesta2.Text == "")
            {
                errorProvider1.Clear();
                errorProvider1.SetError(txtRespuesta2,"Ingrese la respuesta de la segunda pregunta");
            }

            else if (string.IsNullOrEmpty(cmbPregunta3.Text))
            {
                errorProvider1.Clear();
                errorProvider1.SetError(cmbPregunta3, "Seleccionar una pregunta");
            }

            else if (txtRespuesta3.Text == "")
            {
                errorProvider1.Clear();
                errorProvider1.SetError(txtRespuesta3,"Ingrese la respuesta de la tercera pregunta");
            }            
           
            else if (cmbPregunta2.Text == cmbPregunta1.Text || cmbPregunta1.Text == cmbPregunta3.Text || cmbPregunta2.Text == cmbPregunta3.Text)
            {
                errorProvider1.Clear();
                errorProvider1.SetError(cmbPregunta1, "Pregunta repetida seleccione una pregunta diferente");
            }
            else
            {
                Conexion c = new Conexion();
                MessageBox.Show(c.PrimerLogin(Compartir.ContraseñaPrimeraSesion, Compartir.UsuarioPrimeraSesion, txtUsuario.Text, a));                
                frmLogin l = new frmLogin();
                l.Show();
                this.Close();                
                errorProvider1.Clear();

            }
                 
                 
        }

        private void txtContrasenia_TextChanged(object sender, EventArgs e)
        {
            txtContrasenia.PasswordChar = '*';
        }

        private void txtVerificar_TextChanged(object sender, EventArgs e)
        {
            txtVerificar.PasswordChar = '*';
        }

        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validacion val = new Validacion();
            val.TodoMEspacio(e);
        }

        private void txtContrasenia_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validacion val = new Validacion();
            val.SoloLetrasNumeros(e);
        }

        private void txtVerificar_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validacion val = new Validacion();
            val.SoloLetrasNumeros(e);
        }

        private void txtRespuesta1_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validacion val = new Validacion();
            val.SoloLetrasNumerosSepa(e);
        }

        private void txtRespuesta2_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validacion val = new Validacion();
            val.SoloLetrasNumerosSepa(e);
        }

        private void txtRespuesta3_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validacion val = new Validacion();
            val.SoloLetrasNumerosSepa(e);
        }

        private void cmbPregunta1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPregunta1.SelectedIndex==0)
            {
                codP1 = 1;

            }

            else if (cmbPregunta1.SelectedIndex == 1)
            {
                codP1 = 2;

            }

            else if (cmbPregunta1.SelectedIndex == 2)
            {
                codP1 = 3;

            }
            else if (cmbPregunta1.SelectedIndex == 3)
            {
                codP1 = 4;

            }
            else if (cmbPregunta1.SelectedIndex == 4)
            {
                codP1 = 5;

            }
            else if (cmbPregunta1.SelectedIndex == 5)
            {
                codP1 = 6;

            }
            else if (cmbPregunta1.SelectedIndex == 6)
            {
                codP1 = 7;

            }
            else if (cmbPregunta1.SelectedIndex == 7)
            {
                codP1 = 8;

            }
        }
        

        private void cmbPregunta2_SelectedIndexChanged(object sender, EventArgs e)
        {


            if (cmbPregunta2.SelectedIndex == 0)
            {
                codP2 = 1;

            }

            else if (cmbPregunta2.SelectedIndex == 1)
            {
                codP2 = 2;

            }

            else if (cmbPregunta2.SelectedIndex == 2)
            {
                codP2 = 3;

            }
            else if (cmbPregunta2.SelectedIndex == 3)
            {
                codP2 = 4;

            }
            else if (cmbPregunta2.SelectedIndex == 4)
            {
                codP2 = 5;

            }
            else if (cmbPregunta2.SelectedIndex == 5)
            {
                codP2 = 6;

            }
            else if (cmbPregunta2.SelectedIndex == 6)
            {
                codP2 = 7;

            }
            else if (cmbPregunta2.SelectedIndex == 7)
            {
                codP2 = 8;

            }
        }

        private void cmbPregunta3_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cmbPregunta3.SelectedIndex == 0)
            {
                codP3 = 1;

            }

            else if (cmbPregunta3.SelectedIndex == 1)
            {
                codP3 = 2;

            }

            else if (cmbPregunta3.SelectedIndex == 2)
            {
                codP3 = 3;

            }
            else if (cmbPregunta3.SelectedIndex == 3)
            {
                codP3 = 4;

            }
            else if (cmbPregunta3.SelectedIndex == 4)
            {
                codP3 = 5;

            }
            else if (cmbPregunta3.SelectedIndex == 5)
            {
                codP3 = 6;

            }
            else if (cmbPregunta3.SelectedIndex == 6)
            {
                codP3 = 7;

            }
            else if (cmbPregunta3.SelectedIndex == 7)
            {
                codP3 = 8;

            }
        }
    }
}
