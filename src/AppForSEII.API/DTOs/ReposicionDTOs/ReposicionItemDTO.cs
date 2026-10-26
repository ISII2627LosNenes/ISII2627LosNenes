namespace AppForSEII.API.DTOs.ReposicionDTOs
{
    public class ReposicionItemDTO
    {
        public ReposicionItemDTO(int libroId, string titulo, string autor, int cantidadReposicion, decimal precioReposicion)
        {
            LibroId = libroId;
            Titulo = titulo;
            Autor= autor;
            CantidadReposicion = cantidadReposicion;
            PrecioReposicion = precioReposicion;

        }

        public int LibroId { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser 1 o mayor")]
        public int CantidadReposicion { get; set; }

        [DataType(System.ComponentModel.DataAnnotations.DataType.Currency)]
        public decimal PrecioReposicion { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is ReposicionItemDTO dTO &&
                LibroId == dTO.LibroId &&
                Titulo == dTO.Titulo &&
                Autor == dTO.Autor &&
                CantidadReposicion == dTO.CantidadReposicion &&
                PrecioReposicion == dTO.PrecioReposicion;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(LibroId, Titulo, Autor, CantidadReposicion, PrecioReposicion);
        }
    }
}