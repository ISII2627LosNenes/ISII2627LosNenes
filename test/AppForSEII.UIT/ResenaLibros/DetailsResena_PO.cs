using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ResenaLibros
{
    public class DetailsResena_PO : PageObject
    {
        public DetailsResena_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) {

        }

        public bool CheckDetallesResena(string TituloResena, string NombreApellidos, string DireccionUsuario, string TelefonoUsuario, DateTime FechaResena)
        {
            WaitForBeingVisible(By.Id("FechaResena"));
            bool result = true;
            result = result && _driver.FindElement(By.Id("TituloResena")).Text.Contains(TituloResena);
            result = result && _driver.FindElement(By.Id("NombreApellidos")).Text.Contains(NombreApellidos);
            result = result && _driver.FindElement(By.Id("DireccionUsuario")).Text.Contains(DireccionUsuario);
            result = result && _driver.FindElement(By.Id("TelefonoUsuario")).Text.Contains(TelefonoUsuario);


            var actualFechaResena = DateTime.Parse(_driver.FindElement(By.Id("FechaResena")).Text);
            result = result && ((actualFechaResena - FechaResena).Duration() < new TimeSpan(0, 1, 0));

            return result;
        }

        public bool CheckListaDeLibros(List<string[]> expectedResenaItems)
        {
            return CheckBodyTable(expectedResenaItems, By.Id("LibrosResenados")); // el id lo sacamos de inspeccionar como se llama la tabla en la IU del Details
        }
    }
}