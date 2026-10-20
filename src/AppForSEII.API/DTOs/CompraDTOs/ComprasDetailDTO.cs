namespace AppForSEII.API.DTOs.CompraDTOs
{
    public class ComprasDetailDTO
    {
        
        public ComprasDetailDTO(int id, DateTime fechaCompra, decimal precioTotal, string nombreCliente, string apellidosCliente, string direccion, string telefono, string metodoPago, string? codigoDescuento, IList<CompraItemDTO> librosComprados)
        {
            Id = id;
            FechaCompra = fechaCompra;
            PrecioTotal = precioTotal;
            NombreCliente = nombreCliente;
            ApellidosCliente = apellidosCliente;
            Direccion = direccion;
            Telefono = telefono;
            MetodoPago = metodoPago;
            CodigoDescuento = codigoDescuento;
            LibrosComprados = librosComprados;
        }

        public int Id { get; set; }

        [DataType(System.ComponentModel.DataAnnotations.DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime FechaCompra { get; set; }

        [DataType(System.ComponentModel.DataAnnotations.DataType.Currency)]
        public decimal PrecioTotal { get; set; }

        public string NombreCliente { get; set; }
        public string ApellidosCliente { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string MetodoPago { get; set; }
        public string? CodigoDescuento { get; set; }
        public IList<CompraItemDTO> LibrosComprados { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is ComprasDetailDTO dTO &&
                Id == dTO.Id &&
                FechaCompra == dTO.FechaCompra &&
                PrecioTotal == dTO.PrecioTotal &&
                NombreCliente == dTO.NombreCliente &&
                ApellidosCliente == dTO.ApellidosCliente &&
                Direccion == dTO.Direccion &&
                Telefono == dTO.Telefono &&
                MetodoPago == dTO.MetodoPago &&
                CodigoDescuento == dTO.CodigoDescuento &&
                LibrosComprados.SequenceEqual(dTO.LibrosComprados);
                
        }

        public override int GetHashCode()
        {
            //Utilizo new HasCode() porque HashCode.Combine() solo deja 8 parámetros y aquí tenemos 9.
            var hash = new HashCode();
            hash.Add(Id);
            hash.Add(FechaCompra);
            hash.Add(PrecioTotal);
            hash.Add(NombreCliente);
            hash.Add(ApellidosCliente);
            hash.Add(Direccion);
            hash.Add(Telefono);
            hash.Add(MetodoPago);
            hash.Add(CodigoDescuento);
            return hash.ToHashCode();
        }

    }
}