using AppForSEII.API.Controllers;
using AppForSEII.API.Models;
using AppForSEII.API.DTOs.LibroDTOs;

namespace AppForSEII.UT.LibroController_test
{
    
    public class GetLibrosParaComprar_test : AppForSEII4SqliteUT
    {
        public GetLibrosParaComprar_test()
        {
            // Arrange de la base de datos falsa
            // Creo los géneros y la editorial para crear los libros
            var genero1 = new Genero(1, "Ciencia Ficción");
            var genero2 = new Genero(2, "Fantasía");
            var editorial = new Editorial(1, "Ediciones Nova");

            // Libro 1: Cumple todo, Stock = 10 y Precio = 15 
            var libro1 = new Libro(1, "Dune", 10, 15.00m, genero1, editorial, new DateTime(1965, 8, 1), "Tapa Blanda", "Frank Herbert");

            // Libro 2: Para probar filros. Es más caro (25) y de otro género (Fantasía)
            var libro2 = new Libro(2, "El Señor de los Anillos", 5, 25.00m, genero2, editorial, new DateTime(1954, 7, 29), "Tapa Dura", "J.R.R. Tolkien");

            // Libro 3: TIENE STOCK CERO. Como mi controlador tiene un .Where(l => l.Stock > 0), este libro nunca debe aparecer.
            var libro3 = new Libro(3, "Libro Agotado", 0, 10.00m, genero1, editorial, new DateTime(2000, 1, 1), "Bolsillo", "Anónimo");
            
            _context.AddRange(genero1, genero2, editorial, libro1, libro2, libro3);
            _context.SaveChanges();

        }

        public static IEnumerable<object?[]> TestCasesFor_GetLibrosParaComprar_OK() 
        {
            // Construyo los DTOs exactamente igual a como espero que me los devuelva mi Select()
            var dtoDune = new LibroParaComprarDTO(1, "Dune", new DateTime(1965, 8, 1), "Ciencia Ficción", "Ediciones Nova", 15.00m);
            var dtoLords = new LibroParaComprarDTO(2, "El Señor de los Anillos", new DateTime(1954, 7, 29), "Fantasía", "Ediciones Nova", 25.00m);

            // CASO 1: Sin filtros (null, null).
            // Me tiene que devolver Dune y El Señor de los Anillos, ordenados alfabéticamente por Título.
            // "Libro Agotado" no sale porque tiene stock 0.
            var sinFiltros = new List<LibroParaComprarDTO> { dtoDune, dtoLords }.OrderBy(l => l.Titulo).ToList();

            // CASO 2: Filtrar solo por Género = "Ciencia Ficción". 
            // Solo debe devolver Dune. ("Libro Agotado" es de Ciencia Ficción pero no tiene stock).
            var filtroGenero = new List<LibroParaComprarDTO> { dtoDune };

            // CASO 3: Filtrar solo por Precio Máximo = 20.00
            // Solo devuelve Dune (15€). El Señor de los Anillos se queda fuera porque vale 25€.
            var filtroPrecio = new List<LibroParaComprarDTO> { dtoDune };

            // CASO 4: Filtrar buscando algo que no existe (ej. Género "Terror")
            // Devuelve lista vacía, pero un 200 OK.
            var sinResultados = new List<LibroParaComprarDTO>();

            // Empaqueto los parámetros en el mismo orden que pide mi test: (string? genero, decimal? precioMax, List<DTO> esperado)
            var allTests = new List<object?[]>
            {
                new object?[] { null, null, sinFiltros },
                new object?[] { "Ciencia Ficción", null, filtroGenero },
                new object?[] { null, 20.00m, filtroPrecio },
                new object?[] { "Terror", null, sinResultados }
            };

            return allTests;

        }

        [Theory]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        [MemberData(nameof(TestCasesFor_GetLibrosParaComprar_OK))]
        public async Task GetLibrosParaComprar_OK_test(string? filtroGenero, decimal? filtroPrecioMax, List<LibroParaComprarDTO> librosEsperados) 
        {
            //Arrange
            var mock = new Mock<ILogger<LibroController>>();
            ILogger<LibroController> logger = mock.Object;
            
            // Instancio el LibroController, pasándole la base de datos falsa y el logger falso.
            var controller = new LibroController(_context, logger);

            //Act
            // Le paso los filtros. Como es [Theory], se ejecutará 4 veces metiendo automáticamente los datos de los 4 casos anteriores.
            var result = await controller.GetLibrosParaComprar(filtroGenero, filtroPrecioMax);

            //Assert
            // 1. Verifico que mi controlador siempre devuelve un HTTP 200 OK
            var okResult = Assert.IsType<OkObjectResult>(result);
            
            // 2. Extraigo la lista de libros real que me ha devuelto el controlador
            var librosReales = Assert.IsType<List<LibroParaComprarDTO>>(okResult.Value);

            // 3. Compruebo que la lista devuelta tiene los libros exactos que esperaba para estos filtros (y en el orden correcto)
            Assert.Equal(librosEsperados, librosReales);


        }

    }

}