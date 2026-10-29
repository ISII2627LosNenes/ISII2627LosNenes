namespace AppForSEII.API.DTOs.ResenaDTO
{
    public class ResenaForCreateDTO  //en este DTO tenemos los datos que le pide al usuario para crear una reseña, y ademas tenemos una lista de ResenaItemDTO que son los libros que el usuario quiere reseñar
    {
        public ResenaForCreateDTO()
        {
            ResenaItems = new List<ResenaItemDTO>();
        }

        public ResenaForCreateDTO(IList<ResenaItemDTO> resenaItems, string nombreUsuario, string apellidoUsuario, string direccionUsuario, string telefonoUsuario, string titulo)
        {
            ResenaItems = resenaItems;
            NombreUsuario = nombreUsuario;
            ApellidoUsuario = apellidoUsuario;
            DireccionUsuario = direccionUsuario;
            TelefonoUsuario = telefonoUsuario;
            Titulo = titulo;
        }



        public IList<ResenaItemDTO> ResenaItems { get; set; } = new List<ResenaItemDTO>();  //lista donde tenemos los libros (ResenaItemDTO) que el usuario quierre reseñar, cada libro tiene su id, titulo, tipo de libro, editorial, calificacion y descripcion

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string NombreUsuario { get; set; }
        [Required(ErrorMessage = "El apellido es obligatorio")]
        public string ApellidoUsuario { get; set; }
        [Required(ErrorMessage = "La dirección es obligatoria")]
        public string DireccionUsuario { get; set; }
        [Required(ErrorMessage = "El teléfono es obligatorio")]
        public string TelefonoUsuario { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(20, MinimumLength = 10, ErrorMessage = "El título debe tener entre 10 y 20 caracteres")]
        public string Titulo { get; set; }


        public override bool Equals(object? obj)
        {
            return obj is ResenaForCreateDTO dTO &&
                   EqualityComparer<IList<ResenaItemDTO>>.Default.Equals(ResenaItems, dTO.ResenaItems) &&
                   NombreUsuario == dTO.NombreUsuario &&
                   ApellidoUsuario == dTO.ApellidoUsuario &&
                   DireccionUsuario == dTO.DireccionUsuario &&
                   TelefonoUsuario == dTO.TelefonoUsuario &&
                   Titulo == dTO.Titulo;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ResenaItems, NombreUsuario, ApellidoUsuario, DireccionUsuario, TelefonoUsuario, Titulo);
        }
    }
}