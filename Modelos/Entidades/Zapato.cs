using Modelos.Conexion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Modelos.Entidades
{
    public class Zapato
    {
        private int idZapato;
        private int idCategoria;
        private string nombre;
        private double precio;
        private string imageURL;
        private DateTime fechaCreacion;

        public int IdZapato { get => idZapato; set => idZapato = value; }
        public int IdCategoria { get => idCategoria; set => idCategoria = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public double Precio { get => precio; set => precio = value; }
        public string ImageURL { get => imageURL; set => imageURL = value; }
        public DateTime FechaCreacion { get => fechaCreacion; set => fechaCreacion = value; }

        public static DataTable cargarZapato()
        {
            try
            {
                SqlConnection conexion = ConexionDB.Conectar();
                string cadena = "select *from vistaCategoria;";
                SqlDataAdapter add = new SqlDataAdapter(cadena, conexion);
                DataTable tablaCarga = new DataTable();
                add.Fill(tablaCarga);
                return tablaCarga;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los zapatos: {ex.Message}", "Error de carga", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

        }

        public bool insertarZapatos()
        {
            try
            {
                SqlConnection conexion = ConexionDB.Conectar();
                string consultaQueryInsert = "insert into Zapatos (CategoriaId, Nombre, Precio, ImagenURL, FechaCreacion) values(@CategoriaId, @Nombre, @Precio, @ImagenURL, @FechaCreacion);";
                SqlCommand insertar = new SqlCommand(consultaQueryInsert, conexion);
                insertar.Parameters.AddWithValue("@CategoriaId", idCategoria);
                insertar.Parameters.AddWithValue("@Nombre", nombre);
                insertar.Parameters.AddWithValue("@Precio", precio);
                insertar.Parameters.AddWithValue("@ImagenURL", imageURL);
                insertar.Parameters.AddWithValue("@FechaCreacion", fechaCreacion);
                insertar.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Verifica si la consulta de insertar esta correcta" + ex, "Error al insertar datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool eliminarZapato(int id)
        {
            try
            {
                SqlConnection conectar = ConexionDB.Conectar();
                string ConsultaDelete = "Delete from zapatos where id=@id";
                SqlCommand delete = new SqlCommand(ConsultaDelete, conectar);
                delete.Parameters.AddWithValue("@id", id);
                delete.ExecuteNonQuery ();
                return true;
            }
            catch (Exception ex)
            {
                return false;

            }
        }
    }
}
