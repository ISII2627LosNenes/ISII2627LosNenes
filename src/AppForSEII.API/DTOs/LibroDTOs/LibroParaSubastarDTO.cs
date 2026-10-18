

namespace AppForSEII.API.DTOs.LibroDTOs
{
    public class LibroParaSubastarDTO
    {
        public LibroParaSubastarDTO(int id, string titulo, string tipoLibro, string genero, string editorial, string autor, decimal precioInicial, DateTime fechaSubasta, decimal precioCompra)
        {
            Id = id;
            Titulo = titulo;
            TipoLibro = tipoLibro;
            Genero = genero;
            Editorial = editorial;
            Autor = autor;
            PrecioInicial = precioInicial;
            FechaSubasta = fechaSubasta;
            PrecioCompra = precioCompra;
        }

        public int Id { get; set; }

        public string Titulo { get; set; }

        [StringLength(50, MinimumLength = 10, ErrorMessage = "El tipo de libro debe tener entre 10 y 50 caracteres.")]
        public string TipoLibro { get; set; }

        public string Genero { get; set; }

        public string Editorial { get; set; }

        public string Autor { get; set; }

        [DataType(System.ComponentModel.DataAnnotations.DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime FechaSubasta { get; set; }

        [DataType(System.ComponentModel.DataAnnotations.DataType.Currency)]
        public decimal PrecioInicial { get; set; }

        [DataType(System.ComponentModel.DataAnnotations.DataType.Currency)]
        public decimal PrecioCompra { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is LibroParaSubastarDTO dTO &&
                   Id == dTO.Id &&
                   Titulo == dTO.Titulo &&
                   TipoLibro == dTO.TipoLibro &&
                   Genero == dTO.Genero &&
                   Editorial == dTO.Editorial &&
                   Autor == dTO.Autor &&
                   PrecioInicial == dTO.PrecioInicial && 
                   FechaSubasta == dTO.FechaSubasta &&
                   PrecioCompra == dTO.PrecioCompra;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Titulo, TipoLibro, Autor, PrecioInicial, FechaSubasta, PrecioCompra);
        }
    }
}