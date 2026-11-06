namespace AppForSEII.API.Models
{
    public class Libro
    {
        public Libro()
        {
            CompraItems = new List<CompraItem>();
            ResenaItems = new List<ResenaItem>();
            ReposicionItems = new List<ReposicionItem>();
            SubastaItems = new List<SubastaItem>();
        }
        public Libro(int id, Genero genero, int generoId, Editorial editorial, int editorialId, string titulo, string tipoLibro, string autor, int calificacionMedia,DateTime fechaSubasta , DateTime fechaLanzamiento, decimal precioCompra,decimal precioPuja ,decimal precioReposicion, int stock , IList<CompraItem> compraItems, IList<ResenaItem> resenaItems, IList<SubastaItem> subastaItems, IList<ReposicionItem> reposicionItems)
        {
            Id = id;
            Titulo = titulo;
            GeneroId = generoId;
            Genero = genero;
            EditorialId = editorialId;
            Editorial = editorial;
            TipoLibro = tipoLibro;
            Autor = autor;
            CalificacionMedia = calificacionMedia;
            FechaSubasta = fechaSubasta;
            FechaLanzamiento = fechaLanzamiento;
            PrecioPuja = precioPuja;
            PrecioReposicion=precioReposicion;
            Stock = stock;
            PrecioCompra = precioCompra;
            CompraItems = compraItems;
            ResenaItems = resenaItems;
            SubastaItems = subastaItems;
            ReposicionItems = reposicionItems;
        }

        //Constructor para el caso de uso Comprar
        public Libro( int id, string titulo, int stock, decimal precioCompra, Genero genero, Editorial editorial, DateTime fechaLanzamiento, string tipoLibro, string autor)
        {
            Id = id;
            Titulo = titulo;
            Stock = stock;
            PrecioCompra = precioCompra;
            Genero = genero;
            Editorial = editorial;
            FechaLanzamiento = fechaLanzamiento;
            TipoLibro = tipoLibro;
            Autor = autor;
        }

        [Key]
        public int Id{get;set;}

        [Required(ErrorMessage = "El título es obligatorio.")]
        public string Titulo{get;set;}

        [Required(ErrorMessage = "El tipo de libro es obligatorio.")]
        [StringLength(50, MinimumLength = 10, ErrorMessage = "El tipo de libro debe tener entre 10 y 50 caracteres.")]
        public string TipoLibro{get;set;}

        [Required(ErrorMessage = "El autor es obligatorio.")]
        public string Autor{get;set;}


        [Range(1,5, ErrorMessage = "Calificación media tiene que estar entre 1 y 5")]
        public int CalificacionMedia{get;set;}

         [DataType(System.ComponentModel.DataAnnotations.DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime FechaLanzamiento{get;set;}

        [DataType(System.ComponentModel.DataAnnotations.DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime FechaSubasta{get;set;}

        [Precision(10, 2)]
        public decimal PrecioPuja { get; set; }

         [Precision(10, 2)]
        public decimal PrecioCompra { get; set; }

        [Precision(10, 2)]
        public decimal PrecioReposicion { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
        public int Stock { get; set; }


        [Required(ErrorMessage = "El género es obligatorio.")]
        public Genero Genero { get; set; }
        public int GeneroId { get; set; }

        [Required(ErrorMessage = "La editorial es obligatoria.")]
        public Editorial Editorial { get; set; }
        public int EditorialId { get; set; }

        public IList<CompraItem> CompraItems { get; set; } = new List<CompraItem>();

        public IList<ResenaItem> ResenaItems { get; set; } = new List<ResenaItem>();
        
        public IList<ReposicionItem> ReposicionItems { get; set; } = new List<ReposicionItem>();

        public IList<SubastaItem> SubastaItems { get; set; } = new List<SubastaItem>();
    }
}