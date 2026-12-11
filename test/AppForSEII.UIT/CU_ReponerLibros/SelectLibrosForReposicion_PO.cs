using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CU_ReponerLibros
{
    public class SelectLibrosForReposicion_PO : PageObject
    {
        // Localizadores de los elementos de SelectLibrosForReposicion.razor
        private By _inputGenero = By.Id("inputGenero");
        private By _inputAutor = By.Id("inputAutor");
        private By _botonBuscar = By.Id("botonBuscarLibros");
        private By _tablaLibros = By.Id("tablaLibros");
        private By _sinLibros = By.Id("sinLibros");
        private By _precioTotalCarrito = By.Id("precioTotalCarrito");
        private By _botonFinalizarReposicion = By.Id("botonFinalizarReposicion");

        public SelectLibrosForReposicion_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }
        // Espera a que termine de cargar la tabla inicial de libros desde la API
        public void EsperarCargaTabla()
        {
            WaitForBeingVisible(_tablaLibros);
            Thread.Sleep(500);
        }
        // Busca filtrando por género y/o autor
        public void BuscarLibros(string genero, string autor)
        {
            WaitForBeingClickable(_inputGenero);

            var campoGenero = _driver.FindElement(_inputGenero);
            campoGenero.Clear();
            if (!string.IsNullOrEmpty(genero))
                campoGenero.SendKeys(genero);

            var campoAutor = _driver.FindElement(_inputAutor);
            campoAutor.Clear();
            if (!string.IsNullOrEmpty(autor))
                campoAutor.SendKeys(autor);

            _driver.FindElement(_botonBuscar).Click();

            // Pausa breve para que Blazor termine de repintar la tabla tras la llamada a la API
            Thread.Sleep(500);
        }

        // Comprueba que las filas de la tabla coincidan con lo esperado
        public bool ComprobarListaLibros(List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, _tablaLibros);
        }

        // Añade un libro al carrito pulsando su botón "Añadir"
        public void AnadirLibroAlCarrito(string tituloLibro)
        {
            By botonAnadir = By.Id("botonAnadir_" + tituloLibro);
            WaitForBeingClickable(botonAnadir);
            _driver.FindElement(botonAnadir).Click();
            Thread.Sleep(300);
        }

        // Quita un libro del carrito pulsando su botón en el carrito
        public void EliminarLibroDelCarrito(string tituloLibro)
        {
            By botonQuitar = By.Id("botonQuitar_" + tituloLibro);
            WaitForBeingClickable(botonQuitar);
            _driver.FindElement(botonQuitar).Click();
            Thread.Sleep(300);
        }

        // Comprueba si un libro concreto está visible en el carrito
        public bool ComprobarLibroEnCarrito(string tituloLibro)
        {
            try
            {
                return _driver.FindElement(By.Id("botonQuitar_" + tituloLibro)).Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        // Comprueba que el botón "Reponer Libro" NO está disponible (carrito oculto)
        public bool ComprobarReposicionNoDisponible()
        {
            try
            {
                return !_driver.FindElement(_botonFinalizarReposicion).Displayed;
            }
            catch (NoSuchElementException)
            {
                return true;
            }
        }

        // Comprueba el texto del precio total en el carrito
        public bool ComprobarPrecioTotalCarrito(string expectedPrecio)
        {
            WaitForBeingVisible(_precioTotalCarrito);
            return _driver.FindElement(_precioTotalCarrito).Text.Contains(expectedPrecio);
        }

        // Comprueba el mensaje cuando no hay libros disponibles para reponer
        public bool ComprobarMessageNoLibros(string expectedMessage)
        {
            WaitForBeingVisible(_sinLibros);
            return _driver.FindElement(_sinLibros).Text.Contains(expectedMessage);
        }

        // Pulsa el botón "Reponer Libro" para pasar al formulario Create
        public void ClickReponerLibros()
        {
            WaitForBeingClickable(_botonFinalizarReposicion);
            _driver.FindElement(_botonFinalizarReposicion).Click();
        }
    }
}