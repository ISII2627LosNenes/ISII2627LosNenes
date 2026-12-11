using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.CU_ComprarLibros
{
    
    public class CreateCompra_PO : PageObject
    {
        private By _nombreBy = By.Id("NombreCliente");
        private IWebElement FindNombre() => _driver.FindElement(_nombreBy);
        private IWebElement FindApellidos() => _driver.FindElement(By.Id("ApellidosCliente"));
        private IWebElement FindTelefono() => _driver.FindElement(By.Id("Telefono"));
        private IWebElement FindDireccion() => _driver.FindElement(By.Id("Direccion"));
        private IWebElement FindCodigoDescuento() => _driver.FindElement(By.Id("CodigoDescuento"));
        private IWebElement FindMetodoPago() => _driver.FindElement(By.Id("MetodoPago"));

        private By _validationError = By.Id("ValidationError");
        private By _messageError = By.Id("MessageError");

        public CreateCompra_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
            
        }

        // Rellena los campos principales del formulario de compra
        public void FillInCompraInfo(string nombre, string apellidos, string direccion,
            string telefono, string metodoPago, string codigoDescuento = "")
        {
            WaitForBeingVisible(_nombreBy);

            FindNombre().Clear();
            FindNombre().SendKeys(nombre);

            FindApellidos().Clear();
            FindApellidos().SendKeys(apellidos);

            // Limpiamos el telefono antes porque viene autorrellenado al cargar la pagina
            FindTelefono().Clear();
            FindTelefono().SendKeys(telefono);

            FindDireccion().Clear();
            FindDireccion().SendKeys(direccion);

            FindCodigoDescuento().Clear();
            FindCodigoDescuento().SendKeys(codigoDescuento);

            // Seleccionamos el metodo de pago por su value ("Visa", "Paypal", "GooglePay" o "")
            SelectElement selectElement = new SelectElement(FindMetodoPago());
            selectElement.SelectByValue(metodoPago);
        }

        // Rellena los campos visuales de Visa
        public void FillInVisaInfo(string numeroTarjeta, string fechaCaducidad)
        {
            By tarjetaBy = By.Id("NumeroTarjeta");
            WaitForBeingVisible(tarjetaBy);
            _driver.FindElement(tarjetaBy).Clear();
            _driver.FindElement(tarjetaBy).SendKeys(numeroTarjeta);

            By caducidadBy = By.Id("FechaCaducidad");
            _driver.FindElement(caducidadBy).Clear();
            _driver.FindElement(caducidadBy).SendKeys(fechaCaducidad);
        }

        // Rellena el campo visual de PayPal
        public void FillInPaypalInfo(string numeroTelefonoPaypal)
        {
            By paypalBy = By.Id("NumeroTelefonoPaypal");
            WaitForBeingVisible(paypalBy);
            _driver.FindElement(paypalBy).Clear();
            _driver.FindElement(paypalBy).SendKeys(numeroTelefonoPaypal);
        }

        // Rellena el campo visual de Google Pay
        public void FillInGooglePayInfo(string emailGooglePay)
        {
            By googlePayBy = By.Id("EmailGooglePay");
            WaitForBeingVisible(googlePayBy);
            _driver.FindElement(googlePayBy).Clear();
            _driver.FindElement(googlePayBy).SendKeys(emailGooglePay);
        }

        // Cambia la cantidad de un libro concreto en la tabla
        public void FillInCompraCantidad(string cantidad, int libroId)
        {
            By cantidadBy = By.Id("cantidad_" + libroId);
            WaitForBeingVisible(cantidadBy);
            _driver.FindElement(cantidadBy).Clear();
            _driver.FindElement(cantidadBy).SendKeys(cantidad);
        }

        // Pulsa el boton de realizar compra
        public void PressRealizarCompra()
        {
            WaitForBeingClickable(By.Id("Submit"));
            _driver.FindElement(By.Id("Submit")).Click();
        }

        // Pulsa el boton para volver atras y modificar los libros
        public void PressModifyLibros()
        {
            WaitForBeingClickable(By.Id("ModifyLibros"));
            _driver.FindElement(By.Id("ModifyLibros")).Click();
        }

        // Comprueba la tabla de libros a comprar
        public bool CheckListOfCompraItems(List<string[]> expectedCompraItems)
        {
            return CheckBodyTable(expectedCompraItems, By.Id("TableOfCompraItems"));
        }

        // Devuelve los errores del ValidationSummary (campos obligatorios y longitud)
        public string ReturnValidationError()
        {
            WaitForBeingVisible(_validationError);
            var error = _driver.FindElement(_validationError);
            return error.Text;
        }

        // Devuelve los errores de la API o de validacion de los datos de pago
        public string ReturnMessageError()
        {
            WaitForBeingVisible(_messageError);
            var error = _driver.FindElement(_messageError);
            return error.Text;
        }

        
    }

}
