using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs.ResenaDTO;

namespace AppForSEII.UT.ResenaController_test;

public class GetDetailsForResenas_test : AppForSEII4SqliteUT
{
    public GetDetailsForResenas_test()
    {
        var generos = new List<Genero>()
        {
            new Genero(1, "Ciencia Ficción"),
        };

        var editoriales = new List<Editorial>()
        {
            new Editorial(1, "Minotauro"),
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

        // 1. Creamos un usuario ficticio para la reseña
        var usuario = new ApplicationUser 
        { 
            Id = "1", 
            UserName = "peter@uclm.es", 
            Email = "peter@uclm.es" 
        };

        // 2. Completamos la Resena principal
        var resena = new Resena(
            new DateTime(2026,2,2), 
            "Obra maestra", 
            new List<ResenaItem>(), 
            usuario, 
            "Peter", 
            "Jackson", 
            "peter@uclm.es", 
            "611223344"
        );
        resena.Id = 1; 

        // 3. Completamos el ResenaItem y corregimos el nombre de la variable
        var resenaItem = new ResenaItem(
            5, 
            "Dune me ha gustado mucho", 
            libros[0].Id, 
            libros[0], 
            resena, 
            resena.Id
        );

        // 4. Vinculamos el item a las listas correspondientes para que las consultas con .Include() funcionen
        resena.ResenaItems.Add(resenaItem);
        libros[0].ResenaItems.Add(resenaItem);

        // 5. Guardamos todo en la base de datos simulada (SQLite in-memory)
        _context.AddRange(generos);
        _context.AddRange(editoriales);
        _context.AddRange(libros);
        _context.Add(usuario);
        _context.Add(resena);
        _context.SaveChanges();   
    }

    //Como voy a implmentar métodos no parametrizafos [FACT] no hace falta crear el método que deveulve alltest que si tengo en el select


    [Fact]
    [Trait("Database", "WithoutFixture")]
    [Trait("LevelTesting", "Unit Testing")]
    public async Task GetDetailsForResenas_NotFound_test()
    {
        //Arrange
        var mock = new Mock<ILogger<ResenaController>>();
        ILogger<ResenaController> logger = mock.Object;

        var controller = new ResenaController(_context, logger);
        //Act. lo unico que tiene de diferente es que llamo a la funcion con 0 y como no existe
        //da null y NotFound 
        var result = await controller.GetDetailsForResenas(99);

        //Assert: comprobamos que en el result sea NotFound
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    [Trait("LevelTesting", "Unit Testing")]      //Asigna una categoría a la prueba indicando que es de nivel unitario.
    [Trait("Database", "WithoutFixture")]        //Asigna una segunda categoría técnica indicando que esta prueba no utiliza un contexto de base de datos compartido
    public async Task GetDetailsForResenas_Found_test()
    {
        //Arrange: Configuramos los objetos y dependencias que el controlador necesita para funcionar. 
        //En nuestro caso tenemos que configurar la reseña esperada cuando ejecute (ACT) (sobre el libro que tengo en el constructor)
        //Estas lineas son intocables
         var mock = new Mock<ILogger<ResenaController>>();
        ILogger<ResenaController> logger = mock.Object;

        var controller = new ResenaController(_context, logger);

        //Creo la reseña esperada
        var expectedResena = new ResenaDetailDTO(
            new List<ResenaItemDTO>(),
            "Peter",
            "Jackson",
            "peter@uclm.es",
            "611223344",
            "Obra maestra",
            1,
            new DateTime(2026, 2, 2)
        );

        //Añado los items de la reseña (es igual a la que tengo en el constructor)
        expectedResena.ResenaItems.Add(new ResenaItemDTO(
            1, 
            "Dune",
            "Tapa Blanda",
            "Minotauro",
            5,
            "Dune me ha gustado mucho",
            20.0m
        ));
        

        //Act: ejecutamos el Details con la variable controller (que es de tipo ResenaController, asi que tiene los dos métodos Details y Post)
        var result = await controller.GetDetailsForResenas(1);
        
        
        //Assert
        //Validamos que haya sacado un HTTP 200
        var okResult = Assert.IsType<OkObjectResult>(result);

         //Desempaquetamos el contenido de la respuesta HTTP (okResult.Value) asegurando que el tipo de dato es exactamente un ResenaDetailDTO.
        var resenaDTOActural = Assert.IsType<ResenaDetailDTO>(okResult.Value);

        // Comparamos los valores de la lista devuelta por el controlador frente a la lista esperada (expectedResena) 
        Assert.Equal(expectedResena, resenaDTOActural);
    }
}