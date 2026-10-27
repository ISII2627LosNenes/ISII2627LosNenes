namespace AppForSEII.API.DTOs.SubastaDTOs
{
    public class SubastaItemDTO
    {
        public SubastaItemDTO()
        {
        }

        public SubastaItemDTO(string libroTitulo, string autor, string editorial, decimal precioPuja, string? descripcion = null)
        {
            LibroTitulo = libroTitulo;
            Autor = autor;
            Editorial = editorial;
            PrecioPuja = precioPuja;
            Descripcion = descripcion;
        }

        public string LibroTitulo { get; set; } = null!;
        public string Autor { get; set; } = null!;
        public string Editorial { get; set; } = null!;
        public decimal PrecioPuja { get; set; }
        public string? Descripcion { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is SubastaItemDTO dTO &&
                   LibroTitulo == dTO.LibroTitulo &&
                   Autor == dTO.Autor &&
                   Editorial == dTO.Editorial &&
                   PrecioPuja == dTO.PrecioPuja &&
                   Descripcion == dTO.Descripcion;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(LibroTitulo, Autor, Editorial, PrecioPuja, Descripcion);
        }
    }
}