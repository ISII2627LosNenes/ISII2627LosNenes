using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.CU_ComprarLibros
{
    public class UCComprarLibros_UIT : UC_UIT
    {
        public UCComprarLibros_UIT(ITestOutputHelper output) : base(output)
        {
            Initial_step_opening_the_web_page();
            listLibros = new ListLibrosForCompra_PO(_driver, _output);
        }

        // Constantes con los libros de SeedData (stock > 0)
        private const int libroId1 = 1;
        private const string libroTitulo1 = "Dune";
        private const string libroGenero1 = "Ciencia Ficción";
        private const string libroEditorial1 = "Ediciones Nova";
        private const string libroFecha1 = "01/08/1965";
        private const string libroPrecio1 = "19,99";

        private const string libroTitulo2 = "El Señor de los Anillos";
        private const string libroGenero2 = "Fantasía Épica";
        private const string libroEditorial2 = "Minotauro";
        private const string libroFecha2 = "29/07/1954";
        private const string libroPrecio2 = "35,5";

        private const string libroTitulo4 = "El Resplandor";
        private const string libroGenero4 = "Terror Psicológico";
        private const string libroEditorial4 = "Alianza Editorial";
        private const string libroFecha4 = "28/01/1977";
        private const string libroPrecio4 = "18,5";

        private ListLibrosForCompra_PO listLibros;

        // Inicia sesion con el cliente de prueba
        private void Precondition_perform_login()
        {
            Perform_login("peter@uclm.es", "OtherPass12$");
        }

        // Hace login, espera a que cargue la web y pulsa en Comprar Libros del menu
        private void InitialStepsForComprarLibros_UIT()
        {
            Precondition_perform_login();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.FindElements(By.CssSelector(".loading, .spinner")).Count == 0);

            listLibros.WaitForBeingClickable(By.Id("CreateCompra"));
            _driver.FindElement(By.Id("CreateCompra")).Click();
        }

        // CU1_04 y CU1_06: Filtrar por genero y por genero + precio maximo
        [Theory]
        [InlineData(libroTitulo1, libroGenero1, libroEditorial1, libroFecha1, libroPrecio1, "Ciencia Ficción", "")]
        [InlineData(libroTitulo4, libroGenero4, libroEditorial4, libroFecha4, libroPrecio4, "Terror Psicológico", "20")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_4_6_AF1_filteringByGeneroAndPrecio(string titulo, string genero,
            string editorial, string fecha, string precio, string filterGenero, string filterPrecio)
        {
            // Arrange
            var expectedLibros = new List<string[]>
            {
                new string[] { titulo, genero, editorial, fecha, precio + " €" }
            };

            // Act
            InitialStepsForComprarLibros_UIT();
            listLibros.FilterLibros(filterGenero, filterPrecio);

            // Assert
            Assert.True(listLibros.CheckListOfLibros(expectedLibros));
        }

        // CU1_05: Filtrar solo por precio maximo (devuelve Dune y El Resplandor)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_5_AF1_filteringByPrecio()
        {
            // Arrange
            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo1, libroGenero1, libroEditorial1, libroFecha1, libroPrecio1 + " €" },
                new string[] { libroTitulo4, libroGenero4, libroEditorial4, libroFecha4, libroPrecio4 + " €" }
            };

            // Act
            InitialStepsForComprarLibros_UIT();
            listLibros.FilterLibros("", "20");

            // Assert
            Assert.True(listLibros.CheckListOfLibros(expectedLibros));
        }

        // CU1_07: Boton de finalizar compra no disponible al vaciar el carrito
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_7_AF2_FinalizarCompraNotAvailable()
        {
            // Act
            InitialStepsForComprarLibros_UIT();
            listLibros.SelectLibros(new List<string> { libroTitulo1 });
            listLibros.ModifyCompraCart(libroTitulo1);

            // Assert
            Assert.True(listLibros.CheckFinalizarCompraDisabled(), "El boton Finalizar Compra deberia estar oculto");
        }

        // CU1_08: Modificar carrito eliminando un libro y comprobar que se actualiza el precio total
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_8_AF3_ModifySelectedLibros()
        {
            // Act
            InitialStepsForComprarLibros_UIT();
            listLibros.SelectLibros(new List<string> { libroTitulo1, libroTitulo2 });
            listLibros.ModifyCompraCart(libroTitulo2);

            // Assert
            Assert.True(listLibros.CheckShoppingCart(libroPrecio1));
        }

        // CU1_09, 10, 11, 13, 14, 16 y 17: Validaciones de campos obligatorios y longitud del codigo
        [Theory]
        [InlineData("", "Jackson", "Calle Mayor 15, Albacete", "677579707", "Visa", "", "The NombreCliente field is required.")]
        [InlineData("Peter", "", "Calle Mayor 15, Albacete", "677579707", "Visa", "", "The ApellidosCliente field is required.")]
        [InlineData("Peter", "Jackson", "", "677579707", "Visa", "", "The Direccion field is required.")]
        [InlineData("Peter", "Jackson", "Calle Mayor 15, Albacete", "", "Visa", "", "The Telefono field is required.")]
        [InlineData("Peter", "Jackson", "Calle Mayor 15, Albacete", "677579707", "", "", "The MetodoPago field is required.")]
        [InlineData("Peter", "Jackson", "Calle Mayor 15, Albacete", "677579707", "Visa", "DESC", "The field CodigoDescuento must be a string with a minimum length of 5 and a maximum length of 10.")]
        [InlineData("Peter", "Jackson", "Calle Mayor 15, Albacete", "677579707", "Visa", "DESCUENTO12", "The field CodigoDescuento must be a string with a minimum length of 5 and a maximum length of 10.")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_9_10_11_13_14_16_17_AF4_testingErrorsMandatoryData(string nombre, string apellidos,
            string direccion, string telefono, string metodoPago, string codigoDescuento, string expectedMessageError)
        {
            // Arrange
            var createCompra = new CreateCompra_PO(_driver, _output);

            // Act
            InitialStepsForComprarLibros_UIT();
            listLibros.SelectLibros(new List<string> { libroTitulo1 });
            listLibros.FinalizarCompra();

            createCompra.FillInCompraInfo(nombre, apellidos, direccion, telefono, metodoPago, codigoDescuento);
            createCompra.PressRealizarCompra();

            // Assert
            Assert.Equal(expectedMessageError, createCompra.ReturnValidationError(), ignoreCase: true, ignoreLineEndingDifferences: true);
        }

        // CU1_15: Datos visuales de Visa vacios (el error sale antes del dialogo)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_15_AF4_testingErrorVisaEmpty()
        {
            // Arrange
            var createCompra = new CreateCompra_PO(_driver, _output);
            var expectedError = "Por favor, introduce el número de tarjeta y la fecha de caducidad de tu Visa.";

            // Act
            InitialStepsForComprarLibros_UIT();
            listLibros.SelectLibros(new List<string> { libroTitulo1 });
            listLibros.FinalizarCompra();

            createCompra.FillInCompraInfo("Peter", "Jackson", "Calle Mayor 15, Albacete", "677579707", "Visa");
            createCompra.PressRealizarCompra();

            // Assert
            Assert.Contains(expectedError, createCompra.ReturnMessageError());
        }

        // CU1_12 y CU1_18: Errores devueltos por la API tras confirmar el dialogo (direccion sin Calle y stock insuficiente)
        [Theory]
        [InlineData("Avenida de España 10", "1", "La dirección de envío debe contener la palabra Calle")]
        [InlineData("Calle Mayor 15, Albacete", "51", "No hay suficiente stock para el libro")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_12_18_AF4_testingErrorsFromAPI(string direccion, string cantidad, string expectedMessageError)
        {
            // Arrange
            var createCompra = new CreateCompra_PO(_driver, _output);

            // Act
            InitialStepsForComprarLibros_UIT();
            listLibros.SelectLibros(new List<string> { libroTitulo1 });
            listLibros.FinalizarCompra();

            createCompra.FillInCompraInfo("Peter", "Jackson", direccion, "677579707", "Visa");
            createCompra.FillInVisaInfo("4532015112830366", "12/28");
            createCompra.FillInCompraCantidad(cantidad, libroId1);
            createCompra.PressRealizarCompra();
            createCompra.PressOkModalDialog();

            // Assert
            Assert.Contains(expectedMessageError, createCompra.ReturnMessageError());
        }

        // CU1_19: Modificar los libros seleccionados desde CreateCompra sin perder los datos
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_19_AF5_ModifyCompraItems()
        {
            // Arrange
            var createCompra = new CreateCompra_PO(_driver, _output);

            // Act
            InitialStepsForComprarLibros_UIT();
            listLibros.SelectLibros(new List<string> { libroTitulo1, libroTitulo2 });
            listLibros.FinalizarCompra();

            // Rellenamos los datos del cliente antes de volver atras
            createCompra.FillInCompraInfo("Peter", "Jackson", "Calle Mayor 15, Albacete", "677579707", "Visa", "DESC10");
            createCompra.PressModifyLibros();

            // Quitamos el segundo libro y volvemos al formulario
            listLibros.ModifyCompraCart(libroTitulo2);
            listLibros.FinalizarCompra();

            // Assert
            var expectedCompraItems = new List<string[]>
            {
                new string[] { libroTitulo1, libroGenero1, libroEditorial1, libroPrecio1 + " €" }
            };
            Assert.True(createCompra.CheckListOfCompraItems(expectedCompraItems));
        }

        // CU1_20: No hay libros disponibles para comprar (requiere ejecutar dbo.Libro.Stock0.sql)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_20_AF0_LibrosNotAvailableForCompra()
        {
            // Arrange
            var expectedMessage = "No hay libros disponibles para comprar.";

            // Act
            InitialStepsForComprarLibros_UIT();
            listLibros.FilterLibros("", ""); // Sin filtros, para que devuelva todos los libros

            // Assert
            Assert.True(listLibros.CheckMessageErrorNotAvailableLibros(expectedMessage),
                "Deberia mostrarse el mensaje de que no hay libros disponibles");
        }

        // CU1_01, CU1_02 y CU1_03: Flujo basico completo con los 3 metodos de pago
        [Theory]
        [InlineData("Peter", "Jackson", "Calle Mayor 15, Albacete", "677579707", "Visa", "DESC10")]
        [InlineData("Peter", "Jackson", "Calle Mayor 15, Albacete", "677579707", "Paypal", "")]
        [InlineData("Peter", "Jackson", "Calle Mayor 15, Albacete", "677579707", "GooglePay", "")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_1_2_3_BasicFlow(string nombre, string apellidos, string direccion,
            string telefono, string metodoPago, string codigoDescuento)
        {
            // Arrange
            var createCompra = new CreateCompra_PO(_driver, _output);
            var detailCompra = new DetailCompra_PO(_driver, _output);

            // Act
            InitialStepsForComprarLibros_UIT();
            listLibros.SelectLibros(new List<string> { libroTitulo1 });
            listLibros.FinalizarCompra();

            createCompra.FillInCompraInfo(nombre, apellidos, direccion, telefono, metodoPago, codigoDescuento);

            // Rellenamos los campos visuales segun el metodo de pago elegido
            if (metodoPago == "Visa")
                createCompra.FillInVisaInfo("4532015112830366", "12/28");
            else if (metodoPago == "Paypal")
                createCompra.FillInPaypalInfo("600111222");
            else if (metodoPago == "GooglePay")
                createCompra.FillInGooglePayInfo("peter@uclm.es");

            createCompra.FillInCompraCantidad("2", libroId1);
            createCompra.PressRealizarCompra();
            createCompra.PressOkModalDialog();

            // Assert
            Assert.True(detailCompra.CheckCompraDetail($"{nombre} {apellidos}",
                direccion, telefono, metodoPago, codigoDescuento, DateTime.Now, "39,98 €"),
                "Error: el detalle de la compra no coincide con lo esperado");

            var expectedCompraItems = new List<string[]>
            {
                new string[] { libroTitulo1, libroGenero1, libroEditorial1, "2", libroPrecio1 + " €" }
            };
            Assert.True(detailCompra.CheckListOfLibros(expectedCompraItems),
                "Error: los libros comprados no coinciden con lo esperado");
        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_Examen()
        {
            
            var createCompra = new CreateCompra_PO(_driver, _output);
            var detailCompra = new DetailCompra_PO(_driver, _output);

            InitialStepsForComprarLibros_UIT();
            listLibros.FilterLibros(libroGenero1,"");
            listLibros.SelectLibros(new List<string>{libroTitulo1});
            listLibros.FilterLibros("","20");
            listLibros.SelectLibros(new List<string>{libroTitulo4});
            listLibros.ModifyCompraCart(libroTitulo1);
            listLibros.FinalizarCompra();

            createCompra.FillInCompraInfo("Peter", "Jackson", "Calle Alameda, 4", "677579707", "Visa", "DESC10");
            createCompra.FillInVisaInfo("4532015112830366", "12/28");
            createCompra.PressRealizarCompra();
            createCompra.PressOkModalDialog();

            Assert.True(detailCompra.CheckCompraDetail("Peter Jackson", "Calle Alameda, 4", "677579707", "Visa", "DESC10", DateTime.Now, "18,5 €"),
                "Error: el detalle de la compra no coincide con lo esperado");

            var expectedCompraItems = new List<string[]>
            {
                new string[] { libroTitulo4, libroGenero4, libroEditorial4, "1", libroPrecio4 + " €" }
            };
            Assert.True(detailCompra.CheckListOfLibros(expectedCompraItems),
                "Error: los libros comprados no coinciden con lo esperado");


        }




    }
}