using System;
using System.Windows.Forms;
using CapaEntidad;
using CapaDatos;
using Org.BouncyCastle.Asn1.Cmp;
using System.Data;

namespace CapaNegocio
{
    public class CNCliente
    {
        CDCliente dCliente = new CDCliente(); // Instancia de la capa de datos para ejecutar operaciones CRUD en la base de datos
        public bool ValidarDatos(CECliente cliente) 
        {
            bool result = true;

            //Validaciones por si hay campos vacios
            if (cliente.Nombre == string.Empty)
            {
                result = false;
                MessageBox.Show("El nombre es obligatorio");
            }
            if (cliente.Apelldo == string.Empty)
            {
                result = false;
                MessageBox.Show("El Apellido es obligatorio");
            }
            if (cliente.Foto == null)
            {
                result = false;
                MessageBox.Show("La foto es obligatorio");
            }

            return result;
        }

        public void PruebaMysql() 
        {
            dCliente.PruebaConexion(); // Método de prueba para verificar la conexión con la base de datos
        }
        
        public void CrearCliente(CECliente cE)
        {
            dCliente.Crear(cE);// Llama a la capa de datos para insertar un nuevo cliente
        }

        public DataSet ObtenerDatos() 
        {
            return dCliente.Listar();// Llama a la capa de datos para obtener todos los registros de clientes
        }
        public void EditarCliente(CECliente cE)
        {
            dCliente.Editar(cE);// Llama a la capa de datos para actualizar un cliente existente
        }
        public void EliminarCliente(CECliente cE)
        {
            dCliente.Eliminar(cE);// Llama a la capa de datos para eliminar un cliente por su Id
        }
    }

}
