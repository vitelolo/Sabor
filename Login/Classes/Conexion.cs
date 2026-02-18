using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Security.Cryptography;

namespace Sabor
{
    public class Conexion
    {
        SqlConnection cn =  new SqlConnection("Data Source=ALEJANDRO-PC;Initial Catalog=Sabor;Integrated Security=True");
        SqlCommand cmd;
        SqlDataReader dr;
        SqlDataAdapter da;
        DataTable dt;

        public int UsuarioRegistrado(string id, string pass)
        {
      
            int contador = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("Select Nombre_Usuario, Contraseña from Empleados where Nombre_Usuario = '" + id + "' and PWDCOMPARE('"+ pass +"', Contraseña) = 1", cn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    contador++;
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo consultar bien: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return contador;

        }
        public int Estado(string id, string pass, string estad)
        {

            int contador = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("select Nombre_Usuario ,Contraseña, Nombre_Estado from[dbo].[Empleados] A inner join[dbo].[Estado] B on a.Codigo_Estado = b.Codigo_Estado where Nombre_Usuario = '" + id + "' and Nombre_Estado = '"+estad+"' ", cn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    contador++;
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo consultar bien: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return contador;

        }

        public int Puesto(string id, string pass, string puesto)
        {
            int contador = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("select Nombre_Usuario, Contraseña, Nombre_Puesto from[dbo].[Empleados] A inner join[dbo].[Puestos] B on a.Codigo_Puesto = b.Codigo_Puesto where Nombre_Usuario = '" + id + "' and Nombre_Puesto = '" + puesto + "' ", cn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    contador++;
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo consultar bien: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return contador;
        }


        public string PrimerLogin (string ppass, string pusuario, string usuario, string contraseña)
        {
            string salida = "Agregado exitosamente";

            try
            {
                cn.Open();
                cmd = new SqlCommand("Update Empleados set Nombre_Usuario= '" + usuario + "' ,Contraseña= PWDENCRYPT('"+ contraseña + "'), Codigo_Estado='2' where Nombre_Usuario = '" + pusuario + "' and PWDCOMPARE('" + ppass + "', Contraseña) = 1 ", cn);
                cmd.ExecuteNonQuery();
            }

            catch (Exception ex)
            {
                salida = "Proceso Denegado\n" + ex.ToString();
            }
            
            finally
            {
                cn.Close();
            }
            return salida;
        }
        public string BuscarIntentos(TextBox txtIntentos, string usuario)
        {
            string salida = "Exito";

            try
            {
                cn.Open();
                cmd = new SqlCommand("SELECT Intentos FROM Empleados WHERE Nombre_Usuario =  '" + usuario + "' ", cn);
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtIntentos.Text = dr["Intentos"].ToString();

                }
                dr.Close();
            }
            catch (Exception ex)
            {
                salida =ex.ToString();
            }
            finally
            {
                cn.Close();
            }
            return salida;
        }

        public int UsuarioExistente(string id)
        {

            int contador = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("Select Nombre_Usuario from Empleados where Nombre_Usuario = '" + id + "' ", cn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    contador++;
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo consultar bien: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return contador;

        }

        public int EmUsuarioExistente(string id)
        {

            int contador = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("Select Nombre_Usuario from Empleados where Nombre_Usuario = '" + id + "' ", cn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    contador++;
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo consultar bien: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return contador;

        }

        public int ProductoExistente(string id)
        {

            int contador = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("Select Nombre_Producto from Inventario_Productos where Nombre_Producto = '" + id + "' ", cn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    contador++;
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo consultar bien: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return contador;

        }

        public void GuardarIntentos(string intentos, string usuario)
        {


            try
            {
                cn.Open();
                cmd = new SqlCommand("UPDATE Empleados SET Intentos = " + intentos + " WHERE Nombre_Usuario = '" + usuario + "' ", cn);
                dr = cmd.ExecuteReader();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                cn.Close();
            }

        }

        public void ReinicioIntentos(string usuario)
        {

            try
            {
                cn.Open();
                cmd = new SqlCommand("UPDATE Empleados SET Intentos = 0 WHERE Nombre_Usuario = '" + usuario + "' ", cn);
                dr = cmd.ExecuteReader();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                cn.Close();
            }

        }
        public string Bloqueo(string usuario)
        {
            string salida= "El Usuario se enceuntra bloqueado, por favor abocarse con el gerente.";

            try
            {
                cn.Open();
                cmd = new SqlCommand("Update Empleados set Codigo_Estado='4' where Nombre_Usuario = '" + usuario + "' ",cn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                salida = "Proceso Denegado\n" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }

            return salida;
            
        }
        public string IngresarRespuestas(double id, double idpregunta, string respuesta) //Este metodo de clase sirve para ingresar la imagen que el usuario selecciono en la base de datos
        {

            string salida = "agregada exitosamente";

            try
            {
                cn.Open();
                cmd = new SqlCommand("Insert into Respuestas(Codigo_Empleado, Codigo_Pregunta, Respuesta) VALUES (" + id + "," + idpregunta + ",'" + respuesta + "') ", cn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                salida = "No se inserto imagen: " + ex.ToString();
            }
            finally
            {
                cn.Close();
            }

            return salida;
        }
        public string IdEmpleado(string usuario, TextBox textId)
        {
            string salida = "";

            try
            {
                cn.Open();
                cmd = new SqlCommand("Select Codigo_Empleado from Empleados where Nombre_Usuario = '" + usuario + "'", cn);
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    textId.Text = dr["Codigo_Empleado"].ToString();
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                salida = ex.ToString();
            }
            finally
            {
                cn.Close();
            }
            return salida;
        }
        public string CambioPass(string usuario, string contraseña)
        {
            string salida = "Agregado exitosamente";

            try
            {
                cn.Open();
                cmd = new SqlCommand("Update Empleados set Contraseña= PWDENCRYPT('" + contraseña + "'), Codigo_Estado='2' where Nombre_Usuario = '" + usuario + "' ", cn);
                cmd.ExecuteNonQuery();
            }

            catch (Exception ex)
            {
                salida = "Proceso Denegado\n" + ex.ToString();
            }

            finally
            {
                cn.Close();
            }
            return salida;
        }
        public int RespuestasCorrectas(double id, double pregunta, string respuesta)
        {

            int contador = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("select * from Respuestas  where Codigo_Empleado =" + id + " and Codigo_Pregunta =" + pregunta + " and Respuesta = '" + respuesta + "'", cn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    contador++;
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo consultar bien: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return contador;

        }
        public int EstadoPrimerLogin(string usuario)
        {

            int contador = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("select * from Empleados  where Nombre_Usuario= '"+usuario+"' and Codigo_Estado = "+1+" ", cn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    contador++;
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo consultar bien: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return contador;

        }
        public int ValidarUsuario(string user)
        {
            int cont = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("(Select * from Empleados where Nombre_Usuario = '" + user + "')", cn);
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    cont++;
                }
                dr.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado\n" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return cont;
        }
        public void CantidadFilas(TextBox txtRows)
        {
            //Esta funcion sirve para consultar la cantidad de registros que tienen productos escasos 

            try
            {
                cn.Open();

                cmd = new SqlCommand("select count(*) from Inventario_Productos where Cantidad_Minima > Cantidad_Producto and Codigo_Estado = '"+2+"' ", cn);

                txtRows.Text = Convert.ToString(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                MessageBox.Show("No existen registros: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
             
        }
        public int EstadoArqueoPendiente()
        {

            int contador = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("select * from Arqueo where Codigo_Estado = " + 5 + "", cn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    contador++;
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo consultar bien: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return contador;

        }
        public int EstadoArqueoDenegado()
        {

            int contador = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("select * from Arqueo where Codigo_Estado = " + 7 + "", cn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    contador++;
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo consultar bien: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return contador;

        }
        public string LlenarArquePendiente(DateTimePicker fechaI,TextBox MontoD)
        {
            string salida = "SI";

            try
            {
                cn.Open();
                cmd = new SqlCommand("Select Fecha_Inicial, Monto_Inicial from Arqueo  where Codigo_Estado = "+5+" ", cn);
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                  
                    fechaI.Text = dr["Fecha_Inicial"].ToString();
                    MontoD.Text = dr["Monto_Inicial"].ToString();
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                salida = ex.ToString();
            }
            finally
            {
                cn.Close();
            }
            return salida;
        }

        public string LlenarArqueoDengado(DateTimePicker fechaI, TextBox MontoD ,TextBox gerente,TextBox codigo)
        {
            string salida = "SI";

            try
            {
                cn.Open();
                cmd = new SqlCommand("Select a.Fecha_Inicial, a.Monto_Inicial ,Codigo_Arqueo ,(select Nombre_Empleado from Empleados where Codigo_Empleado = Gerente) as Nombre from Arqueo a inner join Empleados b on Codigo_Empleado = Gerente where  a.Codigo_Estado = "+7+" ", cn);
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {

                    fechaI.Text = dr["Fecha_Inicial"].ToString();
                    MontoD.Text = dr["Monto_Inicial"].ToString();
                    gerente.Text = dr["Nombre"].ToString();
                    codigo.Text = dr["Codigo_Arqueo"].ToString();
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                salida = ex.ToString();
            }
            finally
            {
                cn.Close();
            }
            return salida;
        }
        public string IngresarArqueoPendiente(int codigo2, double montoI, string fechaF)
        {

            string salida = "Agregada exitosamente";

            try
            {
                cn.Open();
                cmd = new SqlCommand("Update Arqueo set Cajero = '" + codigo2 + "',  Monto_Final = '" + montoI + "', Fecha_Final = '" + fechaF + "', Codigo_Estado =" + 3 + " where Codigo_Estado = " +5+"", cn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                salida = ex.ToString();
            }
            finally
            {
                cn.Close();
            }

            return salida;
        }
        public string Facturas(DataGridView dgv, string fecha)
        {
            string salida = "Bueno";
            try
            {
                cn.Open();
                da = new SqlDataAdapter("select b.Codigo_Ventas 'N° Factura' ,Fecha ,Nombre_Producto 'Producto' ,a.Cantidad 'Cantidad',Nombre_Tipo_Pago 'Tipo de Pago',((a.Cantidad*a.Precio)+((a.Cantidad*a.Precio)*(e.Impuesto/100))) 'Total'  from Detalle_Ventas A inner join Resumen_Ventas B on a.Codigo_Ventas = b.Codigo_Ventas inner join Inventario_Productos c on a.Codigo_Producto = c.Codigo_Producto inner join Tipo_Pago d  on b.Codigo_Tipo_Pago = d.Codigo_Tipo_Pago inner join Impuestos e on e.Fecha_Inicio_Impuesto = b.Fecha_Inicio_Impuesto where b.Fecha = '"+fecha+"' ", cn);
                dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
               
            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return salida;
        }
        public void Buscar_Producto_Codigo(DataGridView dgv, double codigo)
        {
            try
            {
                cn.Open();
                da = new SqlDataAdapter("select Codigo, Nombre_Producto, Cantidad_Producto, Precio_Venta, Precio_Compra, Cantidad_Minima,Nombre_Estado, Nombre_Categoria from[dbo].[Inventario_Productos] A inner join[dbo].[Estado] C on a.Codigo_Estado = c.Codigo_Estado inner join[dbo].[Categoria_Productos] D on a.Codigo_Categoria_Producto = d.Codigo_Categoria_Producto where Codigo_Producto = "+codigo+" ", cn);
                dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }

        }
        public void Buscar_Producto_Nombre(DataGridView dgv, string nombre)
        {
            try
            {
                cn.Open();
                da = new SqlDataAdapter("select Codigo_Producto, Nombre_Producto, Cantidad_Producto, Precio_Venta, Precio_Compra, Cantidad_Minima,Nombre_Estado, Nombre_Categoria from[dbo].[Inventario_Productos] A inner join[dbo].[Estado] C on a.Codigo_Estado = c.Codigo_Estado inner join[dbo].[Categoria_Productos] D on a.Codigo_Categoria_Producto = d.Codigo_Categoria_Producto where Nombre_Producto LIKE '%" + nombre + "%' ", cn);
                dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }

        }

        public void Buscar_Producto_categoria(DataGridView dgv, string categoria)
        {
            try
            {
                cn.Open();
                da = new SqlDataAdapter("select Codigo_Producto, Nombre_Producto, Cantidad_Producto, Precio_Venta, Precio_Compra, Cantidad_Minima,Nombre_Estado, Nombre_Categoria from[dbo].[Inventario_Productos] A inner join[dbo].[Estado] C on a.Codigo_Estado = c.Codigo_Estado inner join[dbo].[Categoria_Productos] D on a.Codigo_Categoria_Producto = d.Codigo_Categoria_Producto where Nombre_Categoria LIKE '%" + categoria + "%'", cn);
                dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }

        }
        public int ValidarProductCod(int cod_product)
        {
            int cont = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("(Select * from Inventario_Productos where Codigo_Producto = " + cod_product + ")", cn);
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    cont++;
                }
                dr.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado\n" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return cont;

        }
        public int ValidarProductNombre(string nom)
        {
            int cont = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("(Select * from Inventario_Productos where Nombre_Producto = '" + nom + "')", cn);
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    cont++;
                }
                dr.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado\n" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return cont;


        }

        public int ValidarProductCat(string cat)
        {
            int cont = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("(Select a.Codigo_Producto, a.Nombre_Producto, a.Cantidad_Producto, a.Precio_Venta, a.Precio_Compra, a.Codigo_Categoria_Producto, a.Codigo_Estado, a.Cantidad_Minima from Inventario_Productos a inner join Categoria_Productos b on a.Codigo_Categoria_Producto = b.Codigo_Categoria_Producto where b.Nombre_Categoria = '" + cat + "')", cn);
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    cont++;
                }
                dr.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado\n" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return cont;

        }


        public string agregar_producto (string nom_product, double cant_product, double prec_venta, double prec_compra, double cod_cat, double cant_min)
        {
            string salida = "Agregado exitosamente";

            try
            {
                cn.Open();
                cmd = new SqlCommand("Insert into Inventario_Productos ( Nombre_Producto, Cantidad_Producto, Precio_Venta, Precio_Compra, Codigo_Categoria_Producto, Codigo_Estado, Cantidad_Minima) values ('" + nom_product + "', " + cant_product + ", " + prec_venta + ", " + prec_compra + ", " + cod_cat + ", " + 2 + ", " + cant_min + ")", cn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                salida = "Proceso Denegado\n" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }
            return salida;
        }
       
        public string ModificarProducto(int Codigo_Producto, string nom_producto, double cant_producto, double precio_venta, double precio_compra, double cat_producto, double cant_minima)
        {
            string salida = "Modificado Correctamente";
            try
            {
                cn.Open();
                cmd = new SqlCommand("Update Inventario_Productos set Nombre_Producto = '" + nom_producto + "', Cantidad_Producto= " + cant_producto + ",Precio_Venta= " + precio_venta + ", Precio_Compra= " + precio_compra + ", Codigo_Categoria_Producto= " + cat_producto + ", Cantidad_Minima = " + cant_minima + " where  Codigo_Producto = " + Codigo_Producto + " ", cn);
                cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                salida = "Proceso Denegado\n" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }

            return salida;
        }
             
        /// <summary>
        /// 
        /// </summary>
        /// <param name="dgv"></param>
       
        public void BusquedaEmpleadoCod(DataGridView dgv, string id)
        {
            try
            {
                DataTable dt = new DataTable();
                cn.Open();
                cmd = new SqlCommand("Select a.Codigo_Empleado as Código, a.Nombre_Empleado as Nombre, b.Nombre_Puesto as Puesto, c.Nombre_Rol as Rol,  a.Correo_Empleado as 'E-Mail', a.Telefono_Empleado as Teléfono, a.Salario, a.Nombre_Usuario as Usuario, d.Nombre_Estado as Estado ,a.Fecha_Inicial as Fecha from Empleados a inner join Puestos b on a.Codigo_Puesto = b.Codigo_Puesto inner join Roles c on a.Codigo_Rol = c.Codigo_Rol inner join Estado d on a.Codigo_Estado = d.Codigo_Estado where a.Codigo_Empleado= "+id+" " , cn);
                da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                dgv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No existen registros: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
        }
        public void BusquedaEmpleadoNom(DataGridView dgv, string nom)
        {
            try
            {
                DataTable dt = new DataTable();
                cn.Open();
                cmd = new SqlCommand("Select a.Codigo_Empleado as Código, a.Nombre_Empleado as Nombre, b.Nombre_Puesto as Puesto, c.Nombre_Rol as Rol,  a.Correo_Empleado as 'E-Mail', a.Telefono_Empleado as Teléfono, a.Salario, a.Nombre_Usuario as Usuario, d.Nombre_Estado as Estado ,a.Fecha_Inicial as Fecha from Empleados a inner join Puestos b on a.Codigo_Puesto = b.Codigo_Puesto inner join Roles c on a.Codigo_Rol = c.Codigo_Rol inner join Estado d on a.Codigo_Estado = d.Codigo_Estado where a.Nombre_Empleado LIKE '%" + nom + "%' ", cn);
                da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                dgv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No existen registros: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
        }
        public void BusquedaUsuarioNom(DataGridView dgv, string nom)
        {
            try
            {
                DataTable dt = new DataTable();
                cn.Open();
                cmd = new SqlCommand("Select a.Codigo_Empleado as Código, a.Nombre_Empleado as Nombre, b.Nombre_Puesto as Puesto, c.Nombre_Rol as Rol,  a.Correo_Empleado as 'E-Mail', a.Telefono_Empleado as Teléfono, a.Salario, a.Nombre_Usuario as Usuario, d.Nombre_Estado as Estado ,a.Fecha_Inicial as Fecha from Empleados a inner join Puestos b on a.Codigo_Puesto = b.Codigo_Puesto inner join Roles c on a.Codigo_Rol = c.Codigo_Rol inner join Estado d on a.Codigo_Estado = d.Codigo_Estado where a.Nombre_Usuario LIKE '%" + nom + "%'", cn);
                da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                dgv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No existen registros: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
        }
        public int ValidarEmpleadoCodigo(double CodigoEmpleado)
        {
            int cont = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("Select a.Codigo_Empleado as Código, a.Nombre_Empleado as Nombre, b.Nombre_Puesto as Puesto, c.Nombre_Rol as Rol,  a.Correo_Empleado as 'E-Mail', a.Telefono_Empleado as Teléfono, a.Salario, a.Nombre_Usuario as Usuario, d.Nombre_Estado as Estado from Empleados a inner join Puestos b on a.Codigo_Puesto = b.Codigo_Puesto inner join Roles c on a.Codigo_Rol = c.Codigo_Rol inner join Estado d on a.Codigo_Estado = d.Codigo_Estado where a.Codigo_Empleado = '" + CodigoEmpleado + "' ", cn);
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    cont++;
                }
                dr.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado\n" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return cont;

        }

        public int ValidarEmpleadoNombre(string NombreEmpleado)
        {
            int cont = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("(Select a.Codigo_Empleado as Código, a.Nombre_Empleado as Nombre, b.Nombre_Puesto as Puesto, c.Nombre_Rol as Rol,  a.Correo_Empleado as 'E-Mail', a.Telefono_Empleado as Teléfono, a.Salario, a.Nombre_Usuario as Usuario, d.Nombre_Estado as Estado from Empleados a inner join Puestos b on a.Codigo_Puesto = b.Codigo_Puesto inner join Roles c on a.Codigo_Rol = c.Codigo_Rol inner join Estado d on a.Codigo_Estado = d.Codigo_Estado where a.Nombre_Empleado LIKE '%" + NombreEmpleado + "%')", cn);
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    cont++;
                }
                dr.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado\n" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return cont;
        }
        public int ValidarEmpleadoNombreUsua(string usuario)
        {
            int cont = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("(Select a.Codigo_Empleado as Código, a.Nombre_Empleado as Nombre, b.Nombre_Puesto as Puesto, c.Nombre_Rol as Rol,  a.Correo_Empleado as 'E-Mail', a.Telefono_Empleado as Teléfono, a.Salario, a.Nombre_Usuario as Usuario, d.Nombre_Estado as Estado from Empleados a inner join Puestos b on a.Codigo_Puesto = b.Codigo_Puesto inner join Roles c on a.Codigo_Rol = c.Codigo_Rol inner join Estado d on a.Codigo_Estado = d.Codigo_Estado where Nombre_Usuario LIKE '%" + usuario + "%')", cn);
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    cont++;
                }
                dr.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado\n" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return cont;

        }
        public string ModificarEmpleado(double CodigoEmpleado, string NombreEmpleado, double CodigoPuesto, string CorreoEmpleado, string TelefonoEmpleado, double SalarioE, string NombreUsuario, double Estadito, string fecha)
        {
            string salida = "Modificado Correctamente";
            try
            {
                cn.Open();
                cmd = new SqlCommand("Update Empleados set Nombre_Empleado = '" + NombreEmpleado + "', Codigo_Puesto = " + CodigoPuesto + ", Correo_Empleado = '" + CorreoEmpleado + "', Telefono_Empleado = '" + TelefonoEmpleado + "', Salario = '" + SalarioE + "', Nombre_Usuario ='" + NombreUsuario + "', Codigo_Estado ='" + Estadito + "' , Fecha_Inicial = CONVERT(datetime, '" + fecha + "',103), Intentos=0 where  Codigo_Empleado = '" + CodigoEmpleado + "'", cn);
                cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                salida = "Proceso Denegado\n" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }

            return salida;
        }

        public void Add_intentos (int intentos)
        {
            try
            {
                cn.Open();
                cmd = new SqlCommand("Insert into Empleados (Intentos) values(0) ", cn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                 
            }
            finally
            {
                cn.Close();
            }
            

        }
        public string agregar_Empleado(string NombreE, string TelefonoE, string correoE, double salario, int Puesto, int rol, string usuario, string contraseña, string fecha)
        {
            string salida = "Agregado exitosamente";

            try
            {
                cn.Open();
                cmd = new SqlCommand("Insert into Empleados (Nombre_Empleado, Telefono_Empleado, Correo_Empleado, Salario, Codigo_Puesto, Codigo_Estado, Codigo_Rol,Nombre_Usuario,Contraseña,Fecha_Inicial, Intentos) values('" + NombreE + "', '" + TelefonoE + "', '" + correoE + "', " + salario + ", " + Puesto + ", " + 1 + ", " + rol + ", '" + usuario + "', PWDENCRYPT('" + contraseña + "'), CONVERT(datetime, '" + fecha+ "',103) ,0)   ", cn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                salida = "Proceso Denegado\n" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }
            return salida;
        } 
              
        public string agregar_com(double cod_com, double cod_prod, double can, double cat)
        {
            string salida = "Agregado exitosamente";

            try
            {
                cn.Open();
                cmd = new SqlCommand("Insert into Producto_Terminado ( Codigo_Combo,Codigo_Producto,Cantidad,Codigo_Categoria_Producto) values (" + cod_com + ", " + cod_prod + ", " + can + ", " + cat + ")", cn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                salida = "Proceso Denegado\n" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }
            return salida;
        }
        public string IdProductoCombo(string nomProd, TextBox textId)
        {
            string salida = "";

            try
            {
                cn.Open();
                cmd = new SqlCommand("Select Codigo_Producto from Inventario_Productos where Nombre_Producto = '" + nomProd + "'", cn);
                dr = cmd.ExecuteReader();
                if (dr.Read())
     
                {
                    textId.Text = dr["Codigo_Producto"].ToString();
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                salida = ex.ToString();
            }
            finally
            {
                cn.Close();
            }
            return salida;
        }


        //_______________________________________________________________________________________________________Buscar Producto en factura
        public void BuscarFacturas(DataGridView dgv, DateTime fecha)
        {
            try
            {
                cn.Open();
                da = new SqlDataAdapter("select Codigo_Arqueo as 'Codigo Arqueo',  e.Nombre_Tipo_Pago as 'Tipo de Pago',b.Fecha,c.Nombre_Producto_Terminado as 'Nombre Producto',a.Precio,a.Cantidad,d.Nombre_Empleado from Detalle_Ventas a inner join Resumen_Ventas b on a.Codigo_Ventas = b.Codigo_Ventas inner join Producto_Terminado c on a.Codigo_Producto_Terminado = c.Codigo_Producto_Terminado inner join Empleados d on b.Codigo_Empleado = d.Codigo_Empleado inner join Tipo_Pago e on e.Codigo_Tipo_Pago =  b.Codigo_Tipo_Pago where Fecha =  '"+fecha+"'  ", cn);
                dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }

        }
        public void BuscarCombo(DataGridView dgv)
        {
            try
            {
                cn.Open();
                da = new SqlDataAdapter(" select [Nombre_Producto_Terminado], [Precio_Venta] from [dbo].[Producto_Terminado] ", cn);
                dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }

        }

        public void BuscarProducto(DataGridView dgv, int codigo)
        {
            try
            {
                cn.Open();
                da = new SqlDataAdapter("select Nombre_Producto as Nombre, Precio_Venta as Precio from Inventario_Productos where Codigo_Categoria_Producto =" + codigo + " ", cn);
                dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }

        }

        public void BuscarComboNom(DataGridView dgv, int codigo, string buscar)
        {
            try
            {
                cn.Open();
                da = new SqlDataAdapter("select Nombre_Producto as Nombre, Precio_Venta as Precio from Inventario_Productos where Codigo_Categoria_Producto = " + codigo + " and Nombre_Producto LIKE '%" + buscar + "%'  ", cn);
                dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }

        }

        public void BuscarProductoNom(DataGridView dgv, int codigo, string buscar)
        {
            try
            {
                cn.Open();
                da = new SqlDataAdapter("select Nombre_Producto_Terminado as Nombre, Precio_Venta as Precio from Producto_Terminado where  Nombre_Producto_Terminado LIKE '%"+buscar+"%' ", cn);
                dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }

        }
        //____________________________________________________________________________________________________________________________________________RangoCAI
       /* public string CodigoCAIAgregar()
        {
            int Max = 0, Actual = 0;
            string salida ="", Primeros="";

            try
            {
                cn.Open();
                cmd = new SqlCommand("select Primeros_Digitos, Rango_MAX, Actual from CAI where Codigo_Estado = 2 ", cn);
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    Primeros = dr["Primeros_Digitos"].ToString();
                    Max = int.Parse(dr["Rango_MAX"].ToString());
                    Actual = int.Parse(dr["Actual"].ToString());
                }
                dr.Close();

                if(Actual>Max)
                {
                    cmd = new SqlCommand("update CAI set Codigo_Estado = 3 where Codigo_Estado = 2", cn);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("CAI agotado");
                }
                else
                {
                    salida = string.Concat(Primeros+Convert.ToString(Actual));
                    Actual += 1;
                    cmd = new SqlCommand("update CAI set Actual = '"+Actual+"' where Codigo_Estado = 2", cn);
                    cmd.ExecuteNonQuery();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return salida;
        }

        public void CodigoCAICancelar()
        {
            int Min= 0, Actual = 0;
            string Primeros = "";

            try
            {
                cn.Open();
                cmd = new SqlCommand("select Primeros_Digitos, Rango_MIN, Actual from CAI where Codigo_Estado = 2 ", cn);
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    Primeros = dr["Primeros_Digitos"].ToString();
                    Min = int.Parse(dr["Rango_MIN"].ToString());
                    Actual = int.Parse(dr["Actual"].ToString());
                }
                dr.Close();

                if (Actual < Min)
                {
                    cmd = new SqlCommand("update CAI set Codigo_Estado = 3 where Codigo_Estado = 2", cn);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("CAI agotado");
                }
                else
                {
                    Actual -= 1;
                    
                    cmd = new SqlCommand("update CAI set Actual = '" + Actual + "' where Codigo_Estado = 2", cn);
                    cmd.ExecuteNonQuery();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                cn.Close();
            }
        }
        */

        public void BusquedaUsuarioNom(TextBox txtNombre, string nom)
        {
            try
            {
                cn.Open();
                cmd = new SqlCommand("select Nombre_Empleado from Empleados where Nombre_Usuario = '"+nom+"'", cn);
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtNombre.Text = dr["Nombre_Empleado"].ToString();

                }
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());

            }
            finally
            {
                cn.Close();
            }
        }

        //_____________________________________________________________________________INGRESAR FACTURA

        public void AgregarFactura(string codigo, DateTimePicker fecha, string codigoEmpleado, string CAI, string fechaI, string codigoArqueo, DataGridView dgv)
        {


            try
            {
                cn.Open();
                cmd = new SqlCommand("insert into Resumen_Ventas (Codigo_Ventas, Fecha, Codigo_Empleado, Codigo_CAI, Fecha_Inicio_Impuesto, Codigo_Arqueo) values('"+codigo+ "','" + fecha + "','" + codigoEmpleado + "','" + CAI + "','" + fechaI + "','" + codigoArqueo + "')", cn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado\n" + ex.ToString()); ;
            }
            finally
            {
                cn.Close();
            }


            dgv.Rows.Add();
            int contfilas = dgv.Rows.Count - 1;


            for (int i = 0; i < contfilas; i++)
            {

                string Producto = dgv[0, contfilas].Value.ToString();
                string Precio = dgv[1, contfilas].Value.ToString();
                string Cantidad = dgv[2, contfilas].Value.ToString();
                string Codigo = "";

                try
                {
                    cn.Open();
                    cmd = new SqlCommand(" select Codigo_Producto from Inventario_Productos where Nombre_Producto = '"+Producto+"'", cn);
                    dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        Codigo = dr["Codigo_Producto"].ToString();

                    }
                    dr.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Proceso Denegado\n" + ex.ToString()); ;
                }
                finally
                {
                    cn.Close();
                }



            }

        }

        //______________________________________________________________________________________________________________________________________________________ ARQUEO

        public void VisualizarArqueo(DataGridView dgv)
        {
            try
            {
                DataTable dt = new DataTable();
                cn.Open();
                cmd = new SqlCommand("Select a.Codigo_Arqueo as Código,(select Nombre_Empleado from Empleados where Codigo_Empleado = Gerente)  as 'Empleado Apertura', (select Nombre_Empleado from Empleados where Codigo_Empleado = Cajero) , a.Fecha_Inicial as 'Fecha Inicial', a.Fecha_Final as 'Fecha Final', a.Monto_Inicial as 'Monto Inicial', a.Monto_Final as 'Monto Final', c.Nombre_Estado as Estado from Arqueo a inner join Empleados b on a.Gerente = b.Codigo_Empleado inner join Estado c on a.Codigo_Estado = c.Codigo_Estado where a.Codigo_Estado = 2 or a.Codigo_Estado=3 or a.Codigo_Estado=6 or a.Codigo_Estado=5 or a.Codigo_Estado=7", cn);
                da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                dgv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No existen registros: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
        }
        public string AgregarArqueo(int codigo, double montoi)
        {
            string salida = "Agregado exitosamente.";


            try
            {
                cn.Open();
                cmd = new SqlCommand("Insert Into Arqueo (Gerente, Fecha_Inicial, Monto_Inicial, Codigo_Estado) Values('" + codigo + "', GETDATE(), '" + montoi + "', 6)", cn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                salida = "Error\n" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }
            return salida;
        }

        public string ModificarArqueo(double Montoi)
        {
            string salida = "Modificado Exitosamente.";

            try
            {
                cn.Open();
                cmd = new SqlCommand("Update Arqueo set Monto_Inicial = '" + Montoi + "' , Codigo_Estado = " + 6 + " where Codigo_Estado =  " + 7 + " ", cn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                salida = "Error\n" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }
            return salida;
        }

        public int ValidarArqueoEstado()
        {
            int cont = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("Select Codigo_Estado from Arqueo where Codigo_Estado = '" + 2 + "'", cn);
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    cont++;
                }
                dr.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado\n" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return cont;
        }
        public void BusquedaArqueoCodigo(DataGridView dgv, string codigo)
        {
            try
            {
                DataTable dt = new DataTable();
                cn.Open();
                cmd = new SqlCommand("(Select a.Codigo_Arqueo as Código,(select Nombre_Empleado from Empleados where Codigo_Empleado = Gerente)  as 'Empleado Apertura', (select Nombre_Empleado from Empleados where Codigo_Empleado = Cajero) as 'Empleado Cierre' , a.Fecha_Inicial as 'Fecha Inicial', a.Fecha_Final as 'Fecha Final', a.Monto_Inicial as 'Monto Inicial', a.Monto_Final as 'Monto Final', c.Nombre_Estado as Estado from Arqueo a inner join Empleados b on a.Gerente = b.Codigo_Empleado inner join Estado c on a.Codigo_Estado = c.Codigo_Estado  where a.Codigo_Arqueo = " + codigo + ")", cn);
                da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                dgv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No existen registros: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
        }


        //___________________________________________________________________________________________________________________ ARQUEO
        public void BusquedaMontoArqueoActivo(TextBox txtCodigo, string nom)
        {
            try
            {
                cn.Open();
                cmd = new SqlCommand("select Monto_Inicial from Arqueo where Codigo_Estado = 6 ", cn);
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtCodigo.Text = dr["Monto_Inicial"].ToString();

                }
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                cn.Close();
            }
        }

        public string BusquedaCodigoUsuario(TextBox txtCodigo,  TextBox txtNombre, string nom)
        {
            string respuesta="SI";
        
            try
            {
                cn.Open();
                cmd = new SqlCommand("select Nombre_Empleado, Codigo_Empleado from Empleados where Nombre_Usuario = '" + nom+"'", cn);
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtNombre.Text = dr["Nombre_Empleado"].ToString();
                    txtCodigo.Text = dr["Codigo_Empleado"].ToString();



                }
                dr.Close();
            }
            catch (Exception ex)
            {
                respuesta = ex.ToString();
            }
            finally
            {
                cn.Close();
            }
            return respuesta;
        }

        public int BusquedaEstadoArqueo()
        {
            int contador = 0;
            try
            {
                cn.Open();
                cmd = new SqlCommand("Select Monto_Inicial from Arqueo where Codigo_Estado = 6", cn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    contador++;
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show( ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return contador;
        }

        public void BusquedaArqueo(DataGridView dgv, string FechaI)
        {
            try
            {
                DataTable dt = new DataTable();
                cn.Open();
                cmd = new SqlCommand("(Select a.Codigo_Arqueo as Código,(select Nombre_Empleado from Empleados where Codigo_Empleado = Gerente)  as 'Empleado Apertura', (select Nombre_Empleado from Empleados where Codigo_Empleado = Cajero) as 'Empleado Cierre' , a.Fecha_Inicial as 'Fecha Inicial', a.Fecha_Final as 'Fecha Final', a.Monto_Inicial as 'Monto Inicial', a.Monto_Final as 'Monto Final', c.Nombre_Estado as Estado from Arqueo a inner join Empleados b on a.Gerente = b.Codigo_Empleado inner join Estado c on a.Codigo_Estado = c.Codigo_Estado where a.Fecha_Inicial = '" + FechaI + "')", cn);
                da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                dgv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No existen registros: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
        }

        public void ActualizarArqueoConfirmado(string cod)
        {
            try
            {
                cn.Open();
                cmd = new SqlCommand("update Arqueo set Codigo_Estado=5 where Codigo_Estado = 6", cn);
                cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                cn.Close();
            }
        }

        public void ActualizarArqueoDenegado(string cod)
        {
            try
            {
                cn.Open();
                cmd = new SqlCommand("update Arqueo set  Codigo_Estado=7 where Codigo_Estado = 6", cn);
                cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                cn.Close();
            }
        }

        /////////////
        public int PrimerosCai()
        {
            int primeros = 0;


            try
            {
                cn.Open();
                cmd = new SqlCommand("select Primeros_Digitos from CAI where Codigo_Estado = 2 ", cn);
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    primeros = Convert.ToInt32(dr["Primeros_Digitos"].ToString());

                }
                dr.Close();
                ;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado\n" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return primeros;
        }
        public int RMaxCai()
        {
            int Max = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("select Rango_MAX from CAI where Codigo_Estado = 2 ", cn);
                dr = cmd.ExecuteReader();


                if (dr.Read())
                {
                    Max = int.Parse(dr["Rango_MAX"].ToString());

                }
                dr.Close();
                ;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado\n" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return Max;
        }
        public int ActualCai()
        {
            int Actual = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("select Actual from CAI where Codigo_Estado = 2 ", cn);
                dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    Actual = int.Parse(dr["Actual"].ToString());

                }
                dr.Close();
                ;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado\n" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return Actual;
        }

        public int CaiActualizaRegi()
        {
            int cont = 0;

            try
            {

                cn.Open();
                cmd = new SqlCommand("update CAI set Codigo_Estado = 3 where Codigo_Estado = 2", cn);
                cmd.ExecuteNonQuery();
                MessageBox.Show("CAI agotado");

                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    cont++;
                }
                dr.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado\n" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return cont;
        }

        public int CaiActualizaRegi2(double Actual)
        {
            int cont = 0;

            try
            {

                cn.Open();
                cmd = new SqlCommand("update CAI set Actual = '" + Actual + "' where Codigo_Estado = 2", cn);
                cmd.ExecuteNonQuery();

                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    cont++;
                }
                dr.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado\n" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return cont;
        }

        public void VisualizarEmpleados(DataGridView dgv)
        {
            try
            {
                DataTable dt = new DataTable();
                cn.Open();
                cmd = new SqlCommand("Select a.Codigo_Empleado as Código, a.Nombre_Empleado as Nombre,a.Numero_Identidad as 'Numero Identidad' ,b.Nombre_Puesto as Puesto, c.Nombre_Rol as Rol,  a.Correo_Empleado as 'E-Mail', a.Telefono_Empleado as Teléfono, a.Salario, a.Nombre_Usuario as Usuario, d.Nombre_Estado as Estado ,a.Fecha_Inicial as 'Fecha Inicial' from Empleados a inner join Puestos b on a.Codigo_Puesto = b.Codigo_Puesto inner join Roles c on a.Codigo_Rol = c.Codigo_Rol inner join Estado d on a.Codigo_Estado = d.Codigo_Estado where a.Codigo_Estado != " + 3 + " ", cn);
                da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                dgv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No existen registros: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
        }

        public string agregar_Empleado(string NombreE, string TelefonoE, string correoE, double salario, int Puesto, int rol, string usuario, string contraseña, string fecha, string numeroID)
        {
            string salida = "Agregado exitosamente";

            try
            {
                cn.Open();
                cmd = new SqlCommand("Insert into Empleados (Nombre_Empleado, Telefono_Empleado, Correo_Empleado, Salario, Codigo_Puesto, Codigo_Estado, Codigo_Rol,Nombre_Usuario,Contraseña,Fecha_Inicial, Intentos, Numero_Identidad) values    ('" + NombreE + "', '" + TelefonoE + "', '" + correoE + "', " + salario + ", " + Puesto + ", " + 1 + ", " + rol + ", '" + usuario + "', PWDENCRYPT('" + contraseña + "'), '" + fecha + "' ,0,'" + numeroID + "') ", cn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                salida = "Proceso Denegado\n" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }
            return salida;
        }

        public int ValidarEmpleadoNombreUsuario(string usuario)
        {
            int cont = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("(Select a.Codigo_Empleado as Código, a.Nombre_Empleado as Nombre, b.Nombre_Puesto as Puesto, c.Nombre_Rol as Rol,  a.Correo_Empleado as 'E-Mail', a.Telefono_Empleado as Teléfono, a.Salario, a.Nombre_Usuario as Usuario, d.Nombre_Estado as Estado from Empleados a inner join Puestos b on a.Codigo_Puesto = b.Codigo_Puesto inner join Roles c on a.Codigo_Rol = c.Codigo_Rol inner join Estado d on a.Codigo_Estado = d.Codigo_Estado where Nombre_Usuario LIKE '%" + usuario + "%')", cn);
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    cont++;
                }
                dr.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado\n" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return cont;

        }

        public string EliminarEmpleado(double codempleado)
        {

            string salida = "Los cambios han sido efectuados con exito";

            try
            {
                cn.Open();
                cmd = new SqlCommand("Update Empleados set Codigo_Estado='3' where Codigo_Empleado = " + codempleado + " ", cn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                salida = "Proceso Denegado\n" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }

            return salida;

        }

        public void BusquedaEmpleadoCodigo(DataGridView dgv, string id)
        {
            try
            {
                DataTable dt = new DataTable();
                cn.Open();
                cmd = new SqlCommand("Select a.Codigo_Empleado as Código, a.Nombre_Empleado as Nombre,a.Numero_Identidad as 'Numero Identidad' ,b.Nombre_Puesto as Puesto, c.Nombre_Rol as Rol,  a.Correo_Empleado as 'E-Mail', a.Telefono_Empleado as Teléfono, a.Salario, a.Nombre_Usuario as Usuario, d.Nombre_Estado as Estado ,a.Fecha_Inicial as 'Fecha Inicial' from Empleados a inner join Puestos b on a.Codigo_Puesto = b.Codigo_Puesto inner join Roles c on a.Codigo_Rol = c.Codigo_Rol inner join Estado d on a.Codigo_Estado = d.Codigo_Estado where a.Codigo_Empleado= " + id + " ", cn);
                da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                dgv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No existen registros: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
        }
        public void BusquedaEmpleadoNombre(DataGridView dgv, string nom)
        {
            try
            {
                DataTable dt = new DataTable();
                cn.Open();
                cmd = new SqlCommand("Select a.Codigo_Empleado as Código, a.Nombre_Empleado as Nombre,a.Numero_Identidad as 'Numero Identidad',b.Nombre_Puesto as Puesto, c.Nombre_Rol as Rol,  a.Correo_Empleado as 'E-Mail', a.Telefono_Empleado as Teléfono, a.Salario, a.Nombre_Usuario as Usuario, d.Nombre_Estado as Estado ,a.Fecha_Inicial as 'Fecha Inicial' from Empleados a inner join Puestos b on a.Codigo_Puesto = b.Codigo_Puesto inner join Roles c on a.Codigo_Rol = c.Codigo_Rol inner join Estado d on a.Codigo_Estado = d.Codigo_Estado where a.Nombre_Empleado LIKE '%" + nom + "%' ", cn);
                da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                dgv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No existen registros: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
        }
        public void BusquedaEmpleadoUsuario(DataGridView dgv, string nom)
        {
            try
            {
                DataTable dt = new DataTable();
                cn.Open();
                cmd = new SqlCommand("Select a.Codigo_Empleado as Código, a.Nombre_Empleado as Nombre,a.Numero_Identidad as 'Numero Identidad' ,b.Nombre_Puesto as Puesto, c.Nombre_Rol as Rol,  a.Correo_Empleado as 'E-Mail', a.Telefono_Empleado as Teléfono, a.Salario, a.Nombre_Usuario as Usuario, d.Nombre_Estado as Estado ,a.Fecha_Inicial as 'Fecha Inicial' from Empleados a inner join Puestos b on a.Codigo_Puesto = b.Codigo_Puesto inner join Roles c on a.Codigo_Rol = c.Codigo_Rol inner join Estado d on a.Codigo_Estado = d.Codigo_Estado where a.Nombre_Usuario LIKE '%" + nom + "%'", cn);
                da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                dgv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No existen registros: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
        }

        public string ModificarEmpleado(double CodigoEmpleado, string NombreEmpleado, string NumeroIdentidad, int CodigoPuesto, int CodigoRol, string CorreoEmpleado, string TelefonoEmpleado, double SalarioE, double Estado)
        {
            string salida = "Modificado Correctamente";
            try
            {
                cn.Open();
                cmd = new SqlCommand("Update Empleados set Nombre_Empleado = '" + NombreEmpleado + "',Numero_Identidad = '" + NumeroIdentidad + "', Codigo_Puesto = " + CodigoPuesto + ",Codigo_Rol = " + CodigoRol + ", Correo_Empleado = '" + CorreoEmpleado + "', Telefono_Empleado = '" + TelefonoEmpleado + "', Salario = '" + SalarioE + "', Codigo_Estado ='" + Estado + "'  where  Codigo_Empleado = " + CodigoEmpleado + "", cn);
                cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                salida = "Proceso Denegado\n" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }

            return salida;
        }

        //CONSULTAS DE LA PANTALLAS DE EMPLEADOS(FINAL)************************************************************************


        //CONSULTAS DE LA PANTALLAS DE INVENTARIO(INICIAL)************************************************************************
        public void VisualizarInventario(DataGridView dgvInentario)
        {
            try
            {
                DataTable dt = new DataTable();
                cn.Open();
                cmd = new SqlCommand("select Codigo_Producto as Codigo , Nombre_Producto as Nombre, Cantidad_Producto as 'Cantidad Disponible', Cantidad_Minima as 'Cantidad Minima',Unidades ,Precio_Compra as 'Precio Compra',Nombre_Estado as 'Estado', Nombre_Categoria as 'Categoria' from[dbo].[Inventario_Productos] A inner join[dbo].[Estado] C on a.Codigo_Estado = c.Codigo_Estado inner join[dbo].[Categoria_Productos] D on a.Codigo_Categoria_Producto = d.Codigo_Categoria_Producto where c.Codigo_Estado = 2", cn);
                da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                dgvInentario.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No existen registros: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
        }

        public string EliminarProducto(double codigoProducto)
        {

            string salida = "Los cambios han sido efectuados con exito";

            try
            {
                cn.Open();
                cmd = new SqlCommand("Update Inventario_Productos set  Cantidad_Producto  = 0 ,Cantidad_Minima = 0, Codigo_Estado = 3 where Codigo_Producto = " + codigoProducto + " ", cn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                salida = "Proceso Denegado\n" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }

            return salida;

        }

        public string agregarProducto(string nom_product, int cant_product, double prec_compra, int cod_cat, int cant_min, string unidades)
        {
            string salida = "Agregado exitosamente";

            try
            {
                cn.Open();
                cmd = new SqlCommand("Insert into Inventario_Productos ( Nombre_Producto, Cantidad_Producto, Precio_Compra, Codigo_Categoria_Producto, Codigo_Estado, Cantidad_Minima, Unidades) values ('" + nom_product + "', " + cant_product + ", " + prec_compra + ", " + cod_cat + ", " + 2 + ", " + cant_min + ",'" + unidades + "')", cn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                salida = "Proceso Denegado\n" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }
            return salida;
        }

        public string ModificarProducto(int Codigo_Producto, string nom_producto, int cant_producto, double precio_compra, int cat_producto, int cant_minima, string unidades)
        {
            string salida = "Modificado Correctamente";
            try
            {
                cn.Open();
                cmd = new SqlCommand("Update Inventario_Productos set Nombre_Producto = '" + nom_producto + "', Cantidad_Producto= " + cant_producto + ", Precio_Compra= " + precio_compra + ", Codigo_Categoria_Producto= " + cat_producto + ", Cantidad_Minima = " + cant_minima + ", Unidades = '" + unidades + "' where  Codigo_Producto = " + Codigo_Producto + " ", cn);
                cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                salida = "Proceso Denegado\n" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }

            return salida;
        }

        public void buscarProductoCategoria(DataGridView dgv, string categoria)
        {
            try
            {
                cn.Open();
                da = new SqlDataAdapter("select Codigo_Producto as Codigo, Nombre_Producto as Nombre, Cantidad_Producto as 'Cantidad Disponible', Cantidad_Minima as 'Cantidad Minima',Unidades ,Precio_Compra as 'Precio Compra',Nombre_Estado as 'Estado', Nombre_Categoria as Categoria from[dbo].[Inventario_Productos] A inner join[dbo].[Estado] C on a.Codigo_Estado = c.Codigo_Estado inner join[dbo].[Categoria_Productos] D on a.Codigo_Categoria_Producto = d.Codigo_Categoria_Producto where Nombre_Categoria LIKE '%" + categoria + "%'", cn);
                dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }

        }

        public void buscarProductoNombre(DataGridView dgv, string nombre)
        {
            try
            {
                cn.Open();
                da = new SqlDataAdapter("select Codigo_Producto as Codigo, Nombre_Producto as Nombre, Cantidad_Producto as 'Cantidad Disponible', Cantidad_Minima as 'Cantidad Minima',Unidades,Precio_Compra as 'Precio Compra',Nombre_Estado as 'Estado', Nombre_Categoria as Categoria from[dbo].[Inventario_Productos] A inner join[dbo].[Estado] C on a.Codigo_Estado = c.Codigo_Estado inner join[dbo].[Categoria_Productos] D on a.Codigo_Categoria_Producto = d.Codigo_Categoria_Producto where Nombre_Producto LIKE '%" + nombre + "%' ", cn);
                dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }

        }


        public void buscarProductoCodigo(DataGridView dgv, int codigo)
        {
            try
            {
                cn.Open();
                da = new SqlDataAdapter("select Codigo_Producto as Codigo, Nombre_Producto as Nombre, Cantidad_Producto as 'Cantidad Disponible', Cantidad_Minima as 'Cantidad Minima',Unidades,Precio_Compra as 'Precio Compra',Nombre_Estado as 'Estado', Nombre_Categoria as Categoria from[dbo].[Inventario_Productos] A inner join[dbo].[Estado] C on a.Codigo_Estado = c.Codigo_Estado inner join[dbo].[Categoria_Productos] D on a.Codigo_Categoria_Producto = d.Codigo_Categoria_Producto where Codigo_Producto = " + codigo + " ", cn);
                dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }

        }
        //CONSULTAS DE LA PANTALLAS DE INVENTARIO(FINAL)************************************************************************

        //CONSULTAS DE LA PANTALLAS DE PRODUCTO ESCASO(INICIAL)************************************************************************

        public void ProductosEscasos(DataGridView dgvInentario)
        {
            try
            {
                DataTable dt = new DataTable();
                cn.Open();
                cmd = new SqlCommand("select a.Codigo_Producto as Codigo, a.Nombre_Producto as 'Nombre Producto', a.Cantidad_Producto as 'Cantidad Disponible', a.Cantidad_Minima as 'Cantidad Minima', a.Precio_Compra  as 'Precio Compra' , b.Nombre_Categoria as 'Categoria' from Inventario_Productos a inner join Categoria_Productos b on b.Codigo_Categoria_Producto = a.Codigo_Categoria_Producto inner join Estado c on c.Codigo_Estado = a.Codigo_Estado where a.Cantidad_Producto < a.Cantidad_Minima and a.Codigo_Estado = 2 order by a.Codigo_Producto asc", cn);
                da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                dgvInentario.DataSource = dt;

                //and b.Codigo_Categoria_Producto = 3
            }
            catch (Exception ex)
            {
                MessageBox.Show("No existen registros: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
        }

        //CONSULTAS DE LA PANTALLAS DE PRODUCTO ESCASO(FINAL)************************************************************************


        //CONSULTAS DE LA PANTALLAS DE PROVEEDORES(INICIAL)************************************************************************

        public int ProveedorExistente(string id)
        {

            int contador = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("Select Nombre_Proveedor from Proveedores where Nombre_Proveedor = '" + id + "' ", cn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    contador++;
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo consultar bien: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return contador;

        }

        public void VisualizarProveedores(DataGridView dgv)
        {
            try
            {
                DataTable dt = new DataTable();
                cn.Open();
                cmd = new SqlCommand(" SELECT a.Codigo_Proveedor as Codigo, a.Nombre_Proveedor as Nombre, a.Telefono_Proveedor as Telefono, a.Direccion_Proveedor as Direccion, a.Correo_Proveedor as 'Correo Electronico', b.Nombre_Estado as Estado FROM Proveedores a INNER JOIN Estado b ON a.Codigo_Estado = b.Codigo_Estado WHERE a.Codigo_Estado = 2 ", cn);
                da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                dgv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No existen registros: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
        }

        public void BusquedaProveedorCod(DataGridView dgv, string id)
        {
            try
            {
                DataTable dt = new DataTable();
                cn.Open();
                cmd = new SqlCommand("(Select a.Codigo_Proveedor as Código, a.Nombre_Proveedor as Nombre, a.Telefono_Proveedor as Teléfono, a.Correo_Proveedor as 'E-Mail', a.Direccion_Proveedor as Dirección, b.Nombre_Estado as Estado from Proveedores a inner join Estado b on a.Codigo_Estado = b.Codigo_Estado where a.Codigo_Proveedor = " + id + ")", cn);
                da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                dgv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No existen registros: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
        }

        public void BusquedaProveedorNom(DataGridView dgv, string nom)
        {
            try
            {
                DataTable dt = new DataTable();
                cn.Open();
                cmd = new SqlCommand("(Select a.Codigo_Proveedor as Código, a.Nombre_Proveedor as Nombre, a.Telefono_Proveedor as Teléfono, a.Correo_Proveedor as 'E-Mail', a.Direccion_Proveedor as Dirección, b.Nombre_Estado as Estado from Proveedores a inner join Estado b on a.Codigo_Estado = b.Codigo_Estado where a.Nombre_Proveedor LIKE '%" + nom + "%' )", cn);
                da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                dgv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No existen registros: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
        }
        public string agregar_proveedor(string nom_proveedor, string tel_proveedor, string dir_proveedor, string email_proveedor)
        {
            string salida = "Agregado exitosamente";

            try
            {
                cn.Open();
                cmd = new SqlCommand("Insert into Proveedores ( Nombre_Proveedor, Telefono_Proveedor, Direccion_Proveedor, Correo_Proveedor,Codigo_Estado) values ('" + nom_proveedor + "', '" + tel_proveedor + "', '" + dir_proveedor + "', '" + email_proveedor + "', " + 2 + ")", cn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                salida = "Proceso Denegado\n" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }
            return salida;
        }
        public string ModificarProveedor(double CodigoProveedor, string NombreProveedor, string TelefonoProveedor, string CorreoProveedor, string DireccionProveedor, double Estadito)
        {
            string salida = "Modificado Correctamente";
            try
            {
                cn.Open();
                cmd = new SqlCommand("Update Proveedores set Nombre_Proveedor = '" + NombreProveedor + "', Telefono_Proveedor = '" + TelefonoProveedor + "', Correo_Proveedor = '" + CorreoProveedor + "', Direccion_Proveedor = '" + DireccionProveedor + "', Codigo_Estado = '" + Estadito + "' where  Codigo_Proveedor = '" + CodigoProveedor + "'", cn);
                cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                salida = "Proceso Denegado\n" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }
            return salida;
        }

        public int ValidarProveedorCodigo(double CodigoProveedor)
        {
            int cont = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("(Select a.Codigo_Proveedor as Código, a.Nombre_Proveedor as Nombre, a.Telefono_Proveedor as Teléfono, a.Correo_Proveedor as 'E-Mail', a.Direccion_Proveedor as Dirección, b.Nombre_Estado as Estado from Proveedores a inner join Estado b on a.Codigo_Estado = b.Codigo_Estado where a.Codigo_Proveedor = " + CodigoProveedor + ")", cn);
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    cont++;
                }
                dr.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado\n" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return cont;

        }
        public int ValidarProveedorNombre(string NombreProveedor)
        {
            int cont = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("(Select a.Codigo_Proveedor as Código, a.Nombre_Proveedor as Nombre, a.Telefono_Proveedor as Teléfono, a.Correo_Proveedor as 'E-Mail', a.Direccion_Proveedor as Dirección, b.Nombre_Estado as Estado from Proveedores a inner join Estado b on a.Codigo_Estado = b.Codigo_Estado where a.Nombre_Proveedor LIKE '%" + NombreProveedor + "%')", cn);
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    cont++;
                }
                dr.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado\n" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return cont;
        }

        public string EliminarProveedor(double codempleado)
        {

            string salida = "Los cambios han sido efectuados con exito";

            try
            {
                cn.Open();
                cmd = new SqlCommand("Update Proveedores set Codigo_Estado='3' where Codigo_Proveedor = " + codempleado + " ", cn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                salida = "Proceso Denegado\n" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }

            return salida;

        }

        //CONSULTAS DE LA PANTALLAS DE PROVEEDORES(FINAL)*******************************************************************************

        //CONSULTAS DE LA PANTALLAS DE PRODUCTO TERMINADOS(INICIAL)**********************************************************************

        public void VisualizarProductoTerminado(DataGridView dgv)
        {
            try
            {
                DataTable dt = new DataTable();
                cn.Open();
                cmd = new SqlCommand(" SELECT a.Codigo_Producto_Terminado as Codigo, a.Nombre_Producto_Terminado as Nombre, a.Precio_Venta as 'Precio Venta', a.Descripcion, b.Nombre_Categoria as 'Nombre Categoria' FROM Producto_Terminado a INNER JOIN Categoria_Productos b ON a.Codigo_Categoria_Producto = b.Codigo_Categoria_Producto ", cn);
                da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                dgv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No existen registros: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
        }

        public void BuscarPorCodigo(DataGridView dgv, int cod)
        {
            try
            {
                DataTable dt = new DataTable();
                cn.Open();
                cmd = new SqlCommand(" SELECT a.Codigo_Producto_Terminado as Codigo, a.Nombre_Producto_Terminado as Nombre, a.Precio_Venta as 'Precio Venta', a.Descripcion, b.Nombre_Categoria as 'Nombre Categoria' FROM Producto_Terminado a INNER JOIN Categoria_Productos b ON a.Codigo_Categoria_Producto = b.Codigo_Categoria_Producto where Codigo_Producto_Terminado = '" + cod + "'", cn);
                da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                dgv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No existen registros: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
        }

        public void BuscarPorNombre(DataGridView dgv, string nombre)
        {
            try
            {
                DataTable dt = new DataTable();
                cn.Open();
                cmd = new SqlCommand(" SELECT a.Codigo_Producto_Terminado as Codigo, a.Nombre_Producto_Terminado as Nombre, a.Precio_Venta as 'Precio Venta', a.Descripcion, b.Nombre_Categoria as 'Nombre Categoria' FROM Producto_Terminado a INNER JOIN Categoria_Productos b ON a.Codigo_Categoria_Producto = b.Codigo_Categoria_Producto where Nombre_Producto_Terminado LIKE '%" + nombre + "%'", cn);
                da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                dgv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No existen registros: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
        }

        public string Agregar_Producto_Terminado(string nom_producto_Terminado, double precio_producto_Terminado, string descripcion, int ccategoria)
        {
            string salida = "Agregado exitosamente";

            try
            {
                cn.Open();
                cmd = new SqlCommand("Insert into Producto_Terminado ( Nombre_Producto_Terminado, Precio_Venta, Descripcion, Codigo_Categoria_Producto) values ('" + nom_producto_Terminado + "', " + precio_producto_Terminado + ", '" + descripcion + "', " + ccategoria + " )", cn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                salida = "Proceso Denegado\n" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }
            return salida;
        }

        public string Modificar_Producto_Terminado(int Codigo, string NombrePT, double PrecioVenta, string Descripcion, int Categoria)
        {
            string salida = "Modificado Correctamente";
            try
            {
                cn.Open();
                cmd = new SqlCommand("Update Producto_Terminado set Nombre_Producto_Terminado = '" + NombrePT + "', Precio_Venta = " + PrecioVenta + ", Descripcion = '" + Descripcion + "', Codigo_Categoria_Producto = " + Categoria + " where Codigo_Producto_Terminado = " + Codigo + " ", cn);
                cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                salida = "Proceso Denegado\n" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }
            return salida;
        }

        // Esta consulta se usa para verificar si el usuario es cajero o gerente para volver a su menu correspondiente.

        public int BuscarTipoEmpleado(string nombre)
        {
            int codigo = 0;
            try
            {
                cn.Open();
                cmd = new SqlCommand(" Select [Codigo_Puesto] From [dbo].[Empleados] where [Nombre_Usuario] = '" + nombre + "' ", cn);
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    codigo = Convert.ToInt32(dr["Codigo_Puesto"].ToString());

                }
                dr.Close();


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }

            return codigo;
        }

        // Esta consulta extrae el codigo deL usuario

        public string BuscarCodigoUsuario(string usuario)
        {
            string codigo = "";
            try
            {
                cn.Open();
                cmd = new SqlCommand("Select Codigo_Empleado From Empleados where Nombre_Usuario = '" + usuario + "' ", cn);
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    codigo = dr["Codigo_Empleado"].ToString();

                }
                dr.Close();


            }
            catch (Exception ex)
            {
                MessageBox.Show("USUARIO NO ENCONTRADO" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }

            return codigo;
        }

        // Esta consulta extrae el codigo de impuesto

        public void BuscarCodigoArqueo(TextBox txtCodigo)
        {

            try
            {
                cn.Open();
                cmd = new SqlCommand("Select Codigo_Arqueo From Arqueo where Codigo_Estado = " + 5 + " ", cn);
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtCodigo.Text = dr["Codigo_Arqueo"].ToString();

                }
                dr.Close();


            }


            catch (Exception ex)
            {
                MessageBox.Show("CODIGO ARQUEO NO ENCONTRADO" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }

        }

        // Esta consulta extrae el codigo de impuesto

        public void BuscarCodigoImpuesto(DateTimePicker fechaImp)
        {


            try
            {
                cn.Open();
                cmd = new SqlCommand("Select Fecha_Inicio_Impuesto From Impuestos where Codigo_Estado =  " + 1 + "", cn);
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {

                    fechaImp.Text = dr["Fecha_Inicio_Impuesto"].ToString();

                }
                dr.Close();


            }


            catch (Exception ex)
            {
                MessageBox.Show("CODIGO DE IMPUESTO NO ENCONTRADO" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }


        }

        // Esta consulta almacena todos los datos de resumen factura
        public string AgregarResumenFactura(string fechaActual, string codigoEmpleado, string codigoCAI, string codigoImpuesto, string codigoArqueo, int tipoP, string CAI)
        {
            string salida = "Agregado exitosamente.";


            try
            {
                cn.Open();
                cmd = new SqlCommand("insert Into  [dbo].[Resumen_Ventas]([Fecha],[Codigo_Empleado],[Codigo_CAI],[Fecha_Inicio_Impuesto],[Codigo_Arqueo],[Codigo_Tipo_Pago], [CAI] ) Values( " + fechaActual + ", " + codigoEmpleado + ", " + codigoCAI + ", " + codigoImpuesto + ",  " + codigoArqueo + ", " + tipoP + ", " + CAI + ")", cn);
                cmd.ExecuteNonQuery();
            
            }
            catch (Exception ex)
            {
                salida = "Error\n" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }
            return salida;
        }

        // Esta consulta extrae el codigo de la factura recien hecha

        public int BuscarCodigoFactura(float cai)
        {
            int codigo = 0;
            try
            {
                cn.Open();
                cmd = new SqlCommand("select top 1 [Codigo_Ventas] from[dbo].[Resumen_Ventas] order by[Codigo_Ventas] desc", cn);
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    codigo = Convert.ToInt32(dr["Codigo_Ventas"].ToString());

                }
                dr.Close();


            }
            catch (Exception ex)
            {
                MessageBox.Show("FACTURA NO ENCONTRADA" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }

            return codigo;
        }

        // Esta consulta extrae el codigo de producto

        public int BuscarCodigoProducto(string nombre)
        {
            int codigo = 0;
            try
            {
                cn.Open();
                cmd = new SqlCommand("Select Codigo_Producto From Inventario_Productos where Nombre_Producto = '" + nombre + "' ", cn);
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    codigo = Convert.ToInt32(dr["Codigo_Producto"].ToString());

                }
                dr.Close();


            }
            catch (Exception ex)
            {
                MessageBox.Show("CODIGO PRODUCTO NO ENCONTRADO" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }

            return codigo;
        }

        // Esta consulta almacena todos los datos de detalles factura

        public string AgregarDetalleFactura(string nombreP, double precio, double cantidad)
        {
            string salida = "Agregado exitosamente.";


            try
            {
                cn.Open();
                cmd = new SqlCommand(" insert Into  Detalle_Ventas ([Codigo_Ventas],[Codigo_Producto_Terminado],[Precio],[Cantidad]) Values((select top 1[Codigo_Ventas] from[dbo].[Resumen_Ventas] order by[Codigo_Ventas] desc), (Select[Codigo_Producto_Terminado] from[dbo].[Producto_Terminado] where[Nombre_Producto_Terminado] = '" + nombreP + "'), " + precio + ", " + cantidad + ")", cn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                salida = "Error\n PRODUCTOS NO ALMACENADOS" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }
            return salida;
        }
        public string AgregarResumenFactura(string codigoEmpleado, string codigoCAI, string codigoArqueo, int tipoP, string CAI)
        {
            string salida = "Agregado exitosamente.";


            try
            {
                cn.Open();
                cmd = new SqlCommand("insert Into  Resumen_Ventas(Fecha,Codigo_Empleado,Codigo_CAI,Fecha_Inicio_Impuesto,Codigo_Arqueo,Codigo_Tipo_Pago, CAI ) Values(GETDATE(), " + codigoEmpleado + ", " + codigoCAI + ", (select Fecha_Inicio_Impuesto from[dbo].[Impuestos] where[Codigo_Estado] = 2), " + codigoArqueo + ", " + tipoP + ", " + CAI + ")", cn);

                cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                salida = "Error\n" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }
            return salida;
        }
        public int BuscarCodigoCAI()
        {
            int codigo = 0;
            try
            {
                cn.Open();
                cmd = new SqlCommand(" select [Codigo_CAI] from [dbo].[CAI] where [Codigo_Estado]= "+2+"", cn);
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    codigo = Convert.ToInt32(dr["Codigo_CAI"].ToString());

                }
                dr.Close();


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }

            return codigo;
        }
        public void BuscarCodigoCAI(TextBox CAI)
        {

            try
            {
                cn.Open();
                cmd = new SqlCommand("select [Codigo_CAI] from [dbo].[CAI] where [Codigo_Estado]= 2", cn);
                dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    CAI.Text = dr["Codigo_CAI"].ToString();

                }
                dr.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }

        }
        public DateTime BuscarFechaInicial()
        {
            string fecha = "";

            try
            {
                cn.Open();
                cmd = new SqlCommand("Select Fecha_Inicial from Arqueo  where Codigo_Estado = " + 5 + " ", cn);
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {

                    fecha= dr["Fecha_Inicial"].ToString();
                  
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            finally
            {
                cn.Close();
            }
            return Convert.ToDateTime(fecha); 
        }

        public int ValidarFacturaCod(int cod_factura)
        {
            int cont = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("(Select Codigo_Compra from [dbo].[Resumen_Compras] where Codigo_Compra = " + cod_factura + ")", cn);
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    cont++;
                }
                dr.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado\n" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
            return cont;

        }
        public void VisualizarFacturas(DataGridView dgvCompra)
        {
            try
            {
                DataTable dt = new DataTable();
                cn.Open();
                cmd = new SqlCommand("select a.Codigo_Compra as Codigo,a.Fecha,e.Nombre_Tipo_Pago as 'Tipo Pago',c.Nombre_Producto as Producto,d.Nombre_Proveedor as Proveedor,b.Precio as Precio ,b.Cantidad from [dbo].[Resumen_Compras] A inner join [dbo].[Detalle_Compras] B on a.Codigo_Compra = b.Codigo_Compra inner join [dbo].[Inventario_Productos] C on b.Codigo_Producto = c.Codigo_Producto inner join [dbo].[Proveedores] D on d.Codigo_Proveedor = a.Codigo_Proveedor inner join [dbo].[Tipo_Pago] E on a.Codigo_Tipo_Pago = e.Codigo_Tipo_Pago  where  a.Codigo_Estado = 2", cn);
                da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                dgvCompra.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No existen registros: " + ex.ToString());
            }
            finally
            {
                cn.Close();
            }
        }
        public void Buscar_Factura_Codigo(DataGridView dgv, double codigo)
        {
            try
            {
                cn.Open();
                da = new SqlDataAdapter("select a.Codigo_Compra,a.Fecha,e.Nombre_Tipo_Pago,c.Nombre_Producto,d.Nombre_Proveedor,b.Precio,b.Cantidad from [dbo].[Resumen_Compras] A inner join [dbo].[Detalle_Compras] B on a.Codigo_Compra = b.Codigo_Compra inner join [dbo].[Inventario_Productos] C on b.Codigo_Producto = c.Codigo_Producto inner join [dbo].[Proveedores] D on d.Codigo_Proveedor = a.Codigo_Proveedor inner join [dbo].[Tipo_Pago] E on a.Codigo_Tipo_Pago = e.Codigo_Tipo_Pago where a.Codigo_Compra = " + codigo + " ", cn);
                dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }

        }
        public void Buscar_Factura_Nombre(DataGridView dgv, string nombre)
        {
            try
            {
                cn.Open();
                da = new SqlDataAdapter("select a.Codigo_Compra,a.Fecha,e.Nombre_Tipo_Pago,c.Nombre_Producto,d.Nombre_Proveedor,b.Precio,b.Cantidad from [dbo].[Resumen_Compras] A inner join [dbo].[Detalle_Compras] B on a.Codigo_Compra = b.Codigo_Compra inner join [dbo].[Inventario_Productos] C on b.Codigo_Producto = c.Codigo_Producto inner join [dbo].[Proveedores] D on d.Codigo_Proveedor = a.Codigo_Proveedor inner join [dbo].[Tipo_Pago] E on a.Codigo_Tipo_Pago = e.Codigo_Tipo_Pago  where d.Nombre_Proveedor  LIKE '%" + nombre + "%' ", cn);
                dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Proceso Denegado" + ex.ToString());
            }
            finally
            {
                cn.Close();
            }

        }
        public void LlenarcmbProveedores(ComboBox cm)
        {
            try
            {
                cn.Open();
                cmd = new SqlCommand("Select Nombre_Proveedor from [dbo].[Proveedores]", cn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    cm.Items.Add(dr["Nombre_Proveedor".ToString()]);
                }
                dr.Close();
                cn.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show("No se lleno el combobox" + ex.ToString());
            }
        }

        public void LlenarcmbProducto(ComboBox cm)
        {
            try
            {
                cn.Open();
                cmd = new SqlCommand("Select Nombre_Producto,Codigo_Producto from[dbo].[Inventario_Productos]", cn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    cm.Items.Add(dr["Nombre_Producto".ToString()]);
                }
                dr.Close();
                cn.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show("No se lleno el combobox" + ex.ToString());
            }
        }

        public void LlenarcmbTipoPago(ComboBox ce)
        {
            try
            {
                cn.Open();
                cmd = new SqlCommand("Select Nombre_Tipo_Pago from [dbo].[Tipo_Pago]", cn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    ce.Items.Add(dr["Nombre_Tipo_Pago".ToString()]);
                }
                dr.Close();
                cn.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show("No se lleno el combobox" + ex.ToString());
            }
        }

        public void LlenarcmbImpuesto(ComboBox cq)
        {
            try
            {
                cn.Open();
                cmd = new SqlCommand("Select Impuesto from [dbo].[Impuestos]", cn);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    cq.Items.Add(dr["Impuesto".ToString()]);
                }
                dr.Close();
                cn.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show("No se lleno el combobox" + ex.ToString());
            }
        }
        public int CodigoProveedor(string proveedor)
        {
            int codigo = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("SELECT Codigo_Proveedor FROM Proveedores WHERE Nombre_Proveedor =  '" + proveedor + "' ", cn);
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    codigo = Convert.ToInt16(dr["Codigo_Proveedor"]);

                }
                dr.Close();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            finally
            {
                cn.Close();
            }
            return codigo;
        }

        public int CodigoTipoPago(string pago)
        {
            int codigo = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("SELECT Codigo_Tipo_Pago FROM Tipo_Pago WHERE Nombre_Tipo_Pago =  '" + pago + "' ", cn);
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    codigo = Convert.ToInt16(dr["Codigo_Tipo_Pago"]);

                }
                dr.Close();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            finally
            {
                cn.Close();
            }
            return codigo;
        }


        public string Impuesto(string isv)
        {
            String codigo = "a";

            try
            {
                cn.Open();
                cmd = new SqlCommand("SELECT Fecha_Inicio_Impuesto FROM Impuestos WHERE Impuesto =  '" + isv + "' ", cn);
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    codigo = Convert.ToString(dr["Fecha_Inicio_Impuesto"]);

                }
                dr.Close();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            finally
            {
                cn.Close();
            }
            return codigo;
        }
        public int CodigoProducto(string nombre)
        {
            int codigo = 0;

            try
            {
                cn.Open();
                cmd = new SqlCommand("SELECT Codigo_Producto FROM Inventario_Productos WHERE Nombre_Producto =  '" + nombre + "' ", cn);
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    codigo = Convert.ToInt16(dr["Codigo_Producto"]);

                }
                dr.Close();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            finally
            {
                cn.Close();
            }
            return codigo;
        }

        public string agregar_FacturaCompra(int codigo, DateTime fecha, int pago, int proveedor)
        {
            string salida = "Agregado exitosamente";

            try
            {
                cn.Open();
                cmd = new SqlCommand("Insert into Resumen_Compras (Codigo_Compra,Fecha,Codigo_Estado,Codigo_Tipo_Pago,Codigo_Proveedor) values ('" + codigo + "', '" + fecha + "'," + 2 + " ," + pago + ", " + proveedor + ")", cn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                salida = "Proceso Denegado\n" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }
            return salida;
        }

        public string Agregar_FacturaCompraDetalle(int codigo, int CodProducto, float precio, int cantidad)
        {
            string salida = "Agregado Existosamente";
            try
            {
                cn.Open();
                cmd = new SqlCommand("Insert into Detalle_Compras (Codigo_Compra,Codigo_Producto,Precio,Cantidad) values (" + codigo + ", " + CodProducto + " ," +  precio + " ," + cantidad + ")", cn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                salida = "Proceso Denegado\n" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }

            return salida;
        }
        public string ModificarResumenFactura(DateTime fecha, int codTipoP, int codProveedores, int codigo)
        {
            string salida = "Modificado Correctamente";
            try
            {
                cn.Open();
                cmd = new SqlCommand("Update[dbo].[Resumen_Compras] set Fecha = '" + fecha + "', Codigo_Tipo_Pago = " + codTipoP + ",Codigo_Proveedor = " + codProveedores + " where  Codigo_Compra = " + codigo + " ", cn);
                cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                salida = "Proceso Denegado\n" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }

            return salida;
        }
        public string ModificarDetalleFactura(double precio, int cantidad, int codigo, int codnuevo)
        {
            string salida = "Modificado Correctamente";
            try
            {
                cn.Open();
                cmd = new SqlCommand("Update[dbo].[Detalle_Compras] set Precio = " + precio + ", Cantidad = " + cantidad + ",Codigo_Producto = " + codnuevo + " where  Codigo_Compra = " + codigo + " ", cn);
                cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                salida = "Proceso Denegado\n" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }

            return salida;
        }
        public string EliminarFactura(int codigo)
        {

            string salida = "Los cambios han sido efectuados con exito";

            try
            {
                cn.Open();
                cmd = new SqlCommand("Update [dbo].[Resumen_Compras] set Codigo_Estado = 3 where Codigo_Compra = " + codigo + " ", cn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                salida = "Proceso Denegado\n" + ex.ToString();
            }
            finally
            {
                cn.Close();
            }

            return salida;
        }
    }


}

