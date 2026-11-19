using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    
    public class CompraStateContainer
    {
        
        // Creamos una instancia vacia del carrito (el DTO que va al Post)
        public CompraForCreateDTO Compra { get; set; } = new CompraForCreateDTO()
        {
            LibrosComprados = new List<CompraItemDTO>()
        };

        // Calculamos el precio total: Suma de (PrecioCompra * Cantidad)
        public decimal PrecioTotal
        {
            get
            {
                if(Compra.LibrosComprados == null) return 0;
                return Convert.ToDecimal(Compra.LibrosComprados.Sum(l => l.PrecioCompra * l.Cantidad));

            }
            
        }

        // Sistema para avisar a la pantalla de que los datos han cambiado
        public event Action? OnChange;
        private void NotifyStateChanged() => OnChange?.Invoke();

        //Añadir un libro al carrito
        //Recibe el DTO que devuelve el Select y lo transforma en el DTO del carrito
        public void AddLibroToCompra(LibroParaComprarDTO libro)
        {
            //Comprobamos si el libro ya está en el carrito
            var itemExistente = Compra.LibrosComprados.FirstOrDefault(l => l.LibroId == libro.Id);

            if(itemExistente == null)
            {
                //Si no está, lo creamos de cero con cantidad 1
                Compra.LibrosComprados.Add(new CompraItemDTO()
                {
                    LibroId = libro.Id,
                    Titulo = libro.Titulo,
                    Genero = libro.Genero,
                    Editorial = libro.Editorial,
                    PrecioCompra = libro.PrecioCompra,
                    Cantidad = 1
                });
            }
            else
            {
                //Si ya estaba en la lista, simplemente le sumamos 1 a la cantidad
                itemExistente.Cantidad++;
            }

            NotifyStateChanged();
        }

        // Quitar un libro del carrito
        public void RemoveLibroFromCompra(CompraItemDTO item)
        {
            Compra.LibrosComprados.Remove(item);
            NotifyStateChanged();
        }

        //Vaciar el carrito por completo (boton cancelar)
        public void ClearCarrito()
        {
            Compra.LibrosComprados.Clear();
            NotifyStateChanged();
        }

        //Resetear el contenedor cuando la compra se ha guardado con exito en la base de datos
        public void CompraProcessed()
        {
            Compra = new CompraForCreateDTO()
            {
                LibrosComprados = new List<CompraItemDTO>()
            };

            NotifyStateChanged();
        }

    }

}