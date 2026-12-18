using AppForSEII.API.Controllers;
using AppForSEII.API.Models;
using AppForSEII.API.DTOs.ReposicionDTOs;
namespace AppForSEII.UT.ReposicionController_test
{
    public class CreateReposicion_test: AppForSEII4SqliteUT //Hacemos esta herencia para poder hacer una base de datos temporal de preuba
    {
        private readonly DateTime fecha = new DateTime(2024, 6, 1); //Necesito crear este atributo para poder comparar verdaderamente los dos tickets
                                                                    //Si solo pongo datetime.now, como se hace en miliseguddndos diferentes da error
        public CreateReposicion_test(){
            //Creamos la base de datos de mentira para probar que funcione
            var admin = new ApplicationUser("1", "Elena", "Navarro Martínez", "elena@uclm.es")
            {
                PhoneNumber = "967599200"
            };
            var visa = new Visa("4532015112830366", "12/28");
            var genero = new Genero(1, "Ciencia Ficción");
            var editorial = new Editorial(1, "Edición Nova");
            //SIN stock es el camino bueno, nos permite probar que funcione
            var libroSinStock = new Libro(
                1,                         
                genero, 1,             // Genero 1: Ciencia Ficción
                editorial, 1,         // Editorial 1: Edición Nova
                "Dune",                    // Titulo (Puedes ajustarlo, no sale en el log)
                "Tapa Blanda",                  // TipoLibro
                "Frank Herbert",           // Autor
                3,                         // CalificacionMedia = 3
                DateTime.Now,              // FechaSubasta
                new DateTime(1965, 8, 1),  // FechaLanzamiento
                20.0m,                     // PrecioCompra
                0m,                        // PrecioPuja
                15.0m,                     // PrecioReposicion
                0,                        // Stock
                new List<CompraItem>(),    
                new List<ResenaItem>(),    
                new List<SubastaItem>(),   
                new List<ReposicionItem>() 
            );
            //Con stock es el camino malo, nos permite probar que falle
            var libroConStock = new Libro(
                2,                         
                genero, 1,             // Genero 1: Ciencia Ficción
                editorial, 1,         // Editorial 1: Edición Nova
                "Patrones de Diseño",                    // Titulo (Puedes ajustarlo, no sale en el log)
                "Tapa Dura",                  // TipoLibro
                "Erich Gamma",           // Autor
                5,                         // CalificacionMedia = 5
                DateTime.Now,              // FechaSubasta
                new DateTime(2026, 10, 26),  // FechaLanzamiento
                45.0m,                     // PrecioCompra
                20m,                        // PrecioPuja
                35.5m,                     // PrecioReposicion
                1,                        // Stock
                new List<CompraItem>(),    
                new List<ResenaItem>(),    
                new List<SubastaItem>(),   
                new List<ReposicionItem>() 
            );
            //Añadimos todo a la base de datos de prueba para que el controlador lo peuda probar
            _context.Users.Add(admin);
            _context.MetodoPago.Add(visa);
            _context.Genero.Add(genero);
            _context.Editorial.Add(editorial);
            _context.Libro.Add(libroSinStock);
            _context.Libro.Add(libroConStock);
            _context.SaveChanges();
        }
        // Este metodo seria theory, ya que se va a ejecutar varias veces con distintos parametros
        // Devuelve una lista de arrays de objetos, donde cada array es un caso de prueba distinto.
        public static IEnumerable<object[]> TestCasesFor_CreateReposicion()
        {
            var itemConStock = new ReposicionItemDTO(2, "", "", 10, 15.0m);
            var itemSinStock = new ReposicionItemDTO(1, "", "", 10, 15.0m);
            var repoConStockDisponible = new ReposicionForCreateDTO("Título", "Elena", "Navarro", "Martínez", "967599200", "Visa", "Comentario", new List<ReposicionItemDTO> { itemConStock });
            var repoSinItems = new ReposicionForCreateDTO("Título", "Elena", "Navarro", "Martínez", "967599200", "Visa", "Comentario", new List<ReposicionItemDTO>());
            var admin = new ReposicionForCreateDTO("Título", "AdminInexistente", "Navarro", "Martínez", "967599200", "Visa", "Comentario", new List<ReposicionItemDTO> { itemSinStock });
            var visa = new ReposicionForCreateDTO("Título", "Elena", "Navarro", "Martínez", "967599200", "MetodoPagoInexistente", "Comentario", new List<ReposicionItemDTO> { itemSinStock });
            var libro = new ReposicionForCreateDTO("Título", "Elena", "Navarro", "Martínez", "967599200", "Visa", "Comentario", new List<ReposicionItemDTO> { new ReposicionItemDTO(999, "", "", 7, 15.0m) });
            var cantidadMal = new ReposicionForCreateDTO("Título", "Elena", "Navarro", "Martínez", "967599200", "Visa", "Comentario", new List<ReposicionItemDTO> { new ReposicionItemDTO(1, "", "", 2, 15.0m) });            
            /*
            {
  "tituloRepo": "Examen",
  "nombreAdmin": "Elena",
  "papellido": "Navarro",
  "sapellido": "Martínez",
  "telefonoAdmin": "967599200",
  "metodoPago": "Visa",
  "comentario": "string",
  "reposicionItems": [
    {
      "libroId": 5,
      "titulo": "Patrones de Diseño",
      "autor": "Erich Gamma",
      "cantidadReposicion": 3,
      "precioReposicion": 15
    }
  ]
}
            */
            var allTest = new List<object[]>
            {
                // Error de stock
                new object[] { repoConStockDisponible, "El libro con ID: 2 tiene stock disponible, no se peude reponer." },
                // Error de carrito vacío
                new object[] { repoSinItems, "La reposición debe contener al menos un libro." },
                new object[]{admin, "No se encontró un administrador con nombre: AdminInexistente"},
                new object[]{visa, "¡Error! El método de pago 'MetodoPagoInexistente' no es válido."},
                new object[]{libro, "No se encontró un libro con ID: 999"},
                new object[]{cantidadMal, "¡Error!, no se puede reponer un numero par de libros"}

            };
            return allTest;
        }
        [Theory] //Teory = Se va a ejecutar varias veces con distintos parametros
        [Trait("LevelTesting", "Unit Testing")] //Es un test unitario
        [Trait("Database", "WithoutFixture")] //Es una base de datos de mentira, cada test es aisaldo
        [MemberData(nameof(TestCasesFor_CreateReposicion))] //Le decimos que los parametros de entrada se van a sacar del metodo TestCasesFor_CreateReposicion
        public async Task CreateReposicion_Error_test(ReposicionForCreateDTO reposicionForCreate, string errorExpected)
        {
            //Preparacion o arrange
            //El controlador pide un logger, pero usamos mock que no hace nada, solo es para que compile
            var mock = new Mock<ILogger<ReposicionController>>();
            ILogger<ReposicionController> logger = mock.Object;
            
            //Hacemos el controlador con la base de datos de mentira y el logger de mentira
            var controller = new ReposicionController(_context, logger);

            //Actuacion o act
            var result = await controller.CreateReposicion(reposicionForCreate);
           
           //Verificamos que el controlador devuelve el erorr 400 BadRequest con el mensaje de error esperado
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);
            var errorActual = problemDetails.Errors.First().Value[0];
             
            
            

            //Comprobamos que el mensaje de error sea el esperado
            Assert.Equal(errorExpected, errorActual); 
        }
        [Fact]//Fact = Se va a ejecutar una sola vez, no es parametrizado
        [Trait("Database", "WithoutFixture")] //Es una base de datos de mentira, cada test es aisaldo
        [Trait("LevelTesting","Unit Testing")] //Se hace el test unitario
        public async Task CreateReposicion_Success_test()
        {
            //Preparacion o arrange
            var mock = new Mock<ILogger<ReposicionController>>();
            ILogger<ReposicionController> logger = mock.Object;
            var controller = new ReposicionController(_context, logger);

            var entradas = new List<ReposicionItemDTO>(){
                new ReposicionItemDTO(1, "Dune", "Frank Herbert", 15, 15.0m)

            };
            var reposicionForCreate = new ReposicionForCreateDTO("Reposición Urgente", "Elena", "Navarro", "Martínez", "967599200", "Visa", "Comentario de prueba", entradas);
            //Esto es lo que esperamos que nos devuelva el sistema
            var expectedReposicionDetailDTO = new ReposicionDetailDTO(
                1, "Reposición Urgente", "Elena", "Navarro", "Martínez", "967599200", 
                "Dune", "Frank Herbert", 15, "Visa", fecha, 225.0m, entradas
            );
            //ACT
            var resultado = await controller.CreateReposicion(reposicionForCreate);
           
           //Verificamos que el controlador devuelve un resultado creado
            var createdResult = Assert.IsType<CreatedAtActionResult>(resultado);
            //Vemos el ticket generado
            var reposicionDetailActual = Assert.IsType<ReposicionDetailDTO>(createdResult.Value);
            

            // Ajustamos la fecha para la comparación, ya que la fecha generada en el controlador puede diferir ligeramente de la fecha esperada
            reposicionDetailActual.FechaReposicion = expectedReposicionDetailDTO.FechaReposicion; // Ajustamos la fecha para la comparación
            //Comprobamos que el ticket generado es igual al que esperabamos
            Assert.Equal(expectedReposicionDetailDTO, reposicionDetailActual);
            
        }
        
    }
    
}