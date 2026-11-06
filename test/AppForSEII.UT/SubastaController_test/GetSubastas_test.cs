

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
        [Fact]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetSubasta_NotFound_test()
        {
            // Arrange
            var mock = new Mock<ILogger<SubastaController>>();
            ILogger<SubastaController> logger = mock.Object;

            var controller = new SubastaController(_context, logger);

            // Act
            var result = await controller.GetSubastas(0);

            // Assert
            // Comprobamos que el tipo de respuesta es NotFoundResult
            Assert.IsType<NotFoundResult>(result);
        }


        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task GetSubasta_Found_test()
        {
            // Arrange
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