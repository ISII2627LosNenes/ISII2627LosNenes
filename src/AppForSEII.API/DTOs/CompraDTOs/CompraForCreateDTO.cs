namespace AppForSEII.API.DTOs.CompraDTOs
{

    public class CompraForCreateDTO
    {
        
        public CompraForCreateDTO(string nombreCliente, string apellidosCliente, string direccion, string telefono, string metodoPago, string? codigoDescuento, IList<CompraItemDTO> librosComprados)
        {
            NombreCliente = nombreCliente;
            ApellidosCliente = apellidosCliente;
            Direccion = direccion;
            Telefono = telefono;
            MetodoPago = metodoPago;
            CodigoDescuento = codigoDescuento;
            LibrosComprados = librosComprados;
        }

        public CompraForCreateDTO()
        {
            LibrosComprados = new List<CompraItemDTO>();
        }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string NombreCliente { get; set; }

        [Required(ErrorMessage = "Los apellidos son obligatorios")]
        public string ApellidosCliente { get; set; }

        [Required(ErrorMessage = "La dirección es obligatoria")]
        public string Direccion { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "El método de pago es obligatorio")]
        public string MetodoPago { get; set; }

        [StringLength(10, MinimumLength = 5, ErrorMessage = "El código de descuento debe tener entre 5 y 10 caracteres")]
        public string? CodigoDescuento { get; set; }

        [Required(ErrorMessage = "Debe haber al menos un libro en la compra")]
        public IList<CompraItemDTO> LibrosComprados { get; set; }

        public decimal PrecioTotal
        {
            get
            {
                return LibrosComprados.Sum(libro => libro.PrecioCompra * libro.Cantidad);
            }
        }

        public override bool Equals(object? obj)
        {
            return obj is CompraForCreateDTO dTO &&
                NombreCliente == dTO.NombreCliente &&
                ApellidosCliente == dTO.ApellidosCliente &&
                Direccion == dTO.Direccion &&
                Telefono == dTO.Telefono &&
                MetodoPago == dTO.MetodoPago &&
                CodigoDescuento == dTO.CodigoDescuento &&
                LibrosComprados.SequenceEqual(dTO.LibrosComprados) &&
                PrecioTotal == dTO.PrecioTotal;

        }

        public override int GetHashCode()
        {
            return HashCode.Combine(NombreCliente, ApellidosCliente, Direccion, Telefono, MetodoPago, CodigoDescuento, LibrosComprados);
        }



    }



}