using AppForSEII.API.DTOs.ResenaDTO;

namespace AppForSEII.API.Controllers
{
[   Route("api/[controller]")]
    [ApiController]
    public class ResenaController : ControllerBase
    {
            private readonly ApplicationDbContext _context;
            private readonly ILogger<ResenaController> _logger;

            public ResenaController(ApplicationDbContext context, ILogger<ResenaController> logger)
            {   
                _context = context;
                _logger = logger;
            }
  
            [HttpGet] 
            [Route("[action]")]
            [ProducesResponseType(typeof(ResenaDetailDTO), (int)HttpStatusCode.OK)]  //devuelvo un 200 y un objeto ResenaDetailDTO que contiene los datos de la reseña y los libros que el usuario reseñó
            [ProducesResponseType((int)HttpStatusCode.NotFound)]  //si no lo encuentro 404
            public async Task<ActionResult> GetDetailsForResenas(int id)
            {
                var resena = await _context.Resena  // accedo a la tabla Resena de la base de datos
                  .Where(r => r.Id == id)  //creo el atributo r y pongo los que el id coincidan
                    .Include(r => r.ResenaItems) //hago join con la tabla ResenaItems para tener los libros que el usuario reseñó
                      .ThenInclude(ri => ri.Libro) //hago join con la tabla Libro para tener los datos del libro
                        .ThenInclude(l => l.Editorial) //hago join con la tabla Editorial para tener el nombre de la editorial
                   .Select(r => new ResenaDetailDTO(      //construye un objeto ResenaDetailDTO con los datos de la reseña y los libros que el usuario reseñó
                        r.ResenaItems.Select(ri => new ResenaItemDTO(  //libros que reseño el usuario
                            ri.Libro.Id,
                            ri.Libro.Titulo,
                            ri.Libro.TipoLibro,
                            ri.Libro.Editorial.Nombre,
                            ri.Calificacion,
                            ri.Descripcion,
                            ri.Libro.PrecioCompra                         
                        )).ToList<ResenaItemDTO>() // El resultado de este sub-select lo convertimos obligatoriamente en una Lista (IList)
                        ,r.NombreCliente,r.ApellidoCliente,r.DireccionCliente,r.TelefonoCliente,r.Titulo,r.Id,r.Fecharesena)) //atributos de ResenaDetailDTO
                        .FirstOrDefaultAsync(); //devuelvo el primer elemento que encuentre o null si no encuentra nada

                if (resena == null){  //si no encuentro la reseña devuelvo 404 y un mensaje de error en el log
                  _logger.LogError($"No se encontró la reseña con id {id}");
                  return NotFound();  
                }

                return Ok(resena);  //devuelvo 200 y la reseña encontrada
                   
            }

            [HttpPost] // Define que este método responde a peticiones HTTP POST
            [Route("[action]")]
            // [Authorize(Roles = "Customer")]
            [ProducesResponseType(typeof(ResenaDetailDTO), (int)HttpStatusCode.Created)] // Si tiene éxito, devuelve un 201 y el DTO
            [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)] // Si el usuario comete un error, devuelve un 400
            [ProducesResponseType(typeof(string), (int)HttpStatusCode.Conflict)] //Si la base de datos falla, devuelve un 409
            public async Task<ActionResult> CreateResena(ResenaForCreateDTO resenaForCreate) //recibe la reseña en forma de DTO (que le llega de la API o de la web)
            {
              // 1. Validaciones del uso 
              
              if (!resenaForCreate.Titulo.StartsWith("Reseña:"))
              {
                 ModelState.AddModelError("ResenaItems", "¡Error! El título de la reseña debe empezar por Reseña:");
              }

              // No tengo libros en el DTO de entrada (no se ha seleccionado nada en la API o en la WEB)
              if(resenaForCreate.ResenaItems.Count == 0)
              {
                 ModelState.AddModelError("ResenaItems", "Error! debes incluir al menos un libro para reseñar"); // registro el problema
              }

              //Compruebo que el usuario exista en la base de datos, si no existe devuelvo un error 400 y un mensaje de error en el log
              var user = _context.ApplicationUsers.FirstOrDefault(au => au.UserName == resenaForCreate.DireccionUsuario); //busco el usuario
              
              if (user == null)  //compruebo qu este registrado
                ModelState.AddModelError("RentalApplicationUser", "Error! No se encuentra la dirección en la base de datos");
              
              // Si alguna validación anterior falló, corta la ejecución y devuelve los errores al cliente (TODOS LOS QUE ENCONTRE)
              if (ModelState.ErrorCount > 0)
                return BadRequest(new ValidationProblemDetails(ModelState));  

              var idLibros = resenaForCreate.ResenaItems.Select(ri => ri.LibroId).ToList(); //obtengo los ids de los libros que el usuario quiere reseñar

              var libros = await _context.Libro.Where(l => idLibros.Contains(l.Id)).ToListAsync(); //busco los libros en la base de datos y los guardo en una lista
              
              // Creo el objeto Reseña que es el que se guardara en la BD 
              Resena resena = new Resena(  
                DateTime.Now,   //como pone que tiene que tener una fecha, pongo la fecha a la hora de crearse
                resenaForCreate.Titulo,
                new List<ResenaItem>(),
                user,
                resenaForCreate.NombreUsuario,
                resenaForCreate.ApellidoUsuario,
                resenaForCreate.DireccionUsuario,
                resenaForCreate.TelefonoUsuario   
                );


                // 4. CREACIÓN DE LOS ÍTEMS (RESEÑAS INDIVIDUALES)
                //recorre cada pelicula solicitada para reseñar. (por cada pelicula solicitada, verifica si lo tengno en la BD, si no esta error)
                foreach (var item in resenaForCreate.ResenaItems)
                {
                  // Busca si el libro solicitado en el DTO realmente se descargó de la base de datos 
                  Libro? libro = libros.FirstOrDefault(m=> m.Id == item.LibroId);
                  
                  if (libro == null)
                  {
                    ModelState.AddModelError("ResenaITems", $"Error! Id del libro '{item.LibroId}' no es válido...");
                  }
                  else
                  {
                      // Si el libro es válido, crea la entidad intermedia 'ResenaItem' vinculando las calificaciones y descripciones a la Reseña principal.
                      resena.ResenaItems.Add(new ResenaItem(item.Calificacion, item.Descripcion, libro.Id, libro, resena, resena.Id));
                      libro.CalificacionMedia = (int)(item.Calificacion + libro.CalificacionMedia)/2; 
                  }
                }

                if(ModelState.ErrorCount > 0)
                {
                  return BadRequest(new ValidationProblemDetails(ModelState));
                }

                //INSERCIÓN EN LA BASE DE DATOS

                // Añade la reseña a la variable vontext que conceta con la BD 
                 _context.Add(resena);

                try {
                await _context.SaveChangesAsync();  //aqui es cuando insertamos en BDA
                }
                catch (Exception ex) {
                    _logger.LogError(ex.Message);
                    ModelState.AddModelError("Resena", $"Error al guardar la reseña en la base de datos. Inténtelo más tarde.");
                    return Conflict("Error" + ex.Message);

                }


                // FORMATEO DE LA RESPUESTA
                // Crea el DTO de salida empaquetando los datos finales, usando el nuevo 'resena.Id' que SQL Server acaba de autogenerar.
                var ResenaDetail = new ResenaDetailDTO(resenaForCreate.ResenaItems,
                resena.NombreCliente,resena.ApellidoCliente, resena.DireccionCliente,
                resena.TelefonoCliente, resena.Titulo, resena.Id, resena.Fecharesena);


                // Devuelve un código HTTP 201 (Created), incluyendo el DTO con los datos y la cabecera 'Location' apuntando al método GET.
                return CreatedAtAction("GetDetailsForResenas", new { id = resena.Id }, ResenaDetail);
                //El string es el nombre de la función del details
            }
      
    }
}
