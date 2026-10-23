using System;
using System.Collections.Generic;
using System.Linq;

namespace AppForSEII.API.DTOs.SubastaDTOs
{
    public class SubastaDetailDTO
    {
        public SubastaDetailDTO(int id) 
        {
            SubastaItems = new List<SubastaItemDTO>();
            Id = id;
        }

        public SubastaDetailDTO(int id, string nombreCliente, string apellidosCliente, int telefono, 
            decimal precioTotal, DateTime fechaSubasta, string descripcion, IList<SubastaItemDTO> subastaItems)
        {
            Id = id;
            NombreCliente = nombreCliente;
            ApellidosCliente = apellidosCliente;
            Telefono = telefono;
            PrecioTotal = precioTotal;
            FechaSubasta = fechaSubasta;
            Descripcion = descripcion;
            SubastaItems = subastaItems;
        }

        public int Id { get; set; }
        public string NombreCliente { get; set; }
        public string ApellidosCliente { get; set; }
        public int Telefono { get; set; }
        public decimal PrecioTotal { get; set; }
        public DateTime FechaSubasta { get; set; }
        public string Descripcion { get; set; }
        
        // Esta lista contendrá el título y el autor de cada libro subastado
        public IList<SubastaItemDTO> SubastaItems { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is SubastaDetailDTO dTO &&
                   Id == dTO.Id &&
                   NombreCliente == dTO.NombreCliente &&
                   ApellidosCliente == dTO.ApellidosCliente &&
                   Telefono == dTO.Telefono &&
                   PrecioTotal == dTO.PrecioTotal &&
                   FechaSubasta == dTO.FechaSubasta &&
                   Descripcion == dTO.Descripcion &&
                   SubastaItems.SequenceEqual(dTO.SubastaItems);
        }

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(Id);
            hash.Add(NombreCliente);
            hash.Add(ApellidosCliente);
            hash.Add(Telefono);
            hash.Add(PrecioTotal);
            hash.Add(FechaSubasta);
            hash.Add(Descripcion);
            return hash.ToHashCode();
        }
    }
}