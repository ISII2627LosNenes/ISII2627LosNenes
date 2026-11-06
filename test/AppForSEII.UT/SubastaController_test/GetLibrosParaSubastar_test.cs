using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs.LibroDTOs;
using AppForSEII.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace AppForSEII.UT.SubastaController_test
{
    public class GetLibrosParaSubastar_test : AppForSEII4SqliteUT
    {
        public GetLibrosParaSubastar_test()
        {
            var generos = new List<Genero>()
            {
                new Genero { Id = 1, Nombre = "Ciencia Ficción" },
                new Genero { Id = 2, Nombre = "Fantasía" }
            };

            var editoriales = new List<Editorial>()
            {
                new Editorial { Id = 1, Nombre = "Minotauro" },
                new Editorial { Id = 2, Nombre = "Nova" }
            };

            var libros = new List<Libro>()
            {
                new Libro(
                    1, generos[0], 1, editoriales[0], 1,
                    "Dune", "Tapa Blanda", "Frank Herbert", 5,
                    DateTime.Now.AddDays(10), new DateTime(1965, 8, 1),
                    19.99m, 10.0m, 12.0m, 10,
                    new List<CompraItem>(), new List<ResenaItem>(), new List<SubastaItem>(), new List<ReposicionItem>()
                ),
                new Libro(
                    2, generos[1], 2, editoriales[1], 2,
                    "El Imperio Final", "Tapa Dura", "Brandon Sanderson", 5,
                    DateTime.Now.AddDays(15), new DateTime(2006, 7, 17),
                    22.0m, 15.0m, 14.0m, 5,
                    new List<CompraItem>(), new List<ResenaItem>(), new List<SubastaItem>(), new List<ReposicionItem>()
                ),
                // Stock = 0 (No debe ser devuelto en las consultas)
                new Libro(
                    3, generos[0], 1, editoriales[0], 1,
                    "Fundación", "Bolsillo", "Isaac Asimov", 5,
                    DateTime.Now.AddDays(20), new DateTime(1951, 5, 1),
                    15.0m, 12.0m, 10.0m, 0,
                    new List<CompraItem>(), new List<ResenaItem>(), new List<SubastaItem>(), new List<ReposicionItem>()
                )
            };

            _context.AddRange(generos);
            _context.AddRange(editoriales);
            _context.AddRange(libros);
            _context.SaveChanges();
        }

        public static IEnumerable<object?[]> TestCasesFor_GetLibrosParaSubastar_OK()
        {
            // 1. Definir los DTOs simulados que coinciden con los del constructor (Stock > 0)
            var libroDTOs = new List<LibroParaSubastarDTO>()
            {
                new LibroParaSubastarDTO(1, "Dune", "Tapa Blanda", "Minotauro", "Frank Herbert"),
                new LibroParaSubastarDTO(2, "El Imperio Final", "Tapa Dura", "Nova", "Brandon Sanderson")
            };

            // 2. Agrupar resultados según filtros aplicados
            // Caso 1: Sin filtros (ordenados por Titulo)
            var libroDTOsTC1 = new List<LibroParaSubastarDTO>() { libroDTOs[0], libroDTOs[1] }
                .OrderBy(l => l.Titulo).ToList();

            // Caso 2: Filtrando por título ("Imperio")
            var libroDTOsTC2 = new List<LibroParaSubastarDTO>() { libroDTOs[1] };

            // Caso 3: Filtrando por editorial ("Minotauro")
            var libroDTOsTC3 = new List<LibroParaSubastarDTO>() { libroDTOs[0] };

            // Caso 4: Filtro sin coincidencias
            var libroDTOsTC4 = new List<LibroParaSubastarDTO>();

            // 3. Casos: { filtroTitulo, filtroEditorial, resultadoEsperado }
            var allTests = new List<object?[]>
            {
                new object?[] { null, null, libroDTOsTC1 },
                new object?[] { "Imperio", null, libroDTOsTC2 },
                new object?[] { null, "Minotauro", libroDTOsTC3 },
                new object?[] { "Inexistente", "Nova", libroDTOsTC4 }
            };

            return allTests;
        }

        [Theory]
        [MemberData(nameof(TestCasesFor_GetLibrosParaSubastar_OK))]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetLibrosParaSubastar_OK_test(
            string? filtroTitulo, 
            string? filtroEditorial, 
            IList<LibroParaSubastarDTO> expectedLibros)
        {
            // Arrange
            var mock = new Mock<ILogger<LibroController>>();
            ILogger<LibroController> logger = mock.Object;
            var controller = new LibroController(_context, logger);

            // Act
            var result = await controller.GetLibrosParaSubastar(filtroTitulo, filtroEditorial);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var libroDTOsActual = Assert.IsType<List<LibroParaSubastarDTO>>(okResult.Value);
            Assert.Equal(expectedLibros, libroDTOsActual);
        }
    }
}