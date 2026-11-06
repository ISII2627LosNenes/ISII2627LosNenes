using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs.ReposicionDTOs;
using AppForSEII.API.Models;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
namespace AppForSEII.UT.ReposicionController_test
{
    public class GetDetailsForReposicion_test : AppForSEII4SqliteUT
    {   
        private readonly DateTime fecha = new DateTime(2026, 11, 4); //Necesito crear este atributo para poder comparar verdaderamente los dos tickets
                                                                    //Si solo pongo datetime.now, como se hace en miliseguddndos diferentes da error
        public GetDetailsForReposicion_test()
        {
            //Creamos una base de datos de mentira para probar que funcione
            var admin = new ApplicationUser("1", "Elena", "Navarro Martínez", "elena@uclm.es")
            {
                PhoneNumber = "967599200"
            };
            var generos = new List<Genero>()
            {
                new Genero(1, "Ciencia Ficción"),
                new Genero(2, "Fantasía"),
            };

            var editoriales = new List<Editorial>()
            {
                new Editorial(1, "Minotauro"),
                new Editorial(2, "Edición Nova"),
            };
            var metodosPago = new List<MetodoPago>()
            {
                new Visa("1234567890123456", "12/25"),
                new GooglePay("elena@uclm.es"),
            };
            var libros = new List<Libro>()
            {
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
                )
            };
            //Creamos una reposicion con los atributos que hemos creado
            var reposicion = new Reposicion(
                1, "Reposicion test", "Elena", "Navarro", "Martínez", "967599200", 
                metodosPago[0], fecha, 150.0m, "Comentario", admin, new List<ReposicionItem>()
            );

            reposicion.ReposicionItems.Add(new ReposicionItem(reposicion, 1, libros[0]));

            //Guardamos las cosas en la bases de datos de mentira para hacer las pruebas
            _context.Users.Add(admin);
            _context.Genero.AddRange(generos);
            _context.Editorial.AddRange(editoriales);
            _context.MetodoPago.AddRange(metodosPago);
            _context.Libro.AddRange(libros);
            _context.Reposicion.Add(reposicion);

            _context.SaveChanges();

        }

        [Fact]
        [Trait("Database", "WithoutFixture")] //Es una base de datos de mentira, cada test es aisaldo
        [Trait("LevelTesting","Unit Testing")] //Se hace el test unitario
        public async Task GetDetailsForReposicion_Found_test()
        {
            //Preparacion o arrange
            //El controlador pide un logger, pero usamos mock que no hace nada, solo es para que compile
            var mock = new Mock<ILogger<ReposicionController>>();
            ILogger<ReposicionController> logger = mock.Object;
            //Creamos el controlador con la base de datos de mentira y el logger de mentira
            var controller = new ReposicionController(_context, logger);

            //creamos una reposicion de mentira que queremos que nos devuelva 
            var reposicionesperada = new ReposicionDetailDTO(
            
                1, "Reposicion test", "Elena", "Navarro", "Martínez", "967599200", 
                "Dune", "Frank Herbert", 1, "Visa", fecha, 150.0m, 
                new List<ReposicionItemDTO>()
            );

            reposicionesperada.ReposicionItems.Add(new ReposicionItemDTO(1, "Dune", "Frank Herbert", 1, 15.0m));
            //Act
            //Llamamos al metodo con id 1 que sabemos que existe
            var resultado = await controller.GetDetailsForReposicion(1); 

            //Verificacion
            var resultadobien = Assert.IsType<OkObjectResult>(resultado); //Comprobamos que devuelva un OK 200
            var reposicionActual = Assert.IsType<ReposicionDetailDTO>(resultadobien.Value) ; //Comprobamos que el valor devuelto sea del tipo ReposicionDetailDTO
            Assert.Equal(reposicionesperada, reposicionActual); //Comprobamos que el valor devuelto sea igual al que esperabamos
        }
        [Fact]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetDetailsForReposicion_NotFound_test()
        {
            //Arrange
            var mock = new Mock<ILogger<ReposicionController>>();
            ILogger<ReposicionController> logger = mock.Object;

            var controller = new ReposicionController(_context, logger);
            //Act. lo unico que tiene de diferente es que llamo a la funcion con 0 y como no existe
            //da null y NotFound 
            var result = await controller.GetDetailsForReposicion(99);

            //Assert: comprobamos que en el result sea NotFound
            Assert.IsType<NotFoundResult>(result);
    }
    }
}