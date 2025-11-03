using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaEntidad;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FrClientes : Form // Formulario principal para gestionar clientes
    {
        CNCliente nCliente = new CNCliente(); // Instancia de la capa de negocio para acceder a las operaciones CRUD
        public FrClientes()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LimpiarForm();
        }

        private void LimpiarForm() 
        {
            txtID.Value = 0;
            txtNombre.Text = string.Empty;
            txtApellido.Text = string.Empty;
            picFoto.Image = null;
        } // Método reutilizable para reiniciar el formulario
        private void FrClientes_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            gridDatos.DataSource = nCliente.ObtenerDatos().Tables["tbl"];
        }// Llama a la capa de negocio para obtener registros y mostrarlos en el DataGridView

        private void lnkFoto_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.FileName = string.Empty;


            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                picFoto.Load(openFileDialog1.FileName);// Permite seleccionar y cargar una foto en el PictureBox
            }

            openFileDialog1.FileName = string.Empty;
        }

        private void picFoto_Click(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            bool result;

            CECliente cECliente = new CECliente();
            cECliente.Id = (int)txtID.Value;
            cECliente.Nombre = txtNombre.Text;
            cECliente.Apelldo = txtApellido.Text;
            cECliente.Foto = picFoto.ImageLocation;

            result = nCliente.ValidarDatos(cECliente);

            if (result == false) return;// Valida los datos antes de guardar

            if (cECliente.Id == 0)
            {
                nCliente.CrearCliente(cECliente);
            }
            else 
            {
                nCliente.EditarCliente(cECliente);
            }

               
            CargarDatos();
            LimpiarForm();

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtID.Value == 0) return;

            if (MessageBox.Show("Deseas eliminar el registro?","Titulo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Crea un objeto cliente solo con el Id para eliminarlo
                CECliente cE = new CECliente();
                cE.Id = (int)txtID.Value;
                nCliente.EliminarCliente(cE);
                CargarDatos();
                LimpiarForm();
            }
        }

        private void gridDatos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Al hacer doble clic en una fila, carga los datos en el formulario para editar
            txtID.Value = (int)gridDatos.CurrentRow.Cells["id"].Value;
            txtNombre.Text = gridDatos.CurrentRow.Cells["nombre"].Value.ToString();
            txtApellido.Text = gridDatos.CurrentRow.Cells["apellido"].Value.ToString();
            picFoto.Load(gridDatos.CurrentRow.Cells["Foto"].Value.ToString());
        }
    }
}
