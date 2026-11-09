using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs.ResenaDTO;
using AppForSEII.API.DTOs.LibroDTOs;

namespace AppForSEII.UT.ResenaController_test;

public class CreateResena_test : AppForSEII4SqliteUT
{
    
    public CreateResena_test()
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

    public static IEnumerable<object[]> TestCasesFor_CreateResena()
    {
        //Saco las resenas que deberian de dar error
        var resenaNoItem = new ResenaForCreateDTO(
        new List<ResenaItemDTO>(),"Peter", "Jackson", "peter@uclm.es", "611223344", "Reseña: Titolo");

        var resenaNoUser = new ResenaForCreateDTO(
            new List<ResenaItemDTO>() { 
                new ResenaItemDTO(1, "Dune", "Tapa Blanda", "Edición Nova", 5, "Buen libro", 20.0m) 
            }, 
            "Peter", "Jackson", null, "611223344", "Reseña: Titulo"
        );

        var resenaUserNoRegistrado = new ResenaForCreateDTO(
            new List<ResenaItemDTO>() { 
                new ResenaItemDTO(1, "Dune", "Tapa Blanda", "Edición Nova", 5, "Buen libro", 20.0m) 
            }, 
            "Miguel", "Fernandez", "miguel@uclm.es", "611223344", "Reseña: Titulo"
        );

        var resenaLibroNoEncontrado = new ResenaForCreateDTO(
            new List<ResenaItemDTO>(){
                new ResenaItemDTO(99,"Libro mal introducido", "Digital", "Ninguna", 5, "Buen libro", 10.0m)         
            },
        "Peter", "Jackson", "peter@uclm.es", "611223344", "Reseña: Titolo"
        );

         var resenaMalTitulo = new ResenaForCreateDTO(
            new List<ResenaItemDTO>(){
                new ResenaItemDTO(1, "Dune", "Tapa Blanda", "Edición Nova", 5, "Buen libro", 20.0m)          
            },
        "Peter", "Jackson", "peter@uclm.es", "611223344", "Titolo"
        );

        //Empaqueto los parametros para enviarlos más tarde a la funcion Theory
        var allTests = new List<object[]>
        {
            new object[]{resenaNoItem, "Error! debes incluir al menos un libro para reseñar"},
            new object[]{resenaNoUser, "Error! No se encuentra la dirección en la base de datos"},
            new object[]{resenaUserNoRegistrado, "Error! No se encuentra la dirección en la base de datos"},
            new object[]{resenaLibroNoEncontrado, "Error! Id del libro '99' no es válido..."},  
            new object[]{resenaMalTitulo, "¡Error! El título de la reseña debe empezar por Reseña:"}  
        };

        return allTests;
    }

    [Theory]  //Evaluo los caminos donde el codigo tiene que fallar (que son diversos caminos)
    [Trait("LevelTesting", "Unit Testing")]
    [Trait("Database", "WithoutFixture")]
    [MemberData(nameof(TestCasesFor_CreateResena))]  //Llama a la funcion TestCasesFor_CreateResena que recibe los parametros de los new object{}
    public async Task CreateResena_Error_test(ResenaForCreateDTO resenaDTO, string errorEsperado)
    {
        //Arrange
        var mock = new Mock<ILogger<ResenaController>>();
        ILogger<ResenaController> logger = mock.Object;

        var controller = new ResenaController(_context, logger);

        //Act
        var result = await controller.CreateResena(resenaDTO);

        //Assert
        //Por cada prueba COMPRUEBO que de un HTTP 400 (BadRequestObjectResult)
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        //El problema detallado (que lo guardo en Details con el ModelState.AddModelError)
        var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);
        
        var errorActual = problemDetails.Errors.First().Value[0];

        Assert.StartsWith(errorEsperado, errorActual);
    }


    [Fact]  //Evalui el camino de exito (un único camino) No recibe parametros ya que los configuro en el Arrange
    [Trait("LevelTesting", "Unit Testing")]
    [Trait("Database", "WithoutFixture")]
    public async Task CreateResena_Success_test()
    {
        //Arrange:  Configuramos los objetos y dependencias que el controlador necesita para funcionar. 
        var mock = new Mock<ILogger<ResenaController>>();
        ILogger<ResenaController> logger = mock.Object;

        var controller = new ResenaController(_context, logger);

        //Reseña que voy ha hacer (todos los atributos que le tengo que pasar al Post)
        var resenaDTO = new ResenaForCreateDTO( new List<ResenaItemDTO>(), "Peter",
            "Jackson", "peter@uclm.es", "611223344", "Reseña: Obra maestra"
        );

        //Reseña esperada que deberia de salir
        var expectedResena = new ResenaDetailDTO(
            new List<ResenaItemDTO>(),
            "Peter",
            "Jackson",
            "peter@uclm.es",
            "611223344",
            "Reseña: Obra maestra",
            2,                       //pongo id = 2 ya que tengo en el constructor tengo ya una resena con id 1 asi qque al crear la resena la pondra con id 2
            new DateTime(2026,2,2)
        );


        //Añado las ResenaItems en ambas
        resenaDTO.ResenaItems.Add(new ResenaItemDTO(
            1, 
            "Dune",
            "Tapa Blanda",
            "Minotauro",
            5,
            "Dune me ha gustado mucho",
            20.0m
        ));

        

        expectedResena.ResenaItems.Add(new ResenaItemDTO(
            1, 
            "Dune",
            "Tapa Blanda",
            "Minotauro",
            5,
            "Dune me ha gustado mucho",
            20.0m
        ));

        //Act: ejecuto el método del controller (que es ResenaController) el método Post
        var result = await controller.CreateResena(resenaDTO);
    
        //Assert
        //Compruebo que haya dado un mensaje 201 con la siguiente caracteristica CreatedAtActionResult
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);

        //Desemapqeuto el resultado en un tipo DTO para despues hahcer el equals y ver si son iguales
        var actualResenaDetailDTO = Assert.IsType<ResenaDetailDTO>(createdResult.Value);

        expectedResena.FechaResena = actualResenaDetailDTO.FechaResena;  //esto es para que coincidan los milimetros de la fecha

        Assert.Equal(expectedResena, actualResenaDetailDTO);
    }

}