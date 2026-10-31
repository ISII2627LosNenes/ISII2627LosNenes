namespace AppForSEII.API.DTOs.ResenaDTO
{
    public class ResenaItemDTO
    {

        public ResenaItemDTO(int libroId, string titulo, string tipoLibro, string editorial, int calificacion, string? descripcion, decimal precio)
        {
            LibroId = libroId;
            Titulo = titulo;
            TipoLibro = tipoLibro;
            Editorial = editorial;
            Calificacion = calificacion;
            Descripcion = descripcion;
            Precio = precio;
        }
        
        [Required(ErrorMessage = "El ID del libro es obligatorio")]
        public int LibroId { get; set; }

        [Required(ErrorMessage = "El titulo del libro es obligatorio")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "El tipo del libro es obligatorio")]
        public string TipoLibro { get; set; }

        [Required(ErrorMessage = "La editorial del libro es obligatorio")]
        public string Editorial { get; set; } 

        [Required(ErrorMessage = "La calificación es obligatoria")]
        [Range(1, 5, ErrorMessage = "La calificación debe estar entre 1 y 5")]
        public int Calificacion { get; set; }

        [StringLength(100, MinimumLength = 20, ErrorMessage = "La descripción debe tener entre 20 y 100 caracteres")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "El precio del libro es obligatorio")]
        public decimal Precio {get; set;}

        public override bool Equals(object? obj)
        {
            return obj is ResenaItemDTO dTO &&
                   LibroId == dTO.LibroId &&
                   Titulo == dTO.Titulo &&
                   TipoLibro == dTO.TipoLibro &&
                   Editorial == dTO.Editorial &&
                   Calificacion == dTO.Calificacion &&
                   Descripcion == dTO.Descripcion &&
                   Precio == dTO.Precio;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(LibroId, Titulo, TipoLibro, Editorial, Calificacion, Descripcion, Precio);
        }

    }
}