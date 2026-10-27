namespace AppForSEII.API.DTOs.ReposicionDTOs
{
    public class ReposicionDetailDTO
    {
        public ReposicionDetailDTO(int id, string nombreAdmin, string apellidosAdmin, string telefonoAdmin, string titulo, string autor, int cantidad,string metodoPago, DateTime fechaReposicion, decimal precioTotal, IList<ReposicionItemDTO> reposicionItems)
        
        {
            Id = id;
            NombreAdmin = nombreAdmin;
            ApellidosAdmin = apellidosAdmin;
            TelefonoAdmin = telefonoAdmin;
            Titulo = titulo;
            Autor = autor;
            Cantidad = cantidad;
            MetodoPago = metodoPago;
            FechaReposicion = fechaReposicion;
            PrecioTotal = precioTotal;
            ReposicionItems = reposicionItems;
        }

        public int Id { get; set; }
        public DateTime FechaReposicion { get; set; }
        public string NombreAdmin { get; set; }
        public string ApellidosAdmin { get; set; }
        public string TelefonoAdmin { get; set; }
        public string MetodoPago { get; set; }
        public decimal PrecioTotal { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int Cantidad { get; set; }

        public IList<ReposicionItemDTO> ReposicionItems { get; set; }
        
        public override bool Equals(object? obj)
        {
            return obj is ReposicionDetailDTO dTO &&
                   Id == dTO.Id &&
                   FechaReposicion == dTO.FechaReposicion &&
                   NombreAdmin == dTO.NombreAdmin &&
                   ApellidosAdmin == dTO.ApellidosAdmin &&
                   TelefonoAdmin == dTO.TelefonoAdmin &&
                   MetodoPago == dTO.MetodoPago &&
                   PrecioTotal == dTO.PrecioTotal &&
                   Titulo == dTO.Titulo &&
                   Autor == dTO.Autor &&
                   Cantidad == dTO.Cantidad &&
                   ReposicionItems.SequenceEqual(dTO.ReposicionItems);
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(base.GetHashCode(), Id, FechaReposicion);
        }
    }
}