namespace AppForSEII.API.DTOs.ReposicionDTOs
{
    public class ReposicionDetailDTO : ReposicionForCreateDTO
    {
        public ReposicionDetailDTO(int id, DateTime fechaReposicion,string nombreAdmin, string apellidosAdmin, string telefonoAdmin, string metodoPago, string? comentario, List<ReposicionItemDTO> reposicionItems )
        :base(nombreAdmin, apellidosAdmin, telefonoAdmin, metodoPago, comentario, reposicionItems)
        {
            Id = id;
            FechaReposicion = fechaReposicion;
        }

        public int Id { get; set; }
        public DateTime FechaReposicion { get; set; }

        public override bool Equals(object? obj){
            return obj is ReposicionDetailDTO dTO &&
                base.Equals(dTO) &&
                PrecioTotal == dTO.PrecioTotal &&
                Id == dTO.Id &&
                FechaReposicion == dTO.FechaReposicion;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(base.GetHashCode(), Id, FechaReposicion);
        }
    }
}