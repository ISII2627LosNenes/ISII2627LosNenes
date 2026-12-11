using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.CU_SubastarLibros
{
    public class CreateSubasta_PO : PageObject
    {
        private By _nombreClienteBy = By.Id("NombreCliente");
        private By _apellidosClienteBy = By.Id("ApellidosCliente");
        private By _telefonoBy = By.Id("Telefono");
        private By _metodoPagoBy = By.Id("PaymentMethod");
        private By _descripcionBy = By.Id("Descripcion");
        private By _submitBy = By.Id("Submit");
        private By _modifyLibrosBy = By.Id("ModifyLibros");
        private By _tableOfSubastaItemsBy = By.Id("TableOfSubastaItems");
        private By _validationErrorBy = By.Id("ValidationError");
        private By _messageErrorBy = By.Id("MessageError");
        private By _cancelModalDialogBy = By.Id("Button_DialogCancel");

        private IWebElement _nombreCliente() => _driver.FindElement(_nombreClienteBy);
        private IWebElement _apellidosCliente() => _driver.FindElement(_apellidosClienteBy);
        private IWebElement _telefono() => _driver.FindElement(_telefonoBy);
        private IWebElement _metodoPago() => _driver.FindElement(_metodoPagoBy);
        private IWebElement _descripcion() => _driver.FindElement(_descripcionBy);

        public CreateSubasta_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void FillInSubastaInfo(string nombre, string apellidos, string telefono,
            string metodoPago, string descripcion)
        {
            WaitForBeingVisible(_nombreClienteBy);
            System.Threading.Thread.Sleep(500);

            _nombreCliente().Clear();
            _nombreCliente().SendKeys(nombre);

            _apellidosCliente().Clear();
            _apellidosCliente().SendKeys(apellidos);

            _telefono().Clear();
            _telefono().SendKeys(telefono);

            SelectElement selectElement = new SelectElement(_metodoPago());
            selectElement.SelectByText(metodoPago);

            _descripcion().Clear();
            if (!string.IsNullOrEmpty(descripcion))
            {
                _descripcion().SendKeys(descripcion);
            }


            if (metodoPago == "Visa")
            {
                WaitForBeingVisible(By.Id("NumeroTarjeta"));
                var tarjeta = _driver.FindElement(By.Id("NumeroTarjeta"));
                tarjeta.Clear();
                tarjeta.SendKeys("4532015112830366");

                var caducidad = _driver.FindElement(By.Id("FechaCaducidad"));
                caducidad.Clear();
                caducidad.SendKeys("12/28");
            }
            else if (metodoPago == "GooglePay")
            {
                WaitForBeingVisible(By.Id("EmailGooglePay"));
                var email = _driver.FindElement(By.Id("EmailGooglePay"));
                email.Clear();
                email.SendKeys("peter@uclm.es");
            }
            else if (metodoPago == "PayPal")
            {
                WaitForBeingVisible(By.Id("NumeroTelefonoPaypal"));
                var telPaypal = _driver.FindElement(By.Id("NumeroTelefonoPaypal"));
                telPaypal.Clear();
                telPaypal.SendKeys("600111222");
            }
        }

        public void FillInPrecioPuja(string libroTitulo, string precioPuja)
        {
            var inputPrecioBy = By.Id($"precioPuja_{libroTitulo}");
            WaitForBeingVisible(inputPrecioBy);
            var inputPrecio = _driver.FindElement(inputPrecioBy);

            // Seleccionamos todo y sobrescribimos + Tab para que Blazor actualice el valor en InputNumber
            inputPrecio.SendKeys(Keys.Control + "a");
            inputPrecio.SendKeys(precioPuja);
            inputPrecio.SendKeys(Keys.Tab);
        }

        public void PressConfirmarPujas()
        {
            WaitForBeingClickable(_submitBy);
            _driver.FindElement(_submitBy).Click();
        }

        public void PressModifyLibros()
        {
            WaitForBeingClickable(_modifyLibrosBy);
            _driver.FindElement(_modifyLibrosBy).Click();
        }

        public void EliminarLibro(string libroTitulo)
        {
            var removeBy = By.Id($"removeLibro_{libroTitulo}");
            WaitForBeingClickable(removeBy);
            _driver.FindElement(removeBy).Click();
            System.Threading.Thread.Sleep(500);
        }

        public void PressCancelModalDialog()
        {
            WaitForBeingClickable(_cancelModalDialogBy);
            _driver.FindElement(_cancelModalDialogBy).Click();
            System.Threading.Thread.Sleep(500);
        }

        public bool CheckListOfSubastaItems(List<string[]> expectedSubastaItems)
        {
            return CheckBodyTable(expectedSubastaItems, _tableOfSubastaItemsBy);
        }

        public bool CheckValidationError(string expectedError)
        {
            WaitForBeingVisible(_validationErrorBy);
            return _driver.FindElement(_validationErrorBy).Text.Contains(expectedError);
        }

        public bool CheckMessageError(string expectedError)
        {
            WaitForBeingVisible(_messageErrorBy);
            return _driver.FindElement(_messageErrorBy).Text.Contains(expectedError);
        }

        public bool CheckNombreClienteValue(string expectedNombre)
        {
            WaitForBeingVisible(_nombreClienteBy);
            return _nombreCliente().GetAttribute("value") == expectedNombre;
        }
    }
}