using System;
using System.ComponentModel.DataAnnotations;

namespace AppForSEII.API.DTOs.LibroDTOs
{
    public class LibroParaReponerDTO
    {
        public LibroParaReponerDTO(int id, string titulo, string autor, DateTime fechaLanzamiento, string genero, decimal precioReposicion){ 
            Id = id;
            Titulo = titulo;
            Autor = autor;
            FechaLanzamiento=fechaLanzamiento;
            Genero=genero;
            PrecioReposicion=precioReposicion;
        }
       
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }

        [DataType(System.ComponentModel.DataAnnotations.DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime FechaLanzamiento { get; set; }
        public string Genero { get; set; }

        [DataType(System.ComponentModel.DataAnnotations.DataType.Currency)]
        public decimal PrecioReposicion { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is LibroParaReponerDTO dTO &&
                Id == dTO.Id &&
                Titulo == dTO.Titulo &&
                Autor == dTO.Autor &&
                FechaLanzamiento == dTO.FechaLanzamiento &&
                Genero == dTO.Genero &&
                PrecioReposicion == dTO.PrecioReposicion;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Titulo, Autor, FechaLanzamiento, Genero, PrecioReposicion);
        }
    }
}