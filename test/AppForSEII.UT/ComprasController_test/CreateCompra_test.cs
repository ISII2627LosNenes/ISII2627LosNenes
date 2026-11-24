using AppForSEII.API.Controllers;
using AppForSEII.API.Models;
using AppForSEII.API.DTOs.CompraDTOs;

namespace AppForSEII.UT.ComprasController_test
{
    
    public class CreateCompra_test : AppForSEII4SqliteUT
    {
        private const string _nombre = "Elena";
        private const string _apellidos = "Navarro Martínez";
        private const string _metodoPago = "Visa";

        public CreateCompra_test()
        {
            
            // 1. ARRANGEMENT DE LA BASE DE DATOS (Catálogo inicial)
            var genero = new Genero(1, "Ciencia Ficción");
            var editorial = new Editorial(1, "Ediciones Nova");
            var metodoPago = new Visa("4532015112830366", "12/28"); 
            var cliente = new ApplicationUser("1", _nombre, _apellidos, "600111222", "elena@uclm.es");

            var libro = new Libro(1, "Dune", 50, 19.99m, genero, editorial, new DateTime(1965, 8, 1), "Tapa Blanda", "Frank Herbert");

            _context.AddRange(genero, editorial, metodoPago, cliente, libro);
            _context.SaveChanges();

        }

        // PRUEBAS DE LOS ERRORES
        public static IEnumerable<object[]> TestCasesFor_CreateCompra_Errors()
        {
            // Mock del item valido para Dune (ID 1, Cantidad 2)
            var itemValido = new CompraItemDTO(1, "Dune", "Ciencia Ficción", "Ediciones Nova", 2, 19.99m);

            // CASO 1.1: Carrito nulo (no envía ni siquiera la lista)
            var compraNula = new CompraForCreateDTO(_nombre, _apellidos, "Calle Mayor", "600111222", _metodoPago, "DESC10", null);

            // Caso 1.2: Carrito vacío (Lista vacía)
            var compraSinItems = new CompraForCreateDTO(_nombre, _apellidos, "Calle Mayor", "600111222", _metodoPago, "DESC10", new List<CompraItemDTO>());


            // Caso 2: Usuario inventado que no existe en la BD
            var compraUsuarioFalso = new CompraForCreateDTO("Víctor", "Zaragoza", "Calle Mayor", "600111222", _metodoPago, "DESC10", new List<CompraItemDTO> { itemValido });

            // Caso 3: Método de pago que no existe (ej. "Revolut")
            var compraPagoFalso = new CompraForCreateDTO(_nombre, _apellidos, "Calle Mayor", "600111222", "Revolut", "DESC10", new List<CompraItemDTO> { itemValido });

            // Caso 4: Libro que no existe en el catálogo (ID 99)
            var itemInexistente = new CompraItemDTO(99, "", "", "", 1, 0m);
            var compraLibroFalso = new CompraForCreateDTO(_nombre, _apellidos, "Calle Mayor", "600111222", _metodoPago, "DESC10", new List<CompraItemDTO> { itemInexistente });

            // Caso 5: No hay stock suficiente (pedimos 100, pero solo hay 50 de Dune)
            var itemSinStock = new CompraItemDTO(1, "Dune", "Ciencia Ficción", "Ediciones Nova", 100, 19.99m);
            var compraSinStock = new CompraForCreateDTO(_nombre, _apellidos, "Calle Mayor", "600111222", _metodoPago, "DESC10", new List<CompraItemDTO> { itemSinStock });


            //Caso del examen
            var compraSinCalle = new CompraForCreateDTO(_nombre,_apellidos, "C/Rosario","600111222", _metodoPago, "DESC10",new List<CompraItemDTO> { itemValido });

            // Empaquetamos los DTOs falsos junto a los mensajes de error EXACTOS que hay en el controlador
            var allTests = new List<object[]>
            {
                new object[] { compraNula, "¡Error! Debes incluir al menos un libro en tu carrito de compra." },
                new object[] { compraSinItems, "¡Error! Debes incluir al menos un libro en tu carrito de compra." },
                new object[] { compraUsuarioFalso, "¡Error! El usuario no está registrado o los datos no coinciden." },
                new object[] { compraPagoFalso, "¡Error! El método de pago 'Revolut' no es válido." },
                new object[] { compraLibroFalso, "¡Error! El libro con ID 99 no existe en el catálogo." },
                new object[] { compraSinStock, "¡Error! No hay suficiente stock para el libro 'Dune'." },
                new object[] { compraSinCalle, "¡Error! La dirección de envío debe contener la palabra Calle."} 
            };

            return allTests;
        
        }

        [Theory]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        [MemberData(nameof(TestCasesFor_CreateCompra_Errors))]
        public async Task CreateCompra_Error_test(CompraForCreateDTO carritoFalso, string errorEsperado) 
        {

            // Arrange
            var mock = new Mock<ILogger<ComprasController>>();
            ILogger<ComprasController> logger = mock.Object;
            var controller = new ComprasController(_context, logger);

            // Act
            var result = await controller.CreateCompra(carritoFalso);

            // Assert
            // Compruebo que salta un error 400 (BadRequest)
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);

            // Saco el primer texto de error que devolvió el controlador
            var errorReal = problemDetails.Errors.First().Value[0];


            // Verifico que el error devuelto comienza por el texto que esperábamos
            Assert.StartsWith(errorEsperado, errorReal);

        }

        //PRUEBA DEL ÉXITO 
        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task CreateCompra_Success_test()
        {
            // Arrange
            var mock = new Mock<ILogger<ComprasController>>();
            ILogger<ComprasController> logger = mock.Object;
            var controller = new ComprasController(_context, logger);

            // Creo un carrito 100% válido comprando 2 unidades de Dune (2 x 19.99 = 39.98)
            var itemsValidos = new List<CompraItemDTO> { new CompraItemDTO(1, "Dune", "Ciencia Ficción", "Ediciones Nova", 2, 19.99m) };
            var carritoBueno = new CompraForCreateDTO(_nombre, _apellidos, "Calle Mayor 10", "600111222", _metodoPago, "DESC10", itemsValidos);

            // Act
            var result = await controller.CreateCompra(carritoBueno);

            // Assert
            // 1. Verifico que devuelve un código HTTP 201 (Creado) y extraigo la compra
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            var compraGuardada = Assert.IsType<ComprasDetailDTO>(createdResult.Value);

            // 2. Construyo el DTO completo que espero recibir
            var itemEsperado = new CompraItemDTO(1, "Dune", "Ciencia Ficción", "Ediciones Nova", 2, 19.99m);
            var expectedDTO = new ComprasDetailDTO(
                compraGuardada.Id,
                compraGuardada.FechaCompra,
                _nombre,
                _apellidos,
                "Calle Mayor 10",
                "600111222",
                _metodoPago,
                "DESC10",
                new List<CompraItemDTO> { itemEsperado }
            );

            // 3. Comprueblo el objeto entero
            Assert.Equal(expectedDTO, compraGuardada);

            // 4. Verifico la base de datos para confirmar que se restó el stock correctamente (50 - 2 = 48)
            var libroEnBd = _context.Libro.First(l => l.Id == 1);
            Assert.Equal(48, libroEnBd.Stock);


        }

    }

}