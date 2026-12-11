using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.CU_ComprarLibros
{
    
    public class DetailCompra_PO : PageObject
    {

        public DetailCompra_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {

        }

        //Compruebo que los datos del recibo de la compra coinciden con los esperados
        public bool CheckCompraDetail(string nombreApellidos, string direccion, string telefono,
            string metodoPago, string codigoDescuento, DateTime fechaCompra, string precioTotal)
        {
           // Esperamos por NombreApellidos porque solo existe en DetailsCompra (PrecioTotal tambien esta en CreateCompra)
            WaitForBeingVisible(By.Id("NombreApellidos"));
            bool result = true;

            result = result && _driver.FindElement(By.Id("NombreApellidos")).Text.Contains(nombreApellidos);
            result = result && _driver.FindElement(By.Id("Direccion")).Text.Contains(direccion);
            result = result && _driver.FindElement(By.Id("Telefono")).Text.Contains(telefono);
            result = result && _driver.FindElement(By.Id("MetodoPago")).Text.Contains(metodoPago);

            // Solo comprobamos el codigo de descuento si se ha introducido uno
            if (!string.IsNullOrEmpty(codigoDescuento))
            {
                result = result && _driver.FindElement(By.Id("CodigoDescuento")).Text.Contains(codigoDescuento);
            }

            result = result && _driver.FindElement(By.Id("PrecioTotal")).Text.Contains(precioTotal);

            // Comprobamos que la fecha de compra tiene menos de 1 minuto de diferencia
            var actualCompraDate = DateTime.Parse(_driver.FindElement(By.Id("FechaCompra")).Text);
            result = result && ((actualCompraDate - fechaCompra) < new TimeSpan(0, 1, 0));

            return result;
        }

        // Comprueba que la tabla de libros comprados coincide con los esperados
        public bool CheckListOfLibros(List<string[]> expectedCompraItems)
        {
            return CheckBodyTable(expectedCompraItems, By.Id("LibrosComprados"));
        }
        
    }
}