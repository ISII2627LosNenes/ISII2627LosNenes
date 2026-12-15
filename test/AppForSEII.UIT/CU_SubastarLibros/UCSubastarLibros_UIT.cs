using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.CU_SubastarLibros
{
    public class UCSubastarLibros_UIT : UC_UIT
    {
        // Datos constantes de prueba que coinciden con los registros cargados por SeedData.cs en SQL Server
        // (ordenados alfabéticamente por título, igual que los devuelve LibroController.GetLibrosParaSubastar)
        private ListLibrosParaSubastar_PO listLibros;

        // Datos de libros con Stock > 0 según SeedData.cs (ordenados por Título)
        private const string libroTitulo1 = "Dune";
        private const string libroAutor1 = "Frank Herbert";
        private const string libroEditorial1 = "Ediciones Nova";
        private const string libroTipo1 = "Tapa Blanda";

        private const string libroTitulo2 = "El Resplandor";
        private const string libroAutor2 = "Stephen King";
        private const string libroEditorial2 = "Alianza Editorial";
        private const string libroTipo2 = "Tapa Blanda";

        private const string libroTitulo3 = "El Señor de los Anillos";
        private const string libroAutor3 = "J.R.R. Tolkien";
        private const string libroEditorial3 = "Minotauro";
        private const string libroTipo3 = "Edición Tapa Dura";

        private const string libroTitulo4 = "Los Pilares de la Tierra";
        private const string libroAutor4 = "Ken Follett";
        private const string libroEditorial4 = "Plaza & Janés";
        private const string libroTipo4 = "Edición de Bolsillo";

        private const string clienteNombre = "Peter";
        private const string clienteApellidos = "Jackson";
        private const string clienteTelefono = "677579707";
        private const string subastaDescripcion = "Puja por mi libro favorito de ciencia ficción";
        private const string precioPujaValido = "25";

        // Se ejecuta antes de cada test: abre la web principal e inicializa el PageObject de la pantalla de selección
        public UCSubastarLibros_UIT(ITestOutputHelper output) : base(output)
        {
            Initial_step_opening_the_web_page();
            listLibros = new ListLibrosParaSubastar_PO(_driver, _output);
        }
        // Precondición del CU3: inicia sesión como un cliente registrado en la BD
        private void Precondition_perform_login()
        {
            // Pon aquí un usuario válido que exista en la BD de AppForSEII.Web
            Perform_login("peter@uclm.es", "OtherPass12$");
        }
        // Pasos comunes a todos los tests: hacer login, esperar a que cargue el menú lateral y pulsar "Subastar Libros"
        private void InitialStepsForSubastarLibros_UIT()
        {
            Precondition_perform_login();
            listLibros.WaitForBeingVisible(By.Id("CreateSubasta"));
            System.Threading.Thread.Sleep(1000);
            _driver.FindElement(By.Id("CreateSubasta")).Click();
        }

        // Paso 2: Mostrar todos los libros disponibles (stock > 0) sin filtros
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_1_MostrarLibrosDisponiblesParaSubastar()
        {
            // Arrange
            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo1, libroAutor1, libroEditorial1, libroTipo1 },
                new string[] { libroTitulo2, libroAutor2, libroEditorial2, libroTipo2 },
                new string[] { libroTitulo3, libroAutor3, libroEditorial3, libroTipo3 },
                new string[] { libroTitulo4, libroAutor4, libroEditorial4, libroTipo4 }
            };

            // Act
            InitialStepsForSubastarLibros_UIT();
            listLibros.FilterLibros("", "");

            // Assert
            Assert.True(listLibros.CheckListOfLibros(expectedLibros));
        }

        // Flujo Alternativo 1: Filtrar libros por título y/o editorial
        [Theory]
        [InlineData(libroTitulo1, libroAutor1, libroEditorial1, libroTipo1, "Dune", "")]
        [InlineData(libroTitulo3, libroAutor3, libroEditorial3, libroTipo3, "", libroEditorial3)]
        [InlineData(libroTitulo2, libroAutor2, libroEditorial2, libroTipo2, "Resplandor", libroEditorial2)]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_2_3_4_AF1_FiltrarPorTituloYEditorial(
            string titulo, string autor, string editorial, string tipoLibro,
            string filterTitulo, string filterEditorial)
        {
            // Arrange
            var expectedLibros = new List<string[]>
            {
                new string[] { titulo, autor, editorial, tipoLibro }
            };

            // Act
            InitialStepsForSubastarLibros_UIT();
            listLibros.FilterLibros(filterTitulo, filterEditorial);

            // Assert
            Assert.True(listLibros.CheckListOfLibros(expectedLibros));
        }

        // Paso 3 y Flujo Alternativo 3: Añadir libros y eliminar uno del carrito actualizando el total
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_5_AF3_ModificarCarritoSubasta()
        {
            // Arrange (cada libro se añade inicialmente con 10 € en ListLibrosParaSubastar.razor)
            string expectedTotal = "10";

            // Act
            InitialStepsForSubastarLibros_UIT();
            listLibros.FilterLibros("", "");
            listLibros.SelectLibros(new List<string> { libroTitulo1, libroTitulo3 });
            listLibros.ModificarCarritoSubasta(libroTitulo3);

            // Assert
            Assert.True(listLibros.CheckCarritoSubasta(expectedTotal),
                $"El total del carrito debería ser {expectedTotal} € tras quitar {libroTitulo3}");
        }

        // Flujo Alternativo 4: Sin libros seleccionados no se puede continuar (botón Pujar deshabilitado/oculto)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_6_AF4_BotonPujarNoDisponibleSinLibros()
        {
            // Act
            InitialStepsForSubastarLibros_UIT();
            listLibros.FilterLibros("", "");
            listLibros.SelectLibros(new List<string> { libroTitulo1 });
            listLibros.ModificarCarritoSubasta(libroTitulo1);

            // Assert
            Assert.True(listLibros.CheckPujarButtonDisabled(),
                "El botón Pujar debería estar deshabilitado/oculto si no hay libros seleccionados");
        }

        // Flujo Alternativo 5: Errores de campos obligatorios y longitud de descripción opcional
        [Theory]
        [InlineData("", clienteApellidos, clienteTelefono, "", "NombreCliente")]
        [InlineData(clienteNombre, "", clienteTelefono, "", "ApellidosCliente")]
        [InlineData(clienteNombre, clienteApellidos, "", "", "Telefono")]
        [InlineData(clienteNombre, clienteApellidos, clienteTelefono, "Muy corta", "Descripcion")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_7_8_9_10_AF5_ErroresDatosObligatorios(
            string nombre, string apellidos, string telefono,
            string descripcion, string expectedError)
        {
            // Arrange
            var createSubasta = new CreateSubasta_PO(_driver, _output);

            // Act
            InitialStepsForSubastarLibros_UIT();
            listLibros.FilterLibros("", "");
            listLibros.SelectLibros(new List<string> { libroTitulo1 });
            listLibros.PujarLibros();

            createSubasta.FillInSubastaInfo(nombre, apellidos, telefono, "Visa", descripcion);
            createSubasta.PressConfirmarPujas();

            // Assert
            Assert.True(createSubasta.CheckValidationError(expectedError),
                $"Se esperaba error de validación conteniendo: {expectedError}");
        }

        // Flujo Alternativo 2: Precio de puja incorrecto (0 o menor que 0)
        [Theory]
        [InlineData("0")]
        [InlineData("-5")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_11_12_AF2_ErrorPrecioPujaIncorrecto(string precioInvalido)
        {
            // Arrange
            var createSubasta = new CreateSubasta_PO(_driver, _output);
            var expectedError = $"Error! El precio de puja para '{libroTitulo1}' debe ser mayor que 0.";

            // Act
            InitialStepsForSubastarLibros_UIT();
            listLibros.FilterLibros("", "");
            listLibros.SelectLibros(new List<string> { libroTitulo1 });
            listLibros.PujarLibros();

            createSubasta.FillInSubastaInfo(clienteNombre, clienteApellidos, clienteTelefono, "Visa", "");
            createSubasta.FillInPrecioPuja(libroTitulo1, precioInvalido);
            createSubasta.PressConfirmarPujas();

            // Assert
            Assert.True(createSubasta.CheckMessageError(expectedError),
                $"Se esperaba el mensaje de error: {expectedError}");
        }

        // Flujo Alternativo 3: Modificar la lista de pujas desde CreateSubasta (volver y quitar libro sin perder datos)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_13_AF3_ModificarLibrosDesdeCreate()
        {
            // Arrange
            var createSubasta = new CreateSubasta_PO(_driver, _output);
            var expectedSubastaItems = new List<string[]>
            {
                new string[] { libroTitulo1, libroAutor1, libroEditorial1 }
            };

            // Act
            InitialStepsForSubastarLibros_UIT();
            listLibros.FilterLibros("", "");
            listLibros.SelectLibros(new List<string> { libroTitulo1, libroTitulo3 });
            listLibros.PujarLibros();

            createSubasta.FillInSubastaInfo(clienteNombre, clienteApellidos, clienteTelefono, "Visa", "");
            createSubasta.PressModifyLibros();
            // vuelve a la pantalla de selección de libros y quita uno del carrito
            listLibros.ModificarCarritoSubasta(libroTitulo3);
            listLibros.PujarLibros();

            // Assert
            Assert.True(createSubasta.CheckListOfSubastaItems(expectedSubastaItems),
                "La lista de libros en CreateSubasta debería contener solo el libro restante");
            Assert.True(createSubasta.CheckNombreClienteValue(clienteNombre),
                "Los datos introducidos en el formulario deberían conservarse al modificar los libros");
        }

        // Flujo Alternativo 6: Cancelar confirmación para modificar los datos antes de guardar
        [Fact] // prueba unica con un solo conjunto de datos 
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_14_AF6_CancelarConfirmacionYModificarDatos()
        {
            // Arrange
            var createSubasta = new CreateSubasta_PO(_driver, _output);

            // Act
            InitialStepsForSubastarLibros_UIT();
            listLibros.FilterLibros("", "");
            listLibros.SelectLibros(new List<string> { libroTitulo1 });
            listLibros.PujarLibros();

            createSubasta.FillInSubastaInfo(clienteNombre, clienteApellidos, clienteTelefono, "Visa", subastaDescripcion);
            createSubasta.FillInPrecioPuja(libroTitulo1, precioPujaValido);
            createSubasta.PressConfirmarPujas();
            createSubasta.PressCancelModalDialog();

            // Assert: seguimos en CreateSubasta y el nombre sigue relleno para poder corregirlo
            Assert.True(createSubasta.CheckNombreClienteValue(clienteNombre),
                "Al cancelar la confirmación debería volver al paso 5 conservando los datos introducidos");
        }

        // Flujo Básico completo (Pasos 1 a 7) con los 3 métodos de pago: Visa, GooglePay y PayPal
        [Theory] //prueba dirigida por datos (uno por cada inlineData) para probar los 3 métodos de pago
        [InlineData("Visa")]
        [InlineData("GooglePay")]
        [InlineData("PayPal")]
        [Trait("LevelTesting", "Funcional Testing")] // etiqueta para filtrar pruebas de nivel funcional
        public void UC3_15_16_17_FlujoBasico(string metodoPago)
        {
            // Arrange (crea los Page Objects para las páginas de la subasta y prepara los mensajes esperados)
            var createSubasta = new CreateSubasta_PO(_driver, _output);
            var detailSubasta = new DetailSubasta_PO(_driver, _output);

            var expectedSubastaItems = new List<string[]>
            {
                new string[] { libroTitulo1, libroAutor1 }
            };

            // Act (ejecuta los pasos del flujo básico, reproduciendo la interacción del usuario con la web)
            InitialStepsForSubastarLibros_UIT();
            listLibros.FilterLibros("", "");
            // selecciona un libro y pulsa el botón Pujar
            listLibros.SelectLibros(new List<string> { libroTitulo1 });
            listLibros.PujarLibros();

            createSubasta.FillInSubastaInfo(clienteNombre, clienteApellidos, clienteTelefono, metodoPago, subastaDescripcion);
            createSubasta.FillInPrecioPuja(libroTitulo1, precioPujaValido);
            createSubasta.PressConfirmarPujas();
            createSubasta.PressOkModalDialog();

            // Assert (comprueba que la página de detalles de la subasta muestra los datos correctos)
            Assert.True(detailSubasta.CheckSubastaDetail(
                $"{clienteNombre} {clienteApellidos}",
                "677579707",
                DateTime.Now,
                subastaDescripcion,
                precioPujaValido),
                "Error: el resumen de la subasta en Details no coincide con lo esperado");

            Assert.True(detailSubasta.CheckListOfLibros(expectedSubastaItems),
                "Error: los libros mostrados en Details no coinciden con los subastados");
        }
        [Fact] 
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_18_F1_F3_examen()
        {
            var createSubasta = new CreateSubasta_PO(_driver, _output);
            var detailSubasta = new DetailSubasta_PO(_driver, _output);

            InitialStepsForSubastarLibros_UIT();
            listLibros.FilterLibros(libroTitulo1, "");
            listLibros.SelectLibros(new List<string> { libroTitulo1 });
            listLibros.FilterLibros("", libroEditorial2);
            listLibros.SelectLibros(new List<string> { libroTitulo2 });
            listLibros.ModificarCarritoSubasta(libroTitulo1);
            listLibros.PujarLibros();

            createSubasta.FillInSubastaInfo(clienteNombre, clienteApellidos, clienteTelefono, "PayPal", subastaDescripcion);
            createSubasta.FillInPrecioPuja(libroTitulo2, precioPujaValido);
            createSubasta.PressConfirmarPujas();
            createSubasta.PressOkModalDialog();

            var expectedSubastaItems = new List<string[]>
            {
                new string[] { libroTitulo2, libroAutor2 }
            };

            Assert.True(detailSubasta.CheckSubastaDetail(
                $"{clienteNombre} {clienteApellidos}",
                "677579707",
                DateTime.Now,
                subastaDescripcion,
                precioPujaValido),
                "Error: el resumen de la subasta en Details no coincide con lo esperado");

            Assert.True(detailSubasta.CheckListOfLibros(expectedSubastaItems),
                "Error: los libros mostrados en Details no coinciden con los subastados");
            
        }

    }
   
    
}

