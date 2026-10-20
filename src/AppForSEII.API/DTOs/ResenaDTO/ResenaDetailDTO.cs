namespace AppForSEII.API.DTOs.ResenaDTO
{
    public class ResenaDetailDTO : ResenaForCreateDTO
    {
        public ResenaDetailDTO(IList<ResenaItemDTO> resenaItems, string nombreUsuario, string apellidoUsuario, string direccionUsuario, string telefonoUsuario, string titulo, int id, DateTime fechaResena)
            : base(resenaItems, nombreUsuario, apellidoUsuario, direccionUsuario, telefonoUsuario, titulo)
        {
            Id = id;
            FechaResena = fechaResena;
        }

        public int Id { get; set; }

        public DateTime FechaResena { get; set; }  //preguntar si lo tenog que pasar como parametro o que, o usar funcion que usa en RentalForCreateDTO

        public override bool Equals(object? obj)
        {
            return obj is ResenaDetailDTO dTO &&
                   base.Equals(obj) &&
                   Id == dTO.Id &&
                   FechaResena == dTO.FechaResena;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(base.GetHashCode(), Id, FechaResena);
        }
    }
}