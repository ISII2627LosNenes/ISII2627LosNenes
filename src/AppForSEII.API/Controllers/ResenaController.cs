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
            [ProducesResponseType(typeof(ResenaDetailDTO), (int)HttpStatusCode.OK)]
            [ProducesResponseType((int)HttpStatusCode.NotFound)]
            public async Task<ActionResult> GetDetailsForResenas(int id)
            {
                var resena = await _context.Resena
                  .Where(r => r.Id == id)  //creo el atributo r y pongo los que el id coincidan
                    .Include(r => r.ResenaItems) //hago join con la tabla ResenaItems para tener los libros que el usuario reseñó
                      .ThenInclude(ri => ri.Libro) //hago join con la tabla Libro para tener los datos del libro
                        .ThenInclude(l => l.Editorial) //hago join con la tabla Editorial para tener el nombre de la editorial
                   .Select(r => new ResenaDetailDTO(
                        r.ResenaItems.Select(ri => new ResenaItemDTO(
                            ri.Libro.Id,
                            ri.Libro.Titulo,
                            ri.Libro.TipoLibro,
                            ri.Libro.Editorial.Nombre,
                            ri.Calificacion,
                            ri.Descripcion
                        )).ToList<ResenaItemDTO>(),
                        r.NombreCliente,r.ApellidoCliente,r.DireccionCliente,r.TelefonoCliente,r.Titulo,r.Id,r.Fecharesena))
                        .FirstOrDefaultAsync();

                if (resena == null){
                  _logger.LogError($"No se encontró la reseña con id {id}");
                  return NotFound();  
                }

                return Ok(resena);
                   
            }
    }
}
