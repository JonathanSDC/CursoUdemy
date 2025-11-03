namespace CapaEntidad
{
    public class CECliente // Clase de entidad que representa a un cliente con sus datos principales (Id, Nombre, Apellido y Foto)
    {
        public int Id { get; set; }

        public string Nombre { get; set; }
        public string Apelldo { get; set; }
        public string Foto { get; set; }
    }
} //representa la tabla Clientes en la base de datos (Id, Nombre, Apellido, Foto)
