using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.CU_SubastarLibros
{
    public class DetailSubasta_PO : PageObject
    {
        public DetailSubasta_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        public bool CheckSubastaDetail(string nameSurname, string telefono,
            DateTime fechaSubasta, string descripcion, string totalPrice)
        {
            WaitForBeingVisible(By.Id("NameSurname"));
            WaitForBeingVisible(By.Id("TotalPrice"));
            bool result = true;

            result = result && _driver.FindElement(By.Id("NameSurname")).Text.Contains(nameSurname);
            result = result && _driver.FindElement(By.Id("Telefono")).Text.Contains(telefono);
            result = result && _driver.FindElement(By.Id("Descripcion")).Text.Contains(descripcion);
            result = result && _driver.FindElement(By.Id("TotalPrice")).Text.Contains(totalPrice);

            var actualFechaSubasta = DateTime.ParseExact(
                _driver.FindElement(By.Id("FechaSubasta")).Text,
                "dd/MM/yyyy HH:mm:ss",
                CultureInfo.InvariantCulture);
            result = result && ((actualFechaSubasta - fechaSubasta).Duration() < new TimeSpan(0, 1, 0));

            return result;
        }

        public bool CheckListOfLibros(List<string[]> expectedSubastaItems) // Espera a DetailsSubasta y comprueba: "Nombre Apellidos", teléfono, fecha (~Now), descripción y precio total
        {
            return CheckBodyTable(expectedSubastaItems, By.Id("LibrosSubastados"));
        }

        public bool CheckErrorMessage(string expectedError) // Comprueba el mensaje de error cuando el SubastaID no existe
        {
            WaitForBeingVisible(By.Id("ErrorMessage"));
            return _driver.FindElement(By.Id("ErrorMessage")).Text.Contains(expectedError);
        }
    }
}