using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using CapaEntidad;
using System.Data;

namespace CapaDatos
{
    public class CDCliente
    {
        string cadenaConexion = "Server=localhost;User=root;Password=123456;Port=;database=curso_udemy";

        public void PruebaConexion() 
        {
            MySqlConnection mySqlConnection = new MySqlConnection(cadenaConexion);  // Cadena de conexión a la base de datos MariaDB/MySQL
            try
            {
                mySqlConnection.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar" + ex.Message);
                return;
            }
            mySqlConnection.Close();
            MessageBox.Show("Conectado");
        }
      
        public void Crear(CECliente cE) // Inserta un nuevo cliente en la tabla
        {
            MySqlConnection mySqlConnection = new MySqlConnection(cadenaConexion);
            mySqlConnection.Open();
            string Query = "INSERT INTO `clientes` (`Nombre`, `Apellido`, `Foto`) VALUES ('" + cE.Nombre + "', '" + cE.Apelldo + "', '" + MySql.Data.MySqlClient.MySqlHelper.EscapeString(cE.Foto) + "');";
            MySqlCommand mySqlCommand = new MySqlCommand(Query, mySqlConnection);
            mySqlCommand.ExecuteNonQuery();
            mySqlConnection.Close();
            MessageBox.Show("Registro creado");
        }

        public void Editar(CECliente cE)
        {// Actualiza un cliente existente según su Id
            MySqlConnection mySqlConnection = new MySqlConnection(cadenaConexion);
            mySqlConnection.Open();
            string Query = "UPDATE `clientes` SET `Nombre`='" + cE.Nombre + "', `Apellido`='" + cE.Apelldo + "', `Foto`='" + MySql.Data.MySqlClient.MySqlHelper.EscapeString(cE.Foto) + "' WHERE  `ID`="+ cE.Id +";";
            MySqlCommand mySqlCommand = new MySqlCommand(Query, mySqlConnection);
            mySqlCommand.ExecuteNonQuery();
            mySqlConnection.Close();
            MessageBox.Show("Registro Actualizado");
        }

        public void Eliminar(CECliente cE)
        {// Elimina un cliente de la tabla según su Id
            MySqlConnection mySqlConnection = new MySqlConnection(cadenaConexion);
            mySqlConnection.Open();
            string Query = "DELETE FROM `clientes` WHERE  `ID`="+ cE.Id +";";
            MySqlCommand mySqlCommand = new MySqlCommand(Query, mySqlConnection);
            mySqlCommand.ExecuteNonQuery();
            mySqlConnection.Close();
            MessageBox.Show("Registro Eliminado");
        }

        public DataSet Listar()
        {// Obtiene todos los clientes y los devuelve en un DataSet
            MySqlConnection mySqlConnection = new MySqlConnection(cadenaConexion);
            mySqlConnection.Open();
            string Query = "SELECT * FROM `clientes` LIMIT 1000;";
            MySqlDataAdapter adaptador;
            DataSet dataSet = new DataSet();

            adaptador = new MySqlDataAdapter(Query, mySqlConnection);
            adaptador.Fill(dataSet, "tbl");//llenamos el datset

            return dataSet;
        }
    }
}
