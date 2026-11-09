using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs.SubastaDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UT.SubastaController_test
{

    public class CreateSubastas_test : AppForSEII4SqliteUT
    {
        // Constantes para reutilizar en todos los tests (igual que en tu ejemplo)
        private const string _nombreCliente = "Peter";
        private const string _apellidosCliente = "Jackson";
        private const string _telefono = "611223344";
        private const int _metodoPagoId = 1;

        private const string _libro1Titulo = "Dune";
        private const string _libro1Autor = "Frank Herbert";
        private const string _libro1Editorial = "Minotauro";

        private const string _libro2Titulo = "Patrones de Diseño";
        private const string _libro2Autor = "Erich Gamma";

        private const string _libro2Editorial = "Addison-Wesley";

       public CreateSubastas_test()
        {
            // Asignamos Ids explícitos a Género y Editorial para pasarlos al constructor de Libro
            var genero = new Genero { Id = 1, Nombre = "Ciencia Ficción" };
            var editorial = new Editorial { Id = 1, Nombre = _libro1Editorial };
            
            var visa = new Visa("4532015112830366", "12/28") { Id = _metodoPagoId };
            
            ApplicationUser user = new ApplicationUser("3", _nombreCliente, _apellidosCliente, "peter@uclm.es")
            {
                Name = _nombreCliente,
                Surname = _apellidosCliente,
                PhoneNumber = _telefono
            };

            var libros = new List<Libro>()
            {
                // Libro 1: Disponible (Stock = 10)
                new Libro(
                    1,                                // id
                    genero,                           // genero
                    1,                                // generoId
                    editorial,                        // editorial
                    1,                                // editorialId
                    _libro1Titulo,                    // titulo
                    "Tapa Blanda",                    // tipoLibro
                    _libro1Autor,                     // autor
                    5,                                // calificacionMedia
                    DateTime.Now.AddDays(10),         // fechaSubasta
                    new DateTime(1965, 8, 1),         // fechaLanzamiento
                    15.00m,                           // precioCompra
                    10m,                              // precioPuja (importante para el test)
                    12.00m,                           // precioReposicion
                    10,                               // stock (importante para el test)
                    new List<CompraItem>(),           // compraItems
                    new List<ResenaItem>(),           // resenaItems
                    new List<SubastaItem>(),          // subastaItems
                    new List<ReposicionItem>()        // reposicionItems
                ),

                // Libro 2: NO Disponible (Stock = 0) para forzar el error
                new Libro(
                    2,                                // id
                    genero,                           // genero
                    1,                                // generoId
                    editorial,                        // editorial
                    1,                                // editorialId
                    _libro2Titulo,                    // titulo
                    "Tapa Dura",                      // tipoLibro
                    _libro2Autor,                     // autor
                    5,                                // calificacionMedia
                    DateTime.Now.AddDays(15),         // fechaSubasta
                    new DateTime(1994, 10, 21),       // fechaLanzamiento
                    25.00m,                           // precioCompra
                    20m,                              // precioPuja (importante para el test)
                    22.00m,                           // precioReposicion
                    0,                                // stock = 0 (importante para el test)
                    new List<CompraItem>(),           // compraItems
                    new List<ResenaItem>(),           // resenaItems
                    new List<SubastaItem>(),          // subastaItems
                    new List<ReposicionItem>()        // reposicionItems
                )
            };

            _context.ApplicationUsers.Add(user);
            _context.MetodoPago.Add(visa);
            _context.Genero.Add(genero);
            _context.Editorial.Add(editorial);
            _context.AddRange(libros);
            _context.SaveChanges();
        }
        public static IEnumerable<object[]> TestCasesFor_CreateSubasta_Error()
        {
            var subastaItemsOk = new List<SubastaItemDTO>() { new SubastaItemDTO(_libro1Titulo, _libro1Autor, _libro1Editorial, 15m, "Mi puja") };

            // 1. Error: Lista de libros vacía
            var subastaNoItems = new SubastaForCreateDTO(_nombreCliente, _apellidosCliente, _telefono, _metodoPagoId, "Descripción muy larga válida", new List<SubastaItemDTO>());

            // 2. Error: Descripción demasiado corta (< 20 caracteres)
            var subastaDescCorta = new SubastaForCreateDTO(_nombreCliente, _apellidosCliente, _telefono, _metodoPagoId, "corta", subastaItemsOk);

            // 3. Error: Usuario no registrado (Le pasamos descripción null para cubrir la rama vacía de la línea 74)
            
            // 3. Error: Usuario no registrado (Le pasamos descripción null para cubrir la rama vacía)
            var subastaUsuarioMal = new SubastaForCreateDTO("Usuario", "Falso", _telefono, _metodoPagoId, null, subastaItemsOk);

            // 4. Error: Libro sin stock
            var itemsSinStock = new List<SubastaItemDTO>() { new SubastaItemDTO(_libro2Titulo, _libro2Autor, _libro1Editorial, 25m, "Mi puja") };
            var subastaLibroSinStock = new SubastaForCreateDTO(_nombreCliente, _apellidosCliente, _telefono, _metodoPagoId, "Descripción muy larga válida", itemsSinStock);

            // 5. Error: Precio de puja incorrecto (<= 0)
            var itemsPujaMal = new List<SubastaItemDTO>() { new SubastaItemDTO(_libro1Titulo, _libro1Autor, _libro1Editorial, 0m, "Mi puja") };
            var subastaPujaMal = new SubastaForCreateDTO(_nombreCliente, _apellidosCliente, _telefono, _metodoPagoId, "Descripción muy larga válida", itemsPujaMal);

            // 6. Error: Descripción demasiado larga (> 100 caracteres) 
            var subastaDescLarga = new SubastaForCreateDTO(_nombreCliente, _apellidosCliente, _telefono, _metodoPagoId, new string('A', 105), subastaItemsOk);

            // 7. Error: Método de pago no existe (ID 999) 
            // 6. Error: Método de pago no existe (ID 999 no está en el constructor)
            var subastaPagoMal = new SubastaForCreateDTO(_nombreCliente, _apellidosCliente, _telefono, 999, "Descripción muy larga válida", subastaItemsOk);

            // error examen
            var nombrePepe = new SubastaForCreateDTO("Pepe",_apellidosCliente,_telefono,_metodoPagoId,"Descripcion muy larga valida",subastaItemsOk);
            var nombrePaco = new SubastaForCreateDTO("Paco",_apellidosCliente,_telefono,_metodoPagoId,"Descripcion muy larga valida",subastaItemsOk);


            var allTests = new List<object[]>
            {
                new object[] { subastaNoItems, "Error! Debes incluir al menos un libro para subastar" },
                new object[] { subastaDescCorta, "Error! La descripción debe tener entre 20 y 100 caracteres" },
                new object[] { subastaUsuarioMal, "Error! El cliente no está registrado" },
                new object[] { subastaLibroSinStock, $"Error! El libro '{_libro2Titulo}' no está disponible para subasta (stock=0)" },
                new object[] { subastaPujaMal, $"Error! El precio de puja para '{_libro1Titulo}' debe ser mayor que 0" },
                new object[] { subastaDescLarga, "Error! La descripción debe tener entre 20 y 100 caracteres" }, 
                new object[] { subastaPagoMal, "Error! El método de pago es obligatorio y debe existir" },
                new object[] {nombrePepe, "¡Error!, los Pacos y los Pepes no pueden pujar"},
                new object[] {nombrePaco, "¡Error!, los Pacos y los Pepes no pueden pujar"}
            };

            return allTests;
        }

        [Theory] //evaluamos varios casos de prueba con la misma función
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        [MemberData(nameof(TestCasesFor_CreateSubasta_Error))] //Llama a la funcion TestCasesFor_CreateSubasta_Error que recibe los parametros de los new object{}
        public async Task CreateSubasta_Error_test(SubastaForCreateDTO subastaDTO, string errorExpected)
        {
            // Arrange
            var mock = new Mock<ILogger<SubastaController>>();
            ILogger<SubastaController> logger = mock.Object;
            var controller = new SubastaController(_context, logger);

            // Act
            var result = await controller.CreateSubasta(subastaDTO);

            // Assert
            // miramos que el tipo de respuesta es BadRequest y obtenemos el error devuelto
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);

            var errorActual = problemDetails.Errors.First().Value[0];

            //miramos que el error esperado está contenido en el error real (ya que puede haber varios errores)
            Assert.StartsWith(errorExpected, errorActual);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task CreateSubasta_Success_test()
        {
            // Arrange
            var mock = new Mock<ILogger<SubastaController>>();
            ILogger<SubastaController> logger = mock.Object;
            var controller = new SubastaController(_context, logger);

            var itemsDto = new List<SubastaItemDTO>() { new SubastaItemDTO(_libro1Titulo, _libro1Autor, _libro1Editorial, 25m, "Mi primera puja") };

            var subastaDTO = new SubastaForCreateDTO(
                _nombreCliente, _apellidosCliente, _telefono, _metodoPagoId,
                "Descripción generada desde test", itemsDto
            );

            // ID = 1 porque la base de datos de test está vacía antes de este post
            // Creamos el DTO esperado para la respuesta, con la fecha de subasta que se generará en el controlador
            var expectedSubastaDetailDTO = new SubastaDetailDTO(
                1, _nombreCliente, _apellidosCliente, _telefono, 25m, DateTime.Now,
                "Descripción generada desde test", itemsDto
            );

            // Act: Disparamos la acción real que queremos evaluar (CreateSubasta)
            var result = await controller.CreateSubasta(subastaDTO);

            // Assert
            // miramos que el tipo de respuesta es CreatedAtActionResult y obtenemos el valor devuelto
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            var actualSubastaDetailDTO = Assert.IsType<SubastaDetailDTO>(createdResult.Value);

            // Igualamos la fecha para que el test no falle por diferencias de milisegundos
            expectedSubastaDetailDTO.FechaSubasta = actualSubastaDetailDTO.FechaSubasta;

            Assert.Equal(expectedSubastaDetailDTO, actualSubastaDetailDTO);
        }
    }
}