using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs.LibroDTOs;
using AppForSEII.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace AppForSEII.UT.SubastaController_test
{
    public class GetLibrosParaSubastar_test : AppForSEII4SqliteUT
    {
        /*
            En el constructor añado las instancias que voy a usar/voy a tener en la base de datos de prueba

            Añado todo lo necesario para poder hacer la prueba en este caso como necesito los libros (por lo tanto tambien generos y editoriales)
            Solo creo estas instancias y no es necesario crear ninguna más
            Los libros luego seran utilizados para la salida (dependiendo si nos pasan genero y/o tipoLibro) y compararlos con los DTOs que les pasemos



        */
        public GetLibrosParaSubastar_test()
        {
            var generos = new List<Genero>() {
                new Genero { Nombre = "Ciencia Ficción" },
                new Genero { Nombre = "Fantasía" }
            };

            var editoriales = new List<Editorial>() {
                new Editorial { Nombre = "Minotauro" },
                new Editorial { Nombre = "Nova" }
            };

            var libros = new List<Libro>() {
                new Libro { Titulo = "Dune", TipoLibro = "Tapa Blanda", Autor = "Frank Herbert", Stock = 10, PrecioPuja = 10.0m, Genero = generos[0], Editorial = editoriales[0] },
                new Libro { Titulo = "El Imperio Final", TipoLibro = "Tapa Dura", Autor = "Brandon Sanderson", Stock = 5, PrecioPuja = 15.0m, Genero = generos[1], Editorial = editoriales[1] },
                
                // Este libro tiene Stock = 0, por lo que no debe devolverse al consultar
                new Libro { Titulo = "Fundación", TipoLibro = "Bolsillo", Autor = "Isaac Asimov", Stock = 0, PrecioPuja = 12.0m, Genero = generos[0], Editorial = editoriales[0] }
            };

            _context.AddRange(generos);
            _context.AddRange(editoriales);
            _context.AddRange(libros);
            _context.SaveChanges();
        }
        public static IEnumerable<object?[]> TestCasesFor_GetLibrosParaSubastar_OK()
        {
            // 1. Definir los DTOs simulados que coinciden exactamente con los del constructor (Stock > 0)
            // Orden de campos según mi select: (Id, Titulo, TipoLibro, Editorial.Nombre, Autor)
            var libroDTOs = new List<LibroParaSubastarDTO>() {
                new LibroParaSubastarDTO(1, "Dune", "Tapa Blanda", "Minotauro", "Frank Herbert"),
                new LibroParaSubastarDTO(2, "El Imperio Final", "Tapa Dura", "Nova", "Brandon Sanderson")
                // El libro 3 ("Fundación") tiene Stock = 0 en el constructor, así que nunca debe devolverse
            };

            // 2. Agrupar los resultados esperados según los filtros aplicados
            // Caso 1: Sin filtros (devuelve los libros con Stock > 0 ordenados por Titulo)
            var libroDTOsTC1 = new List<LibroParaSubastarDTO>() { libroDTOs[0], libroDTOs[1] }
                    .OrderBy(l => l.Titulo).ToList();

            // Caso 2: Filtrando por título ("Imperio")
            var libroDTOsTC2 = new List<LibroParaSubastarDTO>() { libroDTOs[1] };

            // Caso 3: Filtrando por editorial ("Minotauro")
            var libroDTOsTC3 = new List<LibroParaSubastarDTO>() { libroDTOs[0] };

            // Caso 4: Filtro que no coincide con ningún libro disponible
            var libroDTOsTC4 = new List<LibroParaSubastarDTO>() { };

            // 3. Empaquetar los parámetros: { filtroTitulo, filtroEditorial, resultadoEsperado }
            var allTests = new List<object?[]>
            {
                new object?[] { null, null, libroDTOsTC1 },
                new object?[] { "Imperio", null, libroDTOsTC2 },
                new object?[] { null, "Minotauro", libroDTOsTC3 },
                new object?[] { "Inexistente", "Nova", libroDTOsTC4 }
            };

            return allTests;
        }

        [Theory]  // Indica que el método es una prueba parametrizada o dirigida por datos.
        [MemberData(nameof(TestCasesFor_GetLibrosParaSubastar_OK))]//Especifica la fuente de la que [Theory] extraerá esos datos (del codigo de arriba)
        [Trait("Database", "WithoutFixture")]  //Asigna una segunda categoría técnica indicando que esta prueba no utiliza un contexto de base de datos compartido
        [Trait("LevelTesting", "Unit Testing")]  //Asigna una categoría a la prueba indicando que es de nivel unitario.

        public async Task GetLibrosParaSubastar_OK_test(string? filtroTitulo, string? filtroEditorial,
            IList<LibroParaSubastarDTO> expectedLibros)
        {
            // Arrange (Preparación): Configuramos los objetos y dependencias que el controlador necesita para funcionar. 
            // Creamos un simulacro (Mock) del ILogger porque el controlador lo exige en su constructor, pero en una prueba no queremos generar archivos de log reales.
            var mock = new Mock<ILogger<LibroController>>();
            ILogger<LibroController> logger = mock.Object;

            // Instanciamos el controlador pasandole nuestra base de datos SQLite en memoria (_context) y el logger falso.

            var controller = new LibroController(_context, logger);

            // Act (Ejecución): Disparamos la acción real que queremos evaluar.
            // Llamamos al método del controlador pasándole los filtros dinámicos que inyectó [MemberData] en esta iteración.
            var result = await controller.GetLibrosParaSubastar(filtroTitulo, filtroEditorial);

            // Assert (Verificación): Comprobamos que el resultado coincide estrictamente con lo que esperamos.

            // 1. Validamos que el método devolvió un HTTP 200 OK (si es otro es que esta mal)
            var okResult = Assert.IsType<OkObjectResult>(result);

            // 2. Desempaquetamos el contenido de la respuesta HTTP (okResult.Value) asegurando que el tipo de dato es exactamente la lista de DTOs correcta.
            var libroDTOsActual = Assert.IsType<List<LibroParaSubastarDTO>>(okResult.Value);

            // 3. Comparamos los valores de la lista devuelta por el controlador frente a la lista esperada (expectedLibros) que definiste arriba en tus casos de prueba.
            Assert.Equal(expectedLibros, libroDTOsActual);
        }
        //Como en el codigo de GetLibrosForSubasta no tengo ningun BadaRequest no hace falta que 
        // haga el otro metodo para probarlos
    }
}