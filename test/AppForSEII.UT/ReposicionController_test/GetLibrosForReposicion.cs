using AppForSEII.API.Controllers;
using AppForSEII.API.Models;
using AppForSEII.API.DTOs.LibroDTOs; 
using AppForSEII.API.DTOs.ReposicionDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace AppForSEII.UT.ReposicionController_test
{
    public class GetLibrosForReposicion_test : AppForSEII4SqliteUT  
    {
        public GetLibrosForReposicion_test()
        {
            // ARRANGE: Preparamos la base de datos de prueba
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
                // Libro 1 (Tapa Blanda / Ciencia Ficción)
                new Libro(
                    1, 
                    generos[0], 1, 
                    editoriales[0], 1, 
                    "Dune", 
                    "Tapa Blanda", 
                    "Frank Herbert", 
                    3, 
                    DateTime.Now, 
                    new DateTime(1965, 8, 1), 
                    20.0m, 
                    0m, 
                    15.0m, 
                    0, 
                    new List<CompraItem>(), 
                    new List<ResenaItem>(), 
                    new List<SubastaItem>(), 
                    new List<ReposicionItem>()
                ),
                
                // Libro 2 (Tapa Dura / Fantasía Épica)
                new Libro(
                    2, 
                    generos[1], 2, 
                    editoriales[1], 2, 
                    "El Señor de los Anillos", 
                    "Edición Tapa Dura", 
                    "J.R.R. Tolkien", 
                    5, 
                    new DateTime(2026,1,1), 
                    new DateTime(1654, 7, 29), 
                    25.0m, 
                    0m, 
                    20.0m, 
                    0, 
                    new List<CompraItem>(), 
                    new List<ResenaItem>(), 
                    new List<SubastaItem>(),
                    new List<ReposicionItem>()
                ),

                // Libro 3 (Bolsillo / Terror Psicológico)
                new Libro(
                    3, 
                    generos[2], 3, 
                    editoriales[2], 3, 
                    "Los Pilares de la Tierra", 
                    "Edición de Bolsillo", 
                    "Ken Follet", 
                    5, 
                    DateTime.Now, 
                    new DateTime(1989, 9, 1), 
                    30.0m, 
                    0m, 
                    25.0m, 
                    0, 
                    new List<CompraItem>(), 
                    new List<ResenaItem>(), 
                    new List<SubastaItem>(),
                    new List<ReposicionItem>()
                )
            }; 

            _context.AddRange(generos);
            _context.AddRange(editoriales);
            _context.AddRange(libros);
            _context.SaveChanges();
        }
        public static IEnumerable<Object?[]> TestCasesFor_GetLibrosForReposicion_OK()
        {
            // 1. Definir los DTOs simulados que esperamos que devuelva la API
            var librosDTO = new List<LibroParaReponerDTO>() 
            {
                new LibroParaReponerDTO(1, "Dune", "Frank Herbert",new DateTime(1965, 8, 1),"Ciencia Ficción", 15),
                new LibroParaReponerDTO(2, "El Señor de los Anillos", "J.R.R. Tolkien",  new DateTime(1654, 7, 29), "Fantasía Épica", 20),
                new LibroParaReponerDTO(3, "Los Pilares de la Tierra", "Ken Follet", new DateTime(1989, 9, 1), "Terror Psicológico", 25)
            };

            // 2. Agrupamos los resultados esperados según los filtros
            var librosDTO_TC1 = new List<LibroParaReponerDTO>() { librosDTO[0], librosDTO[1], librosDTO[2] }.OrderBy(l => l.Titulo).ToList(); 
            var librosDTO_TC2 = new List<LibroParaReponerDTO>() { librosDTO[0] }; // Esperado al buscar "Tapa Blanda"
            var librosDTO_TC3 = new List<LibroParaReponerDTO>() { librosDTO[2] }; // Esperado al buscar "Terror Psicológico"
            var librosDTO_TC4 = new List<LibroParaReponerDTO>() {};  // Esperado al buscar algo que no existe
            
            //3.Empaquetasmos parametros
            //Tiene que ser iguakl el orden
            var allTests = new List<object?[]>
            {
                new object?[] { null, null, librosDTO_TC1 }, // Sin filtros, devuelve todo
                new object?[] { "Frank Herbert", null, librosDTO_TC2 }, // Solo por Autor
                new object?[] { null, "Terror Psicológico", librosDTO_TC3 }, // Solo por Género
                new object?[] { "Ken Follet", "Ciencia Ficción", librosDTO_TC4 } // Filtro cruzado sin coincidencias (Ken Follet no escribió Ciencia Ficción)
            };

            return allTests;
        }
        // EJECUCIÓN DE LAS PRUEBAS
        [Theory]
        [MemberData(nameof(TestCasesFor_GetLibrosForReposicion_OK))]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetLibrosForReposicion_OK_test(string? filtroAutor, string? filtroGenero, List<LibroParaReponerDTO> expectedLibros)
        {
            // ARRANGE
            var mock = new Mock<ILogger<LibroController>>();
            ILogger<LibroController> logger = mock.Object;
            var controller = new LibroController(_context, logger);

            // ACT: Pasamos el filtroAutor en lugar de filtroTipoLibro
            var result = await controller.GetLibrosParaReponer(filtroGenero, filtroAutor);

            // ASSERT
            var okResult = Assert.IsType<OkObjectResult>(result);
            var librosDTOsActual = Assert.IsType<List<LibroParaReponerDTO>>(okResult.Value);
            Assert.Equal(expectedLibros, librosDTOsActual);
        }
    }
}