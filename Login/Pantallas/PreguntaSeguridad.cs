using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Security.Cryptography;
using Sabor;

namespace Login
{
    public partial class PreguntaSeguridad : Form
    {
        public PreguntaSeguridad()
        {
            InitializeComponent();
            btnI2.Visible = false;
        }

        string usuario;
        int cod1;
        public static string Llave = "jwey89e89ewhfo24";
        private void btnIngresar2_Click(object sender, EventArgs e)
        {

            int r1 = 0;

            Conexion c = new Conexion();
            r1 = c.RespuestasCorrectas(Convert.ToDouble(text2.Text), Convert.ToDouble(cod1), txtRespuesta1.Text);
           

            if (r1 == 0)
            {
                errorProvider2.SetError(txtRespuesta1,"Respuestas Incorrectas");
            }
            else if(string.IsNullOrEmpty(cmbPregunta1.Text))
            {
                errorProvider2.Clear();
                errorProvider3.SetError(cmbPregunta1,"Seleccionar una pregunta");
            }
            else
            {
                errorProvider3.Clear();
                l1.Text = "Nueva Contraseña:";
                gbPreguntas.Visible = false;
                btnIngresar1.Visible = false;
                btnI2.Visible = true;
                txtUsuario.Text = "";
            }
        }

        private void btnIngresar1_Click(object sender, EventArgs e)
        {
            Conexion c = new Conexion();
            int resp = 1;
            resp = c.ValidarUsuario(txtUsuario.Text);
            if(resp==0)
            {
                errorProvider1.SetError(txtUsuario,"Usuario no Existe");
                txtUsuario.Text = "";
                txtUsuario.Focus();
            }
            else
            {
                errorProvider1.Clear();
                gbPreguntas.Enabled = true;
                c.Bloqueo(txtUsuario.Text);
                c.IdEmpleado(txtUsuario.Text, text2);
                usuario = txtUsuario.Text;
            }
           
        }

        private void cmbPregunta1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPregunta1.Text == "¿Cuál es el nombre de tu mascota?")
            {
                cod1 = 1;
            }

            if (cmbPregunta1.Text == "¿Cuál es el nombre de tu mejor amig@?")
            {
                cod1 = 2;
            }

            if (cmbPregunta1.Text == "¿Cuál es el nombre de tu primer colegio?")
            {
                cod1 = 3;
            }

            if (cmbPregunta1.Text == "¿Cual es tu cancion preferida?")
            {
                cod1 = 4;

            }
            if (cmbPregunta1.Text == "¿Cual es tu apodo?")
            {
                cod1 = 5;

            }
            if (cmbPregunta1.Text == "¿Cual es tu deporte preferido?")
            {
                cod1 = 6;

            }
            if (cmbPregunta1.Text == "¿Cual es el segundo nombre de padre?")
            {
                cod1 = 7;

            }
            if (cmbPregunta1.Text == "¿Cual es tu ciudad de nacimiento?")
            {
                cod1 = 8;

            }
        }
        string a;
        private void btnI2_Click(object sender, EventArgs e)
        {
            Conexion c = new Conexion();
            Encripcion encr = new Encripcion();
            a = txtUsuario.Text;

            MessageBox.Show(c.CambioPass(usuario, a));

            frmLogin l = new frmLogin();
            l.Show();
            this.Close();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            frmLogin lo = new frmLogin();
            lo.Show();
            this.Close();
        }

        private void txtRespuesta1_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validacion val = new Validacion();
            val.SoloLetrasYEspacios(e);
        }

        private void txtRespuesta1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
