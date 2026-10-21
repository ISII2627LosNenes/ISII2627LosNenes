namespace AppForSEII.API.DTOs.CompraDTOs
{
    public class ComprasDetailDTO : CompraForCreateDTO
    {
        
        public ComprasDetailDTO(int id, DateTime fechaCompra, decimal precioTotal, string nombreCliente, string apellidosCliente, string direccion, string telefono, string metodoPago, string? codigoDescuento, IList<CompraItemDTO> librosComprados)
            : base(nombreCliente, apellidosCliente, direccion, telefono, metodoPago, codigoDescuento, librosComprados)
        {
            Id = id;
            FechaCompra = fechaCompra;
            PrecioTotal = precioTotal;
            
        }

        public int Id { get; set; }
        public DateTime FechaCompra { get; set; }
        public decimal PrecioTotal { get; set; }

        public override bool Equals(object? obj)
        {
            //base.Equals(obj) es para comprobar los atributos de la clase padre
            return obj is ComprasDetailDTO dTO &&
                base.Equals(obj) &&
                Id == dTO.Id &&
                FechaCompra == dTO.FechaCompra &&
                PrecioTotal == dTO.PrecioTotal; 
                            
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(base.GetHashCode(), Id, FechaCompra, PrecioTotal);
            
        }

    }
}