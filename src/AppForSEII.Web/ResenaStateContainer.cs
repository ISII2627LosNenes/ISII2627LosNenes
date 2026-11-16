using AppForSEII.Web.API;

namespace AppForSEII
{
    // Clase encargada de mantener en memoria el estado de la reseña mientras el usuario navega entre las pantallas Select y Create
    public class ResenaStateContainer
    {
        // con este atributo almaceno los libros que vamos a reseñar
        public ResenaForCreateDTO Resena {get; set;} = new ResenaForCreateDTO(){ ResenaItems = new List<ResenaItemDTO>()};

        // Evento al que se suscriben los componentes Blazor para saber cuándo cambia el carrito y refrescar la interfaz
        public event Action? OnChange;

        // Método auxiliar para disparar el evento OnChange de forma segura si hay algún componente escuchando
        private void NotifyStateChanged() => OnChange?.Invoke();


        //Para añadir libros desde el carrito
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

        //Elimina algun libro que queramos del carrito
        public void RemoveLibrosItemToResena(ResenaItemDTO item) {
            Resena.ResenaItems.Remove(item);
        }

        // Quita todos los libros del carrito
         public void ClearResenaCart() {
            Resena.ResenaItems.Clear();
        }

        // Reinicia por completo el estado tras guardar la reseña en la base de datos (POST), dejando un objeto limpio para una futura reseña
         public void ResenaProcessed() {
            
            Resena = new ResenaForCreateDTO() {
                ResenaItems = new List<ResenaItemDTO>()
            };
        }
    }
}