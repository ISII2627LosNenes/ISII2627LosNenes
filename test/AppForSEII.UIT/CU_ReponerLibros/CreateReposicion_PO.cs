using AppForSEII.UIT.Shared;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.CU_ReponerLibros
{
    public class CreateReposicion_PO : PageObject
    {
        private By _nombreBy = By.Id("Nombre");
        private IWebElement _nombre() => _driver.FindElement(_nombreBy);
        private IWebElement _apellido1() => _driver.FindElement(By.Id("Apellido1"));
        private IWebElement _apellido2() => _driver.FindElement(By.Id("Apellido2"));
        private IWebElement _telefono() => _driver.FindElement(By.Id("Telefono"));
        private IWebElement _metodoPago() => _driver.FindElement(By.Id("MetodoPago"));
        private IWebElement _comentario() => _driver.FindElement(By.Id("Comentario"));

        public CreateReposicion_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void RellenarFormularioReposicion(string nombre, string apellido1, string apellido2,
            string telefono, string metodoPago, string comentario = "")
        {
            WaitForBeingVisible(_nombreBy);

            EscribirEnCampo(_nombre(), nombre);
            EscribirEnCampo(_apellido1(), apellido1);
            EscribirEnCampo(_apellido2(), apellido2);
            EscribirEnCampo(_telefono(), telefono);

            SelectElement selectElement = new SelectElement(_metodoPago());
            selectElement.SelectByValue(metodoPago);

            if (!string.IsNullOrEmpty(comentario))
                EscribirEnCampo(_comentario(), comentario);
        }

        // Busca la caja de cantidad dentro de la fila del libro (sin depender del LibroId de la BD)
        public void RellenarCantidadLibro(string tituloLibro, string cantidad)
        {
            By filaLibro = By.Id("LibroData_" + tituloLibro);
            WaitForBeingVisible(filaLibro);

            var inputCantidad = _driver.FindElement(filaLibro).FindElement(By.TagName("input"));
            EscribirEnCampo(inputCantidad, cantidad);
            inputCantidad.SendKeys(Keys.Tab);
            Thread.Sleep(200);
        }

        public void PulsarReponer()
        {
            _driver.FindElement(By.Id("Submit")).Click();
            Thread.Sleep(300);
        }

        public void ConfirmarReposicion()
        {
            PressOkModalDialog();
        }

        public void PulsarModificarLibros()
        {
            _driver.FindElement(By.Id("ModifyLibros")).Click();
        }

        public bool ComprobarListaLibrosReposicion(List<string[]> expectedItems)
        {
            return CheckBodyTable(expectedItems, By.Id("TableOfReposicionItems"));
        }

        public bool ComprobarMensajeError(string errorEsperado)
        {
            Thread.Sleep(300);
            return _driver.PageSource.Contains(errorEsperado);
        }

        private void EscribirEnCampo(IWebElement elemento, string texto)
        {
            elemento.Click();
            elemento.SendKeys(Keys.Control + "a");
            elemento.SendKeys(Keys.Backspace);
            if (!string.IsNullOrEmpty(texto))
                elemento.SendKeys(texto);
        }
    }
}