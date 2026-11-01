namespace AppForSEII.API.DTOs.ReposicionDTOs
{
    public class ReposicionForCreateDTO
    {
        public ReposicionForCreateDTO()
        {
            ReposicionItems = new List<ReposicionItemDTO>();
        }
        public ReposicionForCreateDTO(string tituloRepo, string nombreAdmin, string papellido, string sapellido, string telefonoAdmin, string metodoPago, string? comentario, List<ReposicionItemDTO> reposicionItems)
        {
            TituloRepo = tituloRepo;
            NombreAdmin = nombreAdmin;
            Papellido = papellido;
            Sapellido = sapellido;
            TelefonoAdmin = telefonoAdmin;
            MetodoPago = metodoPago;
            Comentario = comentario;
            ReposicionItems = reposicionItems;
        }
        public string TituloRepo {get;set;}
        public string NombreAdmin { get; set; }
        public string Papellido { get; set; }
        public string Sapellido { get; set; }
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
                   TituloRepo == dTO.TituloRepo &&
                   NombreAdmin == dTO.NombreAdmin &&
                   Papellido == dTO.Papellido &&
                   Sapellido == dTO.Sapellido &&
                   TelefonoAdmin == dTO.TelefonoAdmin &&
                   MetodoPago == dTO.MetodoPago &&
                   Comentario == dTO.Comentario &&
                   ReposicionItems.SequenceEqual(dTO.ReposicionItems);
        }
        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(TituloRepo);
            hash.Add(NombreAdmin);
            hash.Add(Papellido);
            hash.Add(Sapellido);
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