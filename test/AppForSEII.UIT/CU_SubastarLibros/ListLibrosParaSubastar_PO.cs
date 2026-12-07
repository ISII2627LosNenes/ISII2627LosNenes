using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.CU_SubastarLibros
{
    public class ListLibrosParaSubastar_PO : PageObject
    {
        private By _inputTituloBy = By.Id("inputTitulo");
        private By _inputEditorialBy = By.Id("inputEditorial");
        private By _botonBuscarBy = By.Id("botonBuscarLibros");
        private By _botonPujarBy = By.Id("botonFinalizarSubasta");
        private By _tablaLibrosBy = By.Id("tablaLibros");
        private By _noLibrosDisponiblesBy = By.Id("noLibrosDisponibles");
        private By _totalCarritoBy = By.Id("totalCarrito");

        private IWebElement _inputTitulo() => _driver.FindElement(_inputTituloBy);
        private IWebElement _inputEditorial() => _driver.FindElement(_inputEditorialBy);
        private IWebElement _botonBuscar() => _driver.FindElement(_botonBuscarBy);
        private IWebElement _botonPujar() => _driver.FindElement(_botonPujarBy);

        public bool CheckTotalCarrito(string expectedTotalPrice)
        {
            WaitForBeingVisible(_totalCarritoBy);
            return _driver.FindElement(_totalCarritoBy).Text.Contains($"Total: {expectedTotalPrice} €");
        }

        public ListLibrosParaSubastar_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void FilterLibros(string tituloFilter, string editorialFilter)
        {
            WaitForBeingVisible(_inputTituloBy);

            _inputTitulo().Clear();
            _inputTitulo().SendKeys(tituloFilter);

            _inputEditorial().Clear();
            _inputEditorial().SendKeys(editorialFilter);

            WaitForBeingClickable(_botonBuscarBy);
            _botonBuscar().Click();

            // Esperamos 2 segundos a que la API devuelva los libros y Blazor refresque la tabla
            System.Threading.Thread.Sleep(2000);
        }

        public void SelectLibros(List<string> libroTitulos)
        {
            foreach (var libroTitulo in libroTitulos)
            {
                var botonAnadir = By.Id($"botonAnadir_{libroTitulo}");
                WaitForBeingClickable(botonAnadir);
                _driver.FindElement(botonAnadir).Click();
            }
        }

        public void PujarLibros()
        {
            WaitForBeingClickable(_botonPujarBy);
            _botonPujar().Click();
        }

        public void ModificarCarritoSubasta(string libroTitulo)
        {
            var botonQuitar = By.Id($"botonQuitar_{libroTitulo}");
            WaitForBeingClickable(botonQuitar);
            _driver.FindElement(botonQuitar).Click();
        }

        public bool CheckListOfLibros(List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, _tablaLibrosBy);
        }

        public bool CheckPujarButtonDisabled()
        {
            // En ListLibrosParaSubastar.razor, cuando no hay libros el carrito tiene hidden="true"
            // y el botón tiene disabled="true", así que comprobamos ambas cosas
            var boton = _botonPujar();
            return !boton.Enabled || !boton.Displayed;
        }

        public bool CheckCarritoSubasta(string expectedTotalPrice)
        {
            return _driver.PageSource.Contains($"Total: {expectedTotalPrice} €");
        }

        public bool CheckMessageErrorNotAvailableLibros(string expectedError)
        {
            WaitForBeingVisible(_noLibrosDisponiblesBy);
            return _driver.FindElement(_noLibrosDisponiblesBy).Text.Contains(expectedError);
        }
    }
}