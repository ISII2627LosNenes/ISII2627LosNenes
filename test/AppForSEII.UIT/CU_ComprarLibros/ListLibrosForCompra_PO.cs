using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.CU_ComprarLibros
{
    public class ListLibrosForCompra_PO : PageObject
    {
        // Localizadores de los campos, botones y tabla de la vista
        private By _libroGeneroBy = By.Id("inputGenero");
        private By _libroPrecioMaxBy = By.Id("inputPrecioMax");

        private By _buscarLibrosBy = By.Id("botonBuscarLibros");
        private By _finalizarCompraBy = By.Id("botonFinalizarCompra");
        private By _precioTotalCarritoBy = By.Id("precioTotalCarrito");

        private By _tablaLibrosBy = By.Id("tablaLibros");
        private By _erroresMostradosBy = By.Id("erroresMostrados");

        // Atajos para no repetir _driver.FindElement en cada metodo
        private IWebElement _libroGenero() => _driver.FindElement(_libroGeneroBy);
        private IWebElement _libroPrecioMax() => _driver.FindElement(_libroPrecioMaxBy);
        private IWebElement _buscarLibrosButton() => _driver.FindElement(_buscarLibrosBy);
        private IWebElement _finalizarCompraButton() => _driver.FindElement(_finalizarCompraBy);
        private IWebElement _precioTotalCarrito() => _driver.FindElement(_precioTotalCarritoBy);

        public ListLibrosForCompra_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
            
        }

        // Rellena los filtros de genero y precio maximo y pulsa el boton de buscar
        public void FilterLibros(string generoFilter, string precioMaxFilter)
        {
            WaitForBeingVisible(_libroGeneroBy);

            _libroGenero().Clear();
            if (!string.IsNullOrEmpty(generoFilter))
                _libroGenero().SendKeys(generoFilter);

            _libroPrecioMax().Clear();
            if (!string.IsNullOrEmpty(precioMaxFilter))
                _libroPrecioMax().SendKeys(precioMaxFilter);

            WaitForBeingClickable(_buscarLibrosBy);
            _buscarLibrosButton().Click();

            // Esperamos 2 segundos a que la API devuelva los libros filtrados
            System.Threading.Thread.Sleep(2000);
        }

        // Añade al carrito cada libro de la lista que le pasemos
        public void SelectLibros(List<string> libroTitulos)
        {
            foreach (var titulo in libroTitulos)
            {
                WaitForBeingClickable(By.Id($"botonAnadir_{titulo}"));
                _driver.FindElement(By.Id($"botonAnadir_{titulo}")).Click();
            }
        }

        // Pulsa el boton para pasar a la pantalla de crear compra
        public void FinalizarCompra()
        {
            WaitForBeingClickable(_finalizarCompraBy);
            _finalizarCompraButton().Click();
        }

        // Quita un libro del carrito pulsando directamente su boton de eliminar
        public void ModifyCompraCart(string titulo)
        {
            WaitForBeingClickable(By.Id($"botonQuitar_{titulo}"));
            _driver.FindElement(By.Id($"botonQuitar_{titulo}")).Click();
        }

        // Comprueba si las filas de la tabla coinciden con los libros esperados
        public bool CheckListOfLibros(List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, _tablaLibrosBy);
        }

        // Devuelve true si el boton de finalizar compra esta oculto (carrito vacio)
        public bool CheckFinalizarCompraDisabled()
        {
            return !(_finalizarCompraButton().Displayed);
        }
        
        // Comprueba si el total del carrito contiene el precio esperado
        public bool CheckShoppingCart(string price)
        {
            WaitForBeingVisible(_precioTotalCarritoBy);
            return _precioTotalCarrito().Text.Contains(price);
        }

        // Comprueba si aparece el mensaje de que no hay libros disponibles
        public bool CheckMessageErrorNotAvailableLibros(string expectedError)
        {
            return _driver.PageSource.Contains(expectedError);
        }

        // Devuelve el texto del mensaje de error de la vista
        public string GetMessageError()
        {
            WaitForBeingVisible(_erroresMostradosBy);
            string actualMessage = _driver.FindElement(_erroresMostradosBy).Text;
            return actualMessage;
        }
        

    }


}