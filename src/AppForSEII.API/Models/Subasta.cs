namespace AppForSEII.API.Models
{
    public class Subasta
    {
       
        public Subasta()
        {
            SubastaItems = new List<SubastaItem>();
        }

        public Subasta(int id, DateTime fechasubasta, decimal precio, IList<SubastaItem> subastaItems, MetodoPago metodopago, ApplicationUser cliente, string? descripcion)
        {
            Id = id;
            FechaSubasta = fechasubasta;
            PrecioSubasta = precio;
            SubastaItems = subastaItems;
            MetodoPago = metodopago;
            Cliente = cliente;
            MetodoPagoID = metodopago.Id;
            Descripcion = descripcion;

        }
        [Key]
        public int Id{get;set;}

        [Required(ErrorMessage = "La fecha de la subasta es obligatoria")]
        [DataType(System.ComponentModel.DataAnnotations.DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime FechaSubasta{get;set;}

        [Required(ErrorMessage = "El precio de la subasta es obligatorio")]
        [DataType(System.ComponentModel.DataAnnotations.DataType.Currency)]
        [Precision(5, 2)]
        public decimal PrecioSubasta{get;set;}

        public IList<SubastaItem> SubastaItems { get; set; } 

        [Required(ErrorMessage = "El método de pago es obligatorio")]
        public MetodoPago MetodoPago { get; set; }

          [StringLength(100, MinimumLength = 20, ErrorMessage = "La descripción debe tener entre 20 y 100 caracteres.")]
        public string? Descripcion { get; set; }

        public int MetodoPagoID { get; set; }

        [Required(ErrorMessage = "El cliente es obligatorio")]
        public ApplicationUser Cliente { get; set; }


    }

}