using AppForSEII.API.Controllers;
using AppForSEII.API.Models;
using AppForSEII.API.DTOs.CompraDTOs;



namespace AppForSEII.UT.ComprasController_test
{
    public class GetDetailsForCompras_test : AppForSEII4SqliteUT 
    {
        public GetDetailsForCompras_test()
        {
            // 1. ARRANGEMENT DE LA BASE DE DATOS FALSA (SQLite)
            //Instancio las entidades asegurandome de rellenar los campos obligatorios (NOT NULL)
            var genero = new Genero { Nombre = "Ciencia Ficción" };
            var editorial = new Editorial { Nombre = "Ediciones Nova" };
            var metodoPago = new Visa { NumeroTarjeta = "4532015112830366", FechaVencimiento = "12/28" }; 
            var cliente = new ApplicationUser { Id = "1", Name = "Elena", Surname = "Navarro Martínez", PhoneNumber = "600111222" };
            var libro = new Libro { Titulo = "Dune", Stock = 50, PrecioCompra = 19.99m, Genero = genero, Editorial = editorial, TipoLibro = "Tapa Blanda", Autor = "Frank Herbert"};


            //Creo la compra usando estas entidades creadas
            var compraGuardada = new Compra(DateTime.Now, new List<CompraItem>(), "DESC10", cliente, metodoPago, "Calle Mayor 10, Albacete");
            var item = new CompraItem(2, libro, compraGuardada);
            compraGuardada.CompraItems.Add(item);
            compraGuardada.PrecioTotal = 39.98m;


            //Guardo todo en la base de datos en memoria para que los test puedan consultarlo
            _context.AddRange(genero, editorial, metodoPago, cliente, libro);
            _context.Add(compraGuardada);
            _context.SaveChanges(); // Persistimos en la BD falsa
        }
        
        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task GetDetailsForCompras_Found_test()
        {
            // 1. ARRANGE (Preparar el test)
            // Creamos un mock (simulacro) del logger porque el constructor del controlador lo necesita 
            var mock = new Mock<ILogger<ComprasController>>();
            ILogger<ComprasController> logger = mock.Object;            
            var controller = new ComprasController(_context, logger);

            // Buscamos la compra que el constructor metió en la BD falsa para sacar su fecha exacta.
            var compraEnBd = _context.Compra.First(); 

            // Construyo el DTO que espero que me devuelva el controlador
            var expectedDTO = new ComprasDetailDTO(
                compraEnBd.Id, // Debería ser 1
                compraEnBd.FechaCompra,
                "Elena",
                "Navarro Martínez",
                "Calle Mayor 10, Albacete",
                "600111222",
                "Visa",
                "DESC10",
                new List<CompraItemDTO>()
            );
            
            var itemEsperado = new CompraItemDTO(1, "Dune", "Ciencia Ficción", "Ediciones Nova", 2, 19.99m);
            expectedDTO.LibrosComprados.Add(itemEsperado);
            

            // 2. ACT (Ejecutar el metodo a probar)
            // Ejecutamos el método pasándole el ID 1
            var result = await controller.GetDetailsForCompras(1);

            // 3. ASSERT (Verificar que ha hecho lo correcto)
            // Compruebo que la respuesta es de tipo "200 OK"
            var okResult = Assert.IsType<OkObjectResult>(result);
            
            //Saco el contenido del OK y compruebo que es un DTO del tipo correcto
            var actualDTO = Assert.IsType<ComprasDetailDTO>(okResult.Value);
            
            //Compruebo que los datos que ha devuelto son idénticos a los que esperaba
            //Funciona gracias al método Equals del DTO
            Assert.Equal(expectedDTO, actualDTO);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task GetDetailsForCompras_NotFound_test()
        {
            // 1. ARRANGE 
            var mock = new Mock<ILogger<ComprasController>>();
            ILogger<ComprasController> logger = mock.Object;
            var controller = new ComprasController(_context, logger);

            // 2. ACT 
            // Busco un ID que sé seguro que no existe en la BD falsa (99)
            var result = await controller.GetDetailsForCompras(99);

            // 3. ASSERT (Afirmar)
            // Compruebo que el controlador detecta que no existe y devuelve un error 404 (NotFound)
            Assert.IsType<NotFoundResult>(result);
        }
    }
}