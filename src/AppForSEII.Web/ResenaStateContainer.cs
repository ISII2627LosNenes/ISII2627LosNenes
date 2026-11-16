using AppForSEII.Web.API;

namespace AppForSEII
{
    public class ResenaStateContainer
    {
        public ResenaForCreateDTO Resena {get; set;} = new ResenaForCreateDTO(){ ResenaItems = new List<ResenaItemDTO>()};


        public event Action? OnChange;

        private void NotifyStateChanged() => OnChange?.Invoke();

        public void AddLibroToResena(LibroParaResenarDTO libro)
        {
            if(!Resena.ResenaItems.Any(ri => ri.LibroId == libro.Id))
            {
                Resena.ResenaItems.Add(new ResenaItemDTO()
                    {
                        LibroId = libro.Id,
                        Titulo = libro.Titulo,
                        TipoLibro = libro.TipoLibro,
                        Editorial = libro.Editorial,
                        Precio = libro.PrecioCompra
                    }
                );
            }
        }

        public void RemoveLibrosItemToResena(ResenaItemDTO item) {
            Resena.ResenaItems.Remove(item);
        }

         public void ClearResenaCart() {
            Resena.ResenaItems.Clear();
        }

         public void ResenaProcessed() {
            //we have finished the rental process so we create a new object without data
            Resena = new ResenaForCreateDTO() {
                ResenaItems = new List<ResenaItemDTO>()
            };
        }
    }
}