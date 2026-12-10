using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ResenaLibros
{
    public class ListLibrosForResena_PO : PageObject
    {
        public ListLibrosForResena_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) {

        }

        private By _inputTipoLibroBy = By.Id("inputTipoLibro");
        private By _inputGeneroBy = By.Id("inputGenero");
        private By _buscarLibrosBy = By.Id("botonBuscarLibros");
        private By _tableOfLibrosBy = By.Id("tablaLibros");
        private By _finalizarResenaBy = By.Id("botonFinalizarResena");

        
        private IWebElement _inputTipoLibro() => _driver.FindElement(_inputTipoLibroBy);
        private IWebElement _inputGenero() => _driver.FindElement(_inputGeneroBy);
        private IWebElement _buscarLibrosButton() => _driver.FindElement(_buscarLibrosBy);
        private IWebElement _finalizarResenaButton() => _driver.FindElement(_finalizarResenaBy);


        public void SeleccionarLibros(List<string> tituloLibros) {
            foreach (var tituloLibro in tituloLibros) {
                WaitForBeingClickable(By.Id($"botonAnadir_{tituloLibro}"));
                _driver.FindElement(By.Id($"botonAnadir_{tituloLibro}")).Click();
            }
        }

        public void FilterLibros(string tipoLibro, string genero)
        {
            WaitForBeingVisible(_tableOfLibrosBy);
            WaitForBeingVisible(_inputTipoLibroBy);

            _inputTipoLibro().Clear();
            if (!string.IsNullOrEmpty(tipoLibro))
                _inputTipoLibro().SendKeys(tipoLibro);

            _inputGenero().Clear();
            if (!string.IsNullOrEmpty(genero))
                _inputGenero().SendKeys(genero);

            WaitForBeingClickable(_buscarLibrosBy);
            _buscarLibrosButton().Click();
            System.Threading.Thread.Sleep(2000);
        }

        public void ModificarCarrito(string title)
        {
            WaitForBeingClickable(By.Id($"botonQuitar_{title}"));
            _driver.FindElement(By.Id($"botonQuitar_{title}")).Click();
        }

        public void FinalizarResena()
        {
            WaitForBeingClickable(_finalizarResenaBy);
            _finalizarResenaButton().Click();
        }
        

        public bool CheckListOfLibros(List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, _tableOfLibrosBy);
        }

        public bool CheckFinalizarResenaNotAvailable()
        {
            try
            {
                return !_finalizarResenaButton().Displayed;
            }
            catch (NoSuchElementException)
            {
                return true;
            }
        }

        public bool CheckLibroEnCarrito(string titulo)
        {
            try
            {
                return _driver.FindElement(By.Id($"botonQuitar_{titulo}")).Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }
         
    }
}