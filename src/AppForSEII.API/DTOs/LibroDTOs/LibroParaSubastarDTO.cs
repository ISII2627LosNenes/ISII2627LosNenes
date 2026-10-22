using System.ComponentModel.DataAnnotations;

namespace AppForSEII.API.DTOs.LibroDTOs
{
    public class LibroParaSubastarDTO
    {
        public LibroParaSubastarDTO() { }

        public LibroParaSubastarDTO(int id, string titulo, string tipoLibro, string editorial, string autor)
        {
            Id = id;
            Titulo = titulo;
            TipoLibro = tipoLibro;
            Editorial = editorial;
            Autor = autor;
        }

        public int Id { get; set; }

        public string Titulo { get; set; }

        [StringLength(50, MinimumLength = 10, ErrorMessage = "El tipo de libro debe tener entre 10 y 50 caracteres.")]
        public string TipoLibro { get; set; }

        public string Editorial { get; set; }

        public string Autor { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is LibroParaSubastarDTO dTO &&
                   Id == dTO.Id &&
                   Titulo == dTO.Titulo &&
                   TipoLibro == dTO.TipoLibro &&
                   Editorial == dTO.Editorial &&
                   Autor == dTO.Autor;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Titulo, TipoLibro, Editorial, Autor);
        }
    }
}