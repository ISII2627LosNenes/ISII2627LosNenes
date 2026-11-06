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
        [Required(ErrorMessage = "El título de la reposición es obligatorio")]
        public string TituloRepo {get;set;}
        [Required(ErrorMessage = "El nombre del administrador es obligatorio")]
        public string NombreAdmin { get; set; }
        [Required(ErrorMessage = "El primer apellido del administrador es obligatorio")]
        public string Papellido { get; set; }
        [Required(ErrorMessage = "El segundo apellido del administrador es obligatorio")]
        public string Sapellido { get; set; }
        [Required(ErrorMessage = "El teléfono del administrador es obligatorio")]
        public string TelefonoAdmin { get; set; }
        [Required(ErrorMessage = "El método de pago es obligatorio")]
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

        /*public override bool Equals(object? obj)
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
        }*/
        public override bool Equals(object? obj) => obj is ReposicionForCreateDTO dTO && TituloRepo == dTO.TituloRepo && NombreAdmin == dTO.NombreAdmin && Papellido == dTO.Papellido && Sapellido == dTO.Sapellido && TelefonoAdmin == dTO.TelefonoAdmin && MetodoPago == dTO.MetodoPago && Comentario == dTO.Comentario && ReposicionItems.SequenceEqual(dTO.ReposicionItems);
        public override int GetHashCode() {
            return HashCode.Combine(TituloRepo,NombreAdmin,Papellido,Sapellido,TelefonoAdmin,MetodoPago,Comentario,ReposicionItems);
            
        }
    }
}