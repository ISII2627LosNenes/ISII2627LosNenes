using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs.LibroDTOs;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.ObjectPool;
using Moq;
using Microsoft.AspNetCore.Mvc;

namespace AppForSEII.UT.ResenaController_test;
                                       //DATO IMPORTANTE EL AppForSEII4SqliteUT
public class GetLibrosForResena_test : AppForSEII4SqliteUT  //heredo de esta clase para poder simular la base de datos de prueba
{
    public GetLibrosForResena_test()
    {

        /*  
            En el constructor añado las instancias que voy a usar/voy a tener en la base de datos de prueba

            Añado todo lo necesario para poder hacer la prueba en este caso como necesito los libros (por lo tanto tambien generos y editoriales)
            Solo creo estas instancias y no es necesario crear ninguna más
            Los libros luego seran utilizados para la salida (dependiendo si nos pasan genero y/o tipoLibro) y compararlos con los DTOs que les pasemos
        */
        var generos = new List<Genero>()
        {
            new Genero(1, "Ciencia Ficción"),
            new Genero(2, "Fantasía Épica"),
            new Genero(3, "Terror Psicológico")
        };

        var editoriales = new List<Editorial>()
        {
            new Editorial(1, "Edición Nova"), 
            new Editorial(2, "Minotauro"),
            new Editorial(3, "Plaza & Janés")
        };


        var libros = new List<Libro>()
        {
            // Libro 1
            new Libro(
                1,                         
                generos[0], 1,             // Genero 1: Ciencia Ficción
                editoriales[0], 1,         // Editorial 1: Edición Nova
                "Dune",                    // Titulo (Puedes ajustarlo, no sale en el log)
                "Tapa Blanda",                  // TipoLibro
                "Frank Herbert",           // Autor
                3,                         // CalificacionMedia = 3
                DateTime.Now,              // FechaSubasta
                new DateTime(1965, 8, 1),  // FechaLanzamiento
                20.0m,                     // PrecioCompra
                0m,                        // PrecioPuja
                15.0m,                     // PrecioReposicion
                50,                        // Stock
                new List<CompraItem>(),    
                new List<ResenaItem>(),    
                new List<SubastaItem>(),   
                new List<ReposicionItem>() 
            ),
            
            // Libro 2
            new Libro(
                2,                         
                generos[1], 2,             // Genero 2: Fantasía Épica
                editoriales[1], 2,         // Editorial 2: Minotauro
                "El Señor de los Anillos", // Titulo
                "Edición Tapa Dura",                  // TipoLibro
                "J.R.R. Tolkien",          // Autor
                5,                         // CalificacionMedia = 5
                new DateTime(2026,1,1),    // FechaSubasta 
                new DateTime(1654, 7, 29), // FechaLanzamiento (Pusiste el año 1654 en el DTO)
                25.0m,                     
                0m,                        
                20.0m,                     
                30,                        
                new List<CompraItem>(),    
                new List<ResenaItem>(),    
                new List<SubastaItem>(),   
                new List<ReposicionItem>() 
            ),

            // Libro 3
            new Libro(
                3,                         
                generos[2], 3,             // Genero 3: Terror Psicológico
                editoriales[2], 3,         // Editorial 3: Plaza & Janés
                "Los Pilares de la Tierra",// Titulo
                "Edición de Bolsillo",                  // TipoLibro
                "Ken Follet",              // Autor
                5,                         // CalificacionMedia = 5
                DateTime.Now,              // FechaSubasta
                new DateTime(1989, 9, 1),  // FechaLanzamiento
                30.0m,                     
                0m,                        
                25.0m,                     
                40,                        
                new List<CompraItem>(),    
                new List<ResenaItem>(),    
                new List<SubastaItem>(),   
                new List<ReposicionItem>() 
            )
        }; 

       
        // Guardamos todo en la base de datos simulada 
        _context.AddRange(generos);
        _context.AddRange(editoriales);
        _context.AddRange(libros);
        _context.SaveChanges();
    }



    public static IEnumerable<Object?[]> TestCasesFor_GetLibrosForResena_OK()
    {
        // 1. Definir los DTOs simulados que esperamos que devuelva la API
        var librosDTO = new List<LibroParaResenarDTO>() 
        {
            new LibroParaResenarDTO(1, "Dune", "Tapa Blanda", "Ciencia Ficción","Edición Nova", "Frank Herbert", 3,  new DateTime(1965, 8, 1), 20),
            new LibroParaResenarDTO(2, "El Señor de los Anillos", "Edición Tapa Dura", "Fantasía Épica","Minotauro", "J.R.R. Tolkien", 5, new DateTime(1654,07,29),25),
            new LibroParaResenarDTO(3, "Los Pilares de la Tierra", "Edición de Bolsillo", "Terror Psicológico", "Plaza & Janés", "Ken Follet", 5, new DateTime(1989,09,01), 30)
        };

        // 2. Agrupar los resultados esperados según los filtros aplicados
        var librosDTO_TC1 = new List<LibroParaResenarDTO>() { librosDTO[0], librosDTO[1], librosDTO[2] }
            .OrderBy(l => l.Titulo).ToList();   //Esperado al buscar sin filtros

        var librosDTO_TC2 = new List<LibroParaResenarDTO>() { librosDTO[0] }; // Esperado al buscar "Tapa Blanda"
        var librosDTO_TC3 = new List<LibroParaResenarDTO>() { librosDTO[2] }; // Esperado al buscar "Terror Psicológico"

        var librosDTO_TC4 = new List<LibroParaResenarDTO>() {};  //Esperando resultado ninguno 

        // 3. Empaquetar los parámetros. 
        // El orden debe coincidir EXACTAMENTE con los parámetros de tu método [Theory]
        // Estructura de ejemplo: { string? filtroTipoLibro, string? filtroGenero, List<LibroDTO> resultadoEsperado }
        var allTests = new List<object?[]>
        {
            new object?[] { null, null, librosDTO_TC1 },
            new object?[] { "Tapa Blanda", null, librosDTO_TC2 },
            new object?[] { null, "Terror Psicológico", librosDTO_TC3 },
            new object?[] { "Tapa Blande", "Fantasía Épica", librosDTO_TC4 }
        };

        return allTests;
    }

              
    [Theory]  // Indica que el método es una prueba parametrizada o dirigida por datos.
    [MemberData(nameof(TestCasesFor_GetLibrosForResena_OK))] //Especifica la fuente de la que [Theory] extraerá esos datos (del codigo de arriba)
    [Trait("Database", "WithoutFixture")]   //Asigna una segunda categoría técnica indicando que esta prueba no utiliza un contexto de base de datos compartido
    [Trait("LevelTesting", "Unit Testing")] //Asigna una categoría a la prueba indicando que es de nivel unitario.
    public async Task GetLibrosForResena_OK_test(string? filtroTipoLibro, string? filtroGenero, List<LibroParaResenarDTO> expectedLibros)
    {
        // Arrange (Preparación): Configuramos los objetos y dependencias que el controlador necesita para funcionar. 
        // Creamos un simulacro (Mock) del ILogger porque el controlador lo exige en su constructor, pero en una prueba no queremos generar archivos de log reales.
            var mock = new Mock<ILogger<LibroController>>();
            ILogger<LibroController> logger = mock.Object;

        // Instanciamos el controlador pasandole nuestra base de datos SQLite en memoria (_context) y el logger falso.
            var controller = new LibroController(_context, logger);


        // Act (Ejecución): Disparamos la acción real que queremos evaluar.
        // Llamamos al método del controlador pasándole los filtros dinámicos que inyectó [MemberData] en esta iteración.
             var result = await controller.GetLibrosParaResenar(filtroTipoLibro, filtroGenero);


        // Assert (Verificación): Comprobamos que el resultado coincide estrictamente con lo que esperamos.

        // 1. Validamos que el método devolvió un HTTP 200 OK (si es otro es que esta mal)
            var okResult = Assert.IsType<OkObjectResult>(result);

        // 2. Desempaquetamos el contenido de la respuesta HTTP (okResult.Value) asegurando que el tipo de dato es exactamente la lista de DTOs correcta.
            var librosDTOsActual = Assert.IsType<List<LibroParaResenarDTO>>(okResult.Value);
        
        // 3. Comparamos los valores de la lista devuelta por el controlador frente a la lista esperada (expectedLibros) que definiste arriba en tus casos de prueba.
            Assert.Equal(expectedLibros, librosDTOsActual);
    }

    //Como en el codigo de GetLibrosForResena no tengo ningun BadaRequest no hace falta que 
    // haga el otro metodo para probarlos
}