

using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs.SubastaDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UT.SubastaController_test
{

    public class GetSubastas_test : AppForSEII4SqliteUT
    {
        public GetSubastas_test()
        {
            //creamos las dependencias necesarias para crear una subasta
            var genero = new Genero { Nombre = "Ciencia Ficción" };
            var editorial = new Editorial { Nombre = "Minotauro" };
            var visa = new Visa("4532015112830366", "12/28");

            //creamos un usuario ficticio para la subasta
            ApplicationUser user = new ApplicationUser("3", "Peter", "Jackson", "peter@uclm.es")
            {
                Name = "Peter",
                Surname = "Jackson",
                PhoneNumber = "611223344"
            };

            //CREAMOS EL LIBRO 
            var libro = new Libro
            {
                Titulo = "Dune",            
                TipoLibro = "Tapa Blanda",
                Autor = "Frank Herbert",
                CalificacionMedia = 5,
                Stock = 50,
                PrecioPuja = 10.00m,
                Genero = genero,
                Editorial = editorial
            };
            //  Preparar la Subasta y su Item (Simulando lo que guarda CreateSubasta)
            var subasta = new Subasta(
                1,
                DateTime.Now,
                20.00m,
                new List<SubastaItem>(),
                visa,
                user,
                "Puja por lote de ciencia ficción"
            );

            subasta.SubastaItems.Add(new SubastaItem(subasta, "Primera edición bien conservada", 20.00m, libro));

            //  Guardar todo en la base de datos InMemory de la prueba
            _context.ApplicationUsers.Add(user);
            _context.MetodoPago.Add(visa);
            _context.Genero.Add(genero);
            _context.Editorial.Add(editorial);
            _context.Libro.Add(libro);
            _context.Subasta.Add(subasta);
            _context.SaveChanges();
        }
//  Ahora ya tenemos una subasta en la base de datos de prueba, con un libro y un usuario ficticio, para poder hacer las pruebas unitarias

        [Fact]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetSubasta_NotFound_test()
        {
            // Arrange
            var mock = new Mock<ILogger<SubastaController>>();
            ILogger<SubastaController> logger = mock.Object;

            var controller = new SubastaController(_context, logger);

            // Act. lo hacemos con un id que no existe en la base de datos de prueba (0)
            var result = await controller.GetSubastas(0);

            // Assert
            // Comprobamos que el tipo de respuesta es NotFoundResult
            Assert.IsType<NotFoundResult>(result);
        }


        [Fact]
        [Trait("LevelTesting", "Unit Testing")] //Asigna una categoría a la prueba indicando que es de nivel unitario.
        [Trait("Database", "WithoutFixture")] //Asigna una segunda categoría técnica indicando que esta prueba no utiliza un contexto de base de datos compartido
        public async Task GetSubasta_Found_test()
        {
            // Arrange: Configuramos los objetos y dependencias que el controlador necesita para funcionar.
            // Creamos un simulacro (Mock) del ILogger porque el controlador lo exige en su constructor, pero en una prueba no queremos generar archivos de log reales.
            //Estas linas no se tocan
            var mock = new Mock<ILogger<SubastaController>>();
            ILogger<SubastaController> logger = mock.Object;
            var controller = new SubastaController(_context, logger);

            // Construimos el DTO que esperamos recibir exactamente igual que en el ejemplo del profesor
            var expectedSubasta = new SubastaDetailDTO(
                1,
                "Peter",
                "Jackson",
                "611223344",
                20.00m,
                DateTime.Now, 
                "Puja por lote de ciencia ficción",
                new List<SubastaItemDTO>()
            );
            expectedSubasta.SubastaItems.Add(
                new SubastaItemDTO("Dune", "Frank Herbert", "Minotauro", 20.00m, "Primera edición bien conservada")
            );

            // Act 
            var result = await controller.GetSubastas(1);

            // Assert
            // Comprobamos que devuelve OK y obtenemos la subasta
            var okResult = Assert.IsType<OkObjectResult>(result);
            var subastaDTOActual = Assert.IsType<SubastaDetailDTO>(okResult.Value);
            // var eq = expectedSubasta.Equals(subastaDTOActual); //para depurar, puedes poner un punto de interrupción aquí y ver qué valores tienen expectedSubasta y subastaDTOActual
            expectedSubasta.FechaSubasta = subastaDTOActual.FechaSubasta; // lo hacemos pq la fecha puede variar ligeramente al momento de crearla

            // Comprobamos que el esperado y el actual son iguales (usando el método Equals que definiste en tu DTO)
            Assert.Equal(expectedSubasta, subastaDTOActual);
        }

    }
}