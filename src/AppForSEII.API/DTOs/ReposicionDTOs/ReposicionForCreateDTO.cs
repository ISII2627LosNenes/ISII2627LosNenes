namespace AppForSEII.API.DTOs.ReposicionDTOs
{
    public class ReposicionForCreateDTO
    {
        public ReposicionForCreateDTO()
        {
            ReposicionItems = new List<ReposicionItemDTO>();
        }
        public ReposicionForCreateDTO(string nombreAdmin, string apellidosAdmin, string telefonoAdmin, string metodoPago, string? comentario, List<ReposicionItemDTO> reposicionItems)
        {
            NombreAdmin = nombreAdmin;
            ApellidosAdmin = apellidosAdmin;
            TelefonoAdmin = telefonoAdmin;
            MetodoPago = metodoPago;
            Comentario = comentario;
            ReposicionItems = reposicionItems;
        }
        
        public string NombreAdmin { get; set; }
        public string ApellidosAdmin { get; set; }
        public string TelefonoAdmin { get; set; }
        [Required]
        public string MetodoPago { get; set; }
        public string? Comentario { get; set; }
        [Required]
        [MinLength(1, ErrorMessage = "Debe haber al menos un item en la reposición")]
        public IList<ReposicionItemDTO> ReposicionItems { get; set; }

        public decimal PrecioTotal
        {
            get
            {
                return ReposicionItems.Sum(item => item.PrecioReposicion * item.CantidadReposicion);
            }
        }

        public override bool Equals(object? obj)
        {
            return obj is ReposicionForCreateDTO dTO &&
                   NombreAdmin == dTO.NombreAdmin &&
                   ApellidosAdmin == dTO.ApellidosAdmin &&
                   TelefonoAdmin == dTO.TelefonoAdmin &&
                   MetodoPago == dTO.MetodoPago &&
                   Comentario == dTO.Comentario &&
                   ReposicionItems.SequenceEqual(dTO.ReposicionItems);
        }
        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(NombreAdmin);
            hash.Add(ApellidosAdmin);
            hash.Add(TelefonoAdmin);
            hash.Add(MetodoPago);
            hash.Add(Comentario);
            foreach (var item in ReposicionItems){
                hash.Add(item);
            }
            return hash.ToHashCode();
        }
    }
}