namespace AppForSEII.API.DTOs.ResenaDTO
{
    public class ResenaItemDTO
    {

        public ResenaItemDTO(int libroId, string titulo, string tipoLibro, string editorial, int calificacion, string? descripcion)
        {
            LibroId = libroId;
            Titulo = titulo;
            TipoLibro = tipoLibro;
            Editorial = editorial;
            Calificacion = calificacion;
            Descripcion = descripcion;
        }
        
        public int LibroId { get; set; }
        public string Titulo { get; set; }
        public string TipoLibro { get; set; }
        public string Editorial { get; set; } 
        public int Calificacion { get; set; }
        public string? Descripcion { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is ResenaItemDTO dTO &&
                   LibroId == dTO.LibroId &&
                   Titulo == dTO.Titulo &&
                   TipoLibro == dTO.TipoLibro &&
                   Editorial == dTO.Editorial &&
                   Calificacion == dTO.Calificacion &&
                   Descripcion == dTO.Descripcion;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(LibroId, Titulo, TipoLibro, Editorial, Calificacion, Descripcion);
        }

    }
}