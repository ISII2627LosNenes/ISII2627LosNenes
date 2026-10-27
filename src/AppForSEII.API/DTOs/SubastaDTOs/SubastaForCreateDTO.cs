using System.ComponentModel.DataAnnotations;

namespace AppForSEII.API.DTOs.SubastaDTOs
{
    public class SubastaForCreateDTO
    {
        public SubastaForCreateDTO()
        {
            SubastaItems = new List<SubastaItemDTO>();
        }

        public SubastaForCreateDTO(string nombreCliente, string apellidosCliente, int telefono, int metodoPago, string? descripcion, IList<SubastaItemDTO> subastaItems)
        {
            NombreCliente = nombreCliente ?? throw new ArgumentNullException(nameof(nombreCliente));
            ApellidosCliente = apellidosCliente ?? throw new ArgumentNullException(nameof(apellidosCliente));
            Telefono = telefono;
            MetodoPago = metodoPago;
            Descripcion = descripcion;
            SubastaItems = subastaItems ?? throw new ArgumentNullException(nameof(subastaItems));
        }

        [Required(ErrorMessage = "El nombre del cliente es obligatorio")]
        public string NombreCliente { get; set; } = null!;

        [Required(ErrorMessage = "Los apellidos del cliente son obligatorios")]
        public string ApellidosCliente { get; set; } = null!;

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        public int Telefono { get; set; }

        [Required(ErrorMessage = "El método de pago es obligatorio")]
        public int MetodoPago { get; set; }

        [StringLength(100, MinimumLength = 20, ErrorMessage = "La descripción debe tener entre 20 y 100 caracteres")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "Debes incluir al menos un libro para pujar")]
        public IList<SubastaItemDTO> SubastaItems { get; set; }

        public decimal totalPuja()
        {
            return SubastaItems.Sum(item => item.PrecioPuja);
        }

        public override bool Equals(object? obj)
        {
            return obj is SubastaForCreateDTO dTO &&
                   NombreCliente == dTO.NombreCliente &&
                   ApellidosCliente == dTO.ApellidosCliente &&
                   Telefono == dTO.Telefono &&
                   MetodoPago == dTO.MetodoPago &&
                   Descripcion == dTO.Descripcion &&
                   SubastaItems.SequenceEqual(dTO.SubastaItems);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(NombreCliente, ApellidosCliente, Telefono, MetodoPago, Descripcion, SubastaItems);
        }
    }
}