using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CU_ReponerLibros
{
    //Con el driver gestiona el ciclo de navegador, la url y el login
    public class UC_ReponerLibros_UIT : UC_UIT
    {
        private SelectLibrosForReposicion_PO selectLibros_PO;
        private CreateReposicion_PO createReposicion_PO;
        private DetailsReposicion_PO detailsReposicion_PO;
        //Datos libros sotck = 0
        private const string libroTitulo1 = "It (Eso)";
        private const string libroAutor1 = "Stephen King";
        private const string libroGenero1 = "Terror Psicológico";
        private const string libroFecha1 = "1986/09/15";
        private const string libroPrecio1 = "21 €";

        private const string libroTitulo2 = "Fundación";
        //Inicializa las tres funciones con el mismo driver y output para que compartan la sesión del navegador
        public UC_ReponerLibros_UIT(ITestOutputHelper output) : base(output)
        {
            selectLibros_PO = new SelectLibrosForReposicion_PO(_driver, _output);
            createReposicion_PO = new CreateReposicion_PO(_driver, _output);
            detailsReposicion_PO = new DetailsReposicion_PO(_driver, _output);
        }
        //inicia sesion
        private void PrecondicionLogin()
        {
            Perform_login("elena@uclm.es", "Password1234%");
        }
        //Pasos previos como inciar cuenta moverse a reposicion y demas
        private void PasosInicialesReponerLibros()
        {
            PrecondicionLogin();

            // Espera a que termine la redirección del login antes de hacer clic en el menú
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.Until(d => !d.Url.Contains("Account/Login", StringComparison.OrdinalIgnoreCase));
            Thread.Sleep(500);

            //Localiza y pulsa en enlace de navegacion hacia la pantalla de seleccion de librospara reponer
            By enlaceReponer = By.CssSelector("a[href*='selectlibrosforreposicion']"); //Se le dice a selenium como encontrar el enlace de reponer libros sin necesitar el id
            selectLibros_PO.WaitForBeingClickable(enlaceReponer);
            _driver.FindElement(enlaceReponer).Click();

            // Espera a que la API devuelva los libros y Blazor pinte la tabla
            selectLibros_PO.EsperarCargaTabla();
        }

        // CU2_03 (por Género), CU2_04 (por Autor) y CU2_05 (por Género y Autor)
        [Theory]
        [InlineData(libroGenero1, "", libroTitulo1, libroAutor1, libroGenero1, libroFecha1, libroPrecio1)]
        [InlineData("", libroAutor1, libroTitulo1, libroAutor1, libroGenero1, libroFecha1, libroPrecio1)]
        [InlineData(libroGenero1, libroAutor1, libroTitulo1, libroAutor1, libroGenero1, libroFecha1, libroPrecio1)]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_AF1_FiltrarLibros(string filtroGenero, string filtroAutor,
            string tituloEsperado, string autorEsperado, string generoEsperado,
            string fechaEsperada, string precioEsperado)
        {
            // Arrange
            PasosInicialesReponerLibros();
            var librosEsperados = new List<string[]>
            {
                new string[] { tituloEsperado, autorEsperado, generoEsperado, fechaEsperada, precioEsperado } //Lo que se espera
            };

            // Act
            selectLibros_PO.BuscarLibros(filtroGenero, filtroAutor);

            // Assert
            Assert.True(selectLibros_PO.ComprobarListaLibros(librosEsperados));
        }

        // CU2_06: Botón de reponer no disponible si no hay libros seleccionados
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_AF2_ReposicionNoDisponibleSinLibros()
        {
            // Arrange
            PasosInicialesReponerLibros();

            // Act 
            selectLibros_PO.AnadirLibroAlCarrito(libroTitulo1);
            selectLibros_PO.EliminarLibroDelCarrito(libroTitulo1);

            // Assert
            Assert.True(selectLibros_PO.ComprobarReposicionNoDisponible());
        }

        // CU2_07: Modificar carrito eliminando un libro y comprobar que se actualiza el precio total
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_AF3_ModificarCarritoYActualizarPrecio()
        {
            // Arrange
            PasosInicialesReponerLibros();

            // Act
            selectLibros_PO.AnadirLibroAlCarrito(libroTitulo1); // 21 €
            selectLibros_PO.AnadirLibroAlCarrito(libroTitulo2); // 17 € -> Total 38 €
            selectLibros_PO.EliminarLibroDelCarrito(libroTitulo2);

            // Assert comprueba que solo se quede el primero y que se actualice el precio total del carrito y que el boton de reponer siga disponible
            Assert.True(selectLibros_PO.ComprobarLibroEnCarrito(libroTitulo1));
            Assert.False(selectLibros_PO.ComprobarLibroEnCarrito(libroTitulo2));
            Assert.True(selectLibros_PO.ComprobarPrecioTotalCarrito("21 €"));
            Assert.False(selectLibros_PO.ComprobarReposicionNoDisponible());
        }
        // Errores de campos obligatorios y cantidad <= 1 en Create
        [Theory]
        [InlineData("", "Navarro", "Martínez", "661519200", "Visa", "2", "NombreAdmin")]
        [InlineData("Elena", "", "Martínez", "661519200", "Visa", "2", "Papellido")]
        [InlineData("Elena", "Navarro", "", "661519200", "Visa", "2", "Sapellido")]
        [InlineData("Elena", "Navarro", "Martínez", "", "Visa", "2", "TelefonoAdmin")]
        [InlineData("Elena", "Navarro", "Martínez", "661519200", "", "2", "MetodoPago")]
        [InlineData("Elena", "Navarro", "Martínez", "661519200", "Visa", "1", "mayor que 1")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_AF4_ErroresDatosObligatoriosYCantidad(string nombre, string apellido1,
            string apellido2, string telefono, string metodoPago, string cantidad, string errorEsperado)
        {
            // Arrange
            PasosInicialesReponerLibros();
            selectLibros_PO.AnadirLibroAlCarrito(libroTitulo1);
            selectLibros_PO.ClickReponerLibros();

            // Act
            createReposicion_PO.RellenarFormularioReposicion(nombre, apellido1, apellido2, telefono, metodoPago);
            createReposicion_PO.RellenarCantidadLibro(libroTitulo1, cantidad);
            createReposicion_PO.PulsarReponer();

            // Assert
            Assert.True(createReposicion_PO.ComprobarMensajeError(errorEsperado));
        }

        // Volver desde Create al Select para modificar los libros elegidos
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_AF3_ModificarLibrosDesdeCreate()
        {
            // Arrange
            PasosInicialesReponerLibros();
            selectLibros_PO.AnadirLibroAlCarrito(libroTitulo1);
            selectLibros_PO.AnadirLibroAlCarrito(libroTitulo2);
            selectLibros_PO.ClickReponerLibros();

            // Act
            createReposicion_PO.PulsarModificarLibros();
            selectLibros_PO.EsperarCargaTabla();
            selectLibros_PO.EliminarLibroDelCarrito(libroTitulo2);
            selectLibros_PO.ClickReponerLibros();

            // Assert
            var expectedItems = new List<string[]>
            {
                new string[] { libroTitulo1, libroAutor1, libroPrecio1 }
            };
            Assert.True(createReposicion_PO.ComprobarListaLibrosReposicion(expectedItems));
        }

        // Flujo Básico completo
        [Theory]
        [InlineData("Visa",      "Fahrenheit 451", "Ray Bradbury", "12,5 €", "25 €")]
        [InlineData("Paypal",    "Roma Soy Yo", "Santiago Posteguillo", "17 €", "34 €")]
        [InlineData("GooglePay", "El Nombre del Viento", "Patrick Rothfuss", "18,5 €", "37 €")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_BF_FlujoBasicoReponerLibros(
            string metodoPago, string tituloLibro, string autorLibro,
            string precioUnitario, string precioTotalEsperado)
        {
            // Arrange
            PasosInicialesReponerLibros();
            selectLibros_PO.AnadirLibroAlCarrito(tituloLibro);
            selectLibros_PO.ClickReponerLibros();

            // Act
            createReposicion_PO.RellenarFormularioReposicion("Elena", "Navarro", "Martínez", "661519200", metodoPago);
            createReposicion_PO.RellenarCantidadLibro(tituloLibro, "2");
            createReposicion_PO.PulsarReponer();
            createReposicion_PO.ConfirmarReposicion();

            // Assert (comprobación real de DetailsReposicion_PO)
            var itemsEsperados = new List<string[]>
            {
                new string[] { tituloLibro, autorLibro, "2", precioUnitario }
            };

            Assert.True(detailsReposicion_PO.ComprobarDetalleReposicion(
                "Elena Navarro Martínez", "661519200", metodoPago, DateTime.Now, precioTotalEsperado));
            Assert.True(detailsReposicion_PO.ComprobarListaLibrosRepuestos(itemsEsperados));
        }
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void Examen()
        {
            PasosInicialesReponerLibros();
            //1
            selectLibros_PO.BuscarLibros("", "Erich Gamma");
            //2
            selectLibros_PO.AnadirLibroAlCarrito("Patrones de Diseño");
            //3
            selectLibros_PO.BuscarLibros("Ciencia Ficción","");
            //4
            selectLibros_PO.AnadirLibroAlCarrito("Dune");
            //5
            selectLibros_PO.EliminarLibroDelCarrito("Patrones de Diseño");
            selectLibros_PO.ClickReponerLibros();
            createReposicion_PO.RellenarFormularioReposicion("Elena", "Navarro", "Martínez", "967599200", "Visa");
            createReposicion_PO.RellenarCantidadLibro("Dune", "2");
            createReposicion_PO.PulsarReponer();
            createReposicion_PO.ConfirmarReposicion();
            var itemsEsperados = new List<string[]>
            {
                new string[] { "Dune", "Frank Herbert", "2", "12 €" }
            };
            Assert.True(detailsReposicion_PO.ComprobarDetalleReposicion("Elena Navarro Martínez", "967599200", "Visa", DateTime.Now, "24 €"));
            Assert.True(detailsReposicion_PO.ComprobarListaLibrosRepuestos(itemsEsperados));
        }
    }
}