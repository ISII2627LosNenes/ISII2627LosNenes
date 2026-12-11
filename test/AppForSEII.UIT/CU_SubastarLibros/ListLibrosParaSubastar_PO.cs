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
        private By _totalCarritoBy = By.Id("totalCarrito");

        private IWebElement _inputTitulo() => _driver.FindElement(_inputTituloBy);
        private IWebElement _inputEditorial() => _driver.FindElement(_inputEditorialBy);
        private IWebElement _botonBuscar() => _driver.FindElement(_botonBuscarBy);
        private IWebElement _botonPujar() => _driver.FindElement(_botonPujarBy);

        public ListLibrosParaSubastar_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void FilterLibros(string tituloFilter, string editorialFilter) // escribe ambos filtros y pulsa el botón de buscar, escribe "" si no se quiere filtrar por ese campo
        {               
            // Dejamos que Blazor termine el renderizado inicial tras navegar desde el menú
            System.Threading.Thread.Sleep(1000);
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

        public void SelectLibros(List<string> libroTitulos) //pulsa el botón de añadir al carrito de cada libro cuyo título esté en la lista libroTitulos
        {
            foreach (var libroTitulo in libroTitulos)
            {
                var botonAnadir = By.Id($"botonAnadir_{libroTitulo}");
                WaitForBeingClickable(botonAnadir);
                _driver.FindElement(botonAnadir).Click();
            }
        }

        public void PujarLibros() //pulsa el botón de finalizar subasta, que lleva a la pantalla de crear subasta
        {
            WaitForBeingClickable(_botonPujarBy);
            _botonPujar().Click();
        }

        public void ModificarCarritoSubasta(string libroTitulo) //quita el libro pulsando en la "x" sin salir de esa pantalla
        {
            var botonQuitar = By.Id($"botonQuitar_{libroTitulo}");
            WaitForBeingClickable(botonQuitar);
            _driver.FindElement(botonQuitar).Click();
             System.Threading.Thread.Sleep(500);
        }

        public bool CheckListOfLibros(List<string[]> expectedLibros) //comprueba que la tabla de libros contiene los libros esperados, cada libro es un array de strings con [titulo, autor, editorial, tipoLibro]
        {
            return CheckBodyTable(expectedLibros, _tablaLibrosBy);
        }

        public bool CheckPujarButtonDisabled() //si no hay libros seleccionados, el botón de pujar debe estar deshabilitado, devuelve true si está deshabilitado y false si está habilitado
        {
            var boton = _botonPujar();
            return !boton.Enabled || !boton.Displayed;
        }

        public bool CheckCarritoSubasta(string expectedTotalPrice) // comprueba que el total del carrito de la subasta es el esperado, devuelve true si coincide y false si no coincide
        {
            WaitForBeingVisible(_totalCarritoBy);
            return _driver.FindElement(_totalCarritoBy).Text.Contains($"Total: {expectedTotalPrice}");
        }

        
    }
}