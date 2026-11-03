namespace AppForSEII.API.DTOs.ReposicionDTOs
{
    public class ReposicionDetailDTO
    {
        public ReposicionDetailDTO(int id, string tituloRepo, string nombreAdmin, string papellido, string sapellido, string telefonoAdmin, string titulo, string autor, int cantidad,string metodoPago, DateTime fechaReposicion, decimal precioTotal, IList<ReposicionItemDTO> reposicionItems)
        
        {
            Id = id;
            TituloRepo = tituloRepo;
            NombreAdmin = nombreAdmin;
            Papellido = papellido;
            Sapellido = sapellido;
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
        public string TituloRepo{get;set;}
        public DateTime FechaReposicion { get; set; }
        public string NombreAdmin { get; set; }
        public string Papellido { get; set; }
        public string Sapellido { get; set; }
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
                   TituloRepo == dTO.TituloRepo &&
                   FechaReposicion == dTO.FechaReposicion &&
                   NombreAdmin == dTO.NombreAdmin &&
                   Papellido == dTO.Papellido &&
                   Sapellido == dTO.Sapellido &&
                   TelefonoAdmin == dTO.TelefonoAdmin &&
                   MetodoPago == dTO.MetodoPago &&
                   PrecioTotal == dTO.PrecioTotal &&
                   Titulo == dTO.Titulo &&
                   Autor == dTO.Autor &&
                   Cantidad == dTO.Cantidad &&
                   //Compara que ambas listas tengan los mismos elementos y en el mismo orden. Lo comapra con el de itemdto
                   ReposicionItems.SequenceEqual(dTO.ReposicionItems);
        }
        public override int GetHashCode()//lo que hace es que si hay dos reposiciones con los mismos datos, no se repitan en la lista de reposiciones
        {
            var hash = new HashCode();
            hash.Add(Id);
            hash.Add(TituloRepo);
            hash.Add(FechaReposicion);
            hash.Add(NombreAdmin);
            hash.Add(Papellido);
            hash.Add(Sapellido);
            hash.Add(TelefonoAdmin);
            hash.Add(MetodoPago);
            hash.Add(PrecioTotal);
            hash.Add(Titulo);
            hash.Add(Autor);
            hash.Add(Cantidad);
            foreach (var item in ReposicionItems){ //Estp sirve para añadir los distitntos libros a la reposicion sin mezclar cosas
                hash.Add(item);
            }
            return hash.ToHashCode();
        }
    }
}