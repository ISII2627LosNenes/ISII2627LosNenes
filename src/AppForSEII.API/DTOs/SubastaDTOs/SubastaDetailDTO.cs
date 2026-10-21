namespace AppForSEII.API.DTOs.SubastaDTOs
{
    public class SubastaDetailDTO : SubastaForCreateDTO
    {
        public SubastaDetailDTO() : base()
        {
        }

        public SubastaDetailDTO(int id, DateTime fechaInicio, decimal precioTotal, 
            string nombreCliente, string apellidosCliente, int telefono, 
            int metodoPago, string descripcion, IList<SubastaItemDTO> subastaItems)
            : base(nombreCliente, apellidosCliente, telefono, metodoPago, descripcion, subastaItems) 
        {
            Id = id;
            FechaSubasta = fechaInicio;
            PrecioTotal = precioTotal; 
        }

        public int Id { get; set; }
        public DateTime FechaSubasta { get; set; }
        public decimal PrecioTotal { get; set; } 

        public override bool Equals(object? obj)
        {
            return obj is SubastaDetailDTO dTO &&
                   base.Equals(obj) && 
                   Id == dTO.Id &&
                   PrecioTotal == dTO.PrecioTotal &&
                   FechaSubasta == dTO.FechaSubasta;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(base.GetHashCode(), Id, FechaSubasta, PrecioTotal);
        }
    }
}