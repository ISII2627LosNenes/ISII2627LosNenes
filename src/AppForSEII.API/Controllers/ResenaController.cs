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
    }
}
