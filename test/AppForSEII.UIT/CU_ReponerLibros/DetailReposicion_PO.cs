using AppForSEII.UIT.Shared;
using System.Globalization;

namespace AppForSEII.UIT.CU_ReponerLibros
{
    public class DetailsReposicion_PO : PageObject
    {
        private By _nombreApellidos = By.Id("NombreApellidos");
        private By _telefono = By.Id("Telefono");
        private By _metodoPago = By.Id("MetodoPago");
        private By _fechaReposicion = By.Id("FechaReposicion");
        private By _precioTotal = By.Id("PrecioTotal");
        private By _tablaLibrosRepuestos = By.Id("LibrosRepuestos");

        public DetailsReposicion_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public bool ComprobarDetalleReposicion(string nombreApellidos, string telefono,
            string metodoPago, DateTime fechaReposicion, string precioTotal)
        {
            WaitForBeingVisible(_nombreApellidos);

            bool result = true;
            result = result && _driver.FindElement(_nombreApellidos).Text.Contains(nombreApellidos);
            result = result && _driver.FindElement(_telefono).Text.Contains(telefono);
            result = result && _driver.FindElement(_metodoPago).Text.Contains(metodoPago);
            result = result && _driver.FindElement(_precioTotal).Text.Contains(precioTotal);

            var textoFecha = _driver.FindElement(_fechaReposicion).Text;
            var fechaActual = DateTime.ParseExact(textoFecha, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            result = result && ((fechaActual - fechaReposicion).Duration() < new TimeSpan(0, 1, 0));

            return result;
        }

        public bool ComprobarListaLibrosRepuestos(List<string[]> expectedReposicionItems)
        {
            return CheckBodyTable(expectedReposicionItems, _tablaLibrosRepuestos);
        }
    }
}