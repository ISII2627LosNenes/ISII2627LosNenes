using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ResenaLibros
{
    public class CreateResena_PO : PageObject
    {
        public CreateResena_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) {
            
        }

        private By _tituloResenaBy = By.Id("TituloResena"); 

        private By _submitButtonBy = By.Id("Submit"); // Localizador del botón para publicar la reseña
        private By _modifyLibrosButtonBy = By.Id("ModifyLibros"); // Localizador del botón para volver a modificar los libros seleccionados
        private By _tableOfResenaItemsBy = By.Id("TableOfResenaItems"); // Localizador de la tabla de libros a reseñar
        private By _validationErrorBy = By.Id("ValidationError"); // Localizador de los errores de validación del formulario
        private By _messageErrorBy = By.Id("MessageError");

        private IWebElement _tituloResena() => _driver.FindElement(By.Id("TituloResena")); // Método que localiza y devuelve el campo de texto del título de la reseña, es decir, devuelve la cajita donde ponemos el texto
        //  By.Id("TituloResena") Localizador del campo de texto del título de la reseña
        private IWebElement _nombreUsuario() => _driver.FindElement(By.Id("NombreUsuario")); // Método que localiza y devuelve el campo de texto del nombre del usuario
        private IWebElement _apellidoUsuario() => _driver.FindElement(By.Id("ApellidoUsuario")); // Método que localiza y devuelve el campo de texto de los apellidos del usuario
        private IWebElement _direccionUsuario() => _driver.FindElement(By.Id("DireccionUsuario")); // Método que localiza y devuelve el campo de texto de la dirección del usuario
        private IWebElement _telefonoUsuario() => _driver.FindElement(By.Id("TelefonoUsuario")); // Método que localiza y devuelve el campo de texto del teléfono del usuario
        private IWebElement _submitButton() => _driver.FindElement(_submitButtonBy); // Método que localiza y devuelve el botón de publicar reseña
        private IWebElement _modifyLibrosButton() => _driver.FindElement(_modifyLibrosButtonBy); // Método que localiza y devuelve el botón de modificar libros


        public void LlenarResenaInfo(string titulo, string nombre, string apellidos, string direccion, string telefono)  //le pasamos los datos que debe de rellenar el usaurios
        {
            WaitForBeingVisible(_tituloResenaBy);

            _tituloResena().Clear();
            if (!string.IsNullOrEmpty(titulo))   //para comprobar que lsod atos no esten nullos o vacios
                _tituloResena().SendKeys(titulo);  // _tituloResena() obtiene lo que has puesto en la pagina y el .SendKeys simula escribir el titulo

            _nombreUsuario().Clear();
            if (!string.IsNullOrEmpty(nombre))
                _nombreUsuario().SendKeys(nombre);

            _apellidoUsuario().Clear();
            if (!string.IsNullOrEmpty(apellidos))
                _apellidoUsuario().SendKeys(apellidos);

    
            _direccionUsuario().Clear();  //hago los clear por si se hace algun rellenado automatico como este el cual añade ya la dirección
            if (!string.IsNullOrEmpty(direccion))
                _direccionUsuario().SendKeys(direccion);

            _telefonoUsuario().Clear();
            if (!string.IsNullOrEmpty(telefono))
                _telefonoUsuario().SendKeys(telefono);
        }

        public void LlenarResenaItems(int libroId, string calificacion, string descripcion)   // lo mimso que la funcion de arriba
        {
            By calificacionBy = By.Id($"calificacion_{libroId}");
            By descripcionBy = By.Id($"descripcion_{libroId}");

            WaitForBeingVisible(calificacionBy);

            var inputCalificacion = _driver.FindElement(calificacionBy);
            inputCalificacion.Clear();
            if (!string.IsNullOrEmpty(calificacion))
                inputCalificacion.SendKeys(calificacion);

            var inputDescripcion = _driver.FindElement(descripcionBy);
            inputDescripcion.Clear();
            if (!string.IsNullOrEmpty(descripcion))
                inputDescripcion.SendKeys(descripcion);
        }

        public void PressPublicarResena()  //simula presionar el boton de publicar
        {
            WaitForBeingClickable(_submitButtonBy);
            _submitButton().Click();
        }

        public void PressModifyLibros()   //simula pulsar el boton de modificar libros
        {
            WaitForBeingClickable(_modifyLibrosButtonBy);
            _modifyLibrosButton().Click();
        }

        public bool CheckListOfResenaItems(List<string[]> expectedItems)
        {
            return CheckBodyTable(expectedItems, _tableOfResenaItemsBy);  // valida que los items de la reseña son los correctos
        }

        public bool CheckValidationError(string expectedError)   //para validar si ocurre un error, sea el que tiene que ser.
        {
            return _driver.PageSource.Contains(expectedError);
        }

        // compruebo que al volver de "Modificar libros" no se perdieron los datos
        public bool CheckResenaInfo(string titulo, string nombre, string apellidos, string direccion, string telefono)
        {
            WaitForBeingVisible(_tituloResenaBy);

            return _tituloResena().GetAttribute("value") == titulo
                && _nombreUsuario().GetAttribute("value") == nombre
                && _apellidoUsuario().GetAttribute("value") == apellidos
                && _direccionUsuario().GetAttribute("value") == direccion
                && _telefonoUsuario().GetAttribute("value") == telefono;
        }

        public bool CheckMessageError(string expectedError)
        {
            WaitForBeingVisible(_messageErrorBy);
            return _driver.FindElement(_messageErrorBy).Text.Contains(expectedError);
        }

    }
}