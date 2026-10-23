namespace AppForSEII.API.DTOs.SubastaDTOs
{
    public class SubastaItemDTO
    {
        public SubastaItemDTO(int subastaID, string? descripcion , decimal precioPuja, string libroTitulo, string genero)
        {
            SubastaID = subastaID;
            Descripcion = descripcion;
            PrecioPuja = precioPuja;
            LibroTitulo = libroTitulo;
            Genero = genero;
        }

        public int SubastaID { get; set; }
        public string? Descripcion { get; set; }
        public decimal PrecioPuja { get; set; }


        public string LibroTitulo { get; set; }
        public string Genero { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is SubastaItemDTO dTO &&
                   SubastaID == dTO.SubastaID &&
                   Descripcion == dTO.Descripcion &&
                   PrecioPuja == dTO.PrecioPuja &&
                   LibroTitulo == dTO.LibroTitulo &&
                   Genero == dTO.Genero;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(SubastaID, Descripcion, PrecioPuja, LibroTitulo, Genero);
        }
    }

}
