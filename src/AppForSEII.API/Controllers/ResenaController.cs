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
                            ri.Descripcion
                        )).ToList<ResenaItemDTO>(), // El resultado de este sub-select lo convertimos obligatoriamente en una Lista (IList)
                        r.NombreCliente,r.ApellidoCliente,r.DireccionCliente,r.TelefonoCliente,r.Titulo,r.Id,r.Fecharesena)) //atributos de ResenaDetailDTO
                        .FirstOrDefaultAsync(); //devuelvo el primer elemento que encuentre o null si no encuentra nada

                if (resena == null){  //si no encuentro la reseña devuelvo 404 y un mensaje de error en el log
                  _logger.LogError($"No se encontró la reseña con id {id}");
                  return NotFound();  
                }

                return Ok(resena);  //devuelvo 200 y la reseña encontrada
                   
            }

            [HttpPost] // Define que este método responde a peticiones HTTP POST
            [Route("[action]")]
            [ProducesResponseType(typeof(ResenaDetailDTO), (int)HttpStatusCode.Created)] // Si tiene éxito, devuelve un 201 y el DTO
            [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)] // Si el usuario comete un error, devuelve un 400
            [ProducesResponseType(typeof(string), (int)HttpStatusCode.Conflict)] //Si la base de datos falla, devuelve un 409
            public async Task<ActionResult> CreateResena(ResenaForCreateDTO resenaForCreate)
            {
              // Verifica que en la lista al menos tengamos un libro a reseñar.
              if(resenaForCreate.ResenaItems.Count == 0)
              {
                 ModelState.AddModelError("ResenaItems", "Error! You must include at least one book to be reviewed");
              }

              //Compruebo que el usuario exista en la base de datos, si no existe devuelvo un error 400 y un mensaje de error en el log
              var user = _context.ApplicationUsers.FirstOrDefault(au => au.UserName == resenaForCreate.NombreUsuario);
              
              if (user == null)
                ModelState.AddModelError("RentalApplicationUser", "Error! UserName is not registered");
              
              // Si alguna validación anterior falló, corta la ejecución y devuelve los errores al cliente
              if (ModelState.ErrorCount > 0)
                return BadRequest(new ValidationProblemDetails(ModelState));

              var idLibros = resenaForCreate.ResenaItems.Select(ri => ri.LibroId).ToList(); //obtengo los ids de los libros que el usuario quiere reseñar

              var libros = await _context.Libro.Where(l => idLibros.Contains(l.Id)).ToListAsync(); //busco los libros en la base de datos y los guardo en una lista

              Resena resena = new Resena(
                DateTime.Now,
                resenaForCreate.Titulo,
                new List<ResenaItem>(),
                user,
                resenaForCreate.NombreUsuario,
                resenaForCreate.ApellidoUsuario,
                resenaForCreate.DireccionUsuario,
                resenaForCreate.TelefonoUsuario   
                );

                foreach (var item in resenaForCreate.ResenaItems)
                {
                  Libro? libro = libros.FirstOrDefault(m=> m.Titulo == item.Titulo);

                  if (libro == null)
                  {
                    ModelState.AddModelError("ResenaITems", $"Error! Movie titled '{item.Titulo}' is not available...");
                  }
                  else
                  {
                      resena.ResenaItems.Add(new ResenaItem(item.Calificacion, item.Descripcion, libro.Id, libro, resena, resena.Id));                 
                  }
                }


                try {
                //we store in the database both rental and its rentalitems
                await _context.SaveChangesAsync();
                }
                catch (Exception ex) {
                    _logger.LogError(ex.Message);
                    ModelState.AddModelError("Rental", $"Error! There was an error while saving your rental, plese, try again later");
                    return Conflict("Error" + ex.Message);

                }


                var ResenaDetail = new ResenaDetailDTO(resenaForCreate.ResenaItems,
                resena.NombreCliente,resena.ApellidoCliente, resena.DireccionCliente,
                resena.TelefonoCliente, resena.Titulo, resena.Id, resena.Fecharesena);

                return CreatedAtAction("GetResena", new{id = resena.Id}, ResenaDetail);
            }
      
    }
}
