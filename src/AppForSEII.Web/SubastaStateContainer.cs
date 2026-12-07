using AppForSEII.Web.API;

namespace AppForSEII.Web;

public class SubastaStateContainer
{
    // creamos un objeto SubastaForCreateDTO que contiene una lista de SubastaItemDTO, que son los libros que vamos a subastar
    public SubastaForCreateDTO Subasta { get; private set; } = new SubastaForCreateDTO()
    {
        MetodoPago = 1,
        SubastaItems = new List<SubastaItemDTO>()
    };

    // hacemos una propiedad que nos devuelva el precio total de la subasta, que es la suma de los precios de los items
    public decimal TotalPrice
    {
        get
        {
            // En una subasta el total es simplemente la suma de las pujas de cada ítem
            return Convert.ToDecimal(Subasta.SubastaItems?.Sum(si => si.PrecioPuja) ?? 0);
        }
    }

    public event Action? OnChange;

    private void NotifyStateChanged() => OnChange?.Invoke();

    public void AddLibroASubasta(LibroParaSubastarDTO libro, decimal precioPuja, string descripcion)
    {
        // before adding a book we checked whether it has been already added (comparamos por título)
        if (!Subasta.SubastaItems.Any(si => si.LibroTitulo == libro.Titulo))
        {
            // we add it if it is not in the list (usando la sintaxis del cliente generado)
            Subasta.SubastaItems.Add(new SubastaItemDTO()
            {
                LibroTitulo = libro.Titulo,
                Autor = libro.Autor,
                Editorial = libro.Editorial,
                PrecioPuja = (double)precioPuja,
                Descripcion = descripcion
            });
            NotifyStateChanged();
        }
    }

    // to delete books from the list of selected books
    public void RemoveLibroDeSubasta(SubastaItemDTO item)
    {
        Subasta.SubastaItems.Remove(item);
        NotifyStateChanged();
    }

    // we eliminate all the books from the list
    public void ClearSubastaCart()
    {
        Subasta.SubastaItems.Clear();
        NotifyStateChanged();
    }

    // hemos terminado el proceso de subasta, así que creamos un nuevo objeto sin datos
    public void SubastaProcessed()
    {
        // hemos terminado el proceso de subasta, así que creamos un nuevo objeto sin datos
        Subasta = new SubastaForCreateDTO()
        {
            MetodoPago = 1,
            SubastaItems = new List<SubastaItemDTO>()
        };
        NotifyStateChanged();
    }
}