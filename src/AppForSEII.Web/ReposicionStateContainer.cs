using AppForSEII.Web.API;
namespace AppForSEII.Web
{
    public class ReposicionStateContainer
    {
        //Creamos la instancia vacia del carrito (esto luego va al post) y nos permite movernos por la pantalla sin perder los datos del carrito
        public ReposicionForCreateDTO Reposicion{get;set;} = new ReposicionForCreateDTO
        {
            ReposicionItems = new List<ReposicionItemDTO>()
        };
        //Con esto vamos a poder ir viendo como cambia el precio total del carrito de reposicion cada que metemos un libro mas
        public decimal PrecioTotal
        {
            get
            {
                if(Reposicion.ReposicionItems == null) return 0;
                return Convert.ToDecimal(Reposicion.ReposicionItems.Sum(l => l.PrecioReposicion * l.CantidadReposicion));

            }
        }
        //Con esto avisamos al sistema de que la pantalla ha cambiado y por tanto se tiene que actualizar
        public event Action? OnChange;
        private void NotifyStateChanged() => OnChange?.Invoke();

        public void AddLibroToReposicion(LibroParaReponerDTO libro)
        {
            //Comprobamos si el libro esta ya en el carro
            var itemExistente = Reposicion.ReposicionItems.FirstOrDefault(l => l.LibroId == libro.Id);

            if (itemExistente == null)
            {   //Si no esta en el carrito lo creamos con cantidad 1
                Reposicion.ReposicionItems.Add(new ReposicionItemDTO(){
                    LibroId = libro.Id,
                    Titulo = libro.Titulo,
                    Autor = libro.Autor,
                    PrecioReposicion = libro.PrecioReposicion,
                    CantidadReposicion= 1
                });
            }
            else
            {
                //Si ya estaba le añadimos uno en el carrito
                itemExistente.CantidadReposicion++;
            }
            NotifyStateChanged();
        }
        //Quitamos el libro que hayamos elegido
        public void RemoveLibroFromReposicion(ReposicionItemDTO item)
        {
            Reposicion.ReposicionItems.Remove(item);
            NotifyStateChanged();
        }

        //Vaciamos el carrito entero
        public void ClearCarrito()
        {
            Reposicion.ReposicionItems.Clear();
            NotifyStateChanged();
        }

        //Cuando hemos hecho la reposicion y se ha guardado en la bd borramos el carro
        public void ReposicionProcessed()
        {
            Reposicion = new ReposicionForCreateDTO()
            {
                ReposicionItems = new List<ReposicionItemDTO>()
            };
            NotifyStateChanged();
        }
    }
}