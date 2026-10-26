using AppForSEII.API.DTOs.ReposicionDTOs;
namespace AppForSEII.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReposicionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ReposicionController> _logger;

        public ReposicionController(ApplicationDbContext context, ILogger<ReposicionController> logger)
        {
            _context = context;
            _logger = logger;
        }
        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(ReposicionDetailDTO), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult> GetDetailsForReposicion(int id)
        {
            var reposicion = await _context.Reposicion
                .Where(r => r.Id == id)
                .Include(r => r.Admin)
                .Include(r => r.MetodoPago)
                .Include(r => r.ReposicionItems)
                    .ThenInclude(ri => ri.Libro)
                        .ThenInclude(l => l.Genero)
                .Include(r => r.ReposicionItems)
                    .ThenInclude(ri => ri.Libro)
                        .ThenInclude(l => l.Editorial)
                .Select(r => new ReposicionDetailDTO(
                    r.Id,
                    r.FechaReposicion,
                    r.Admin.Name,
                    r.Admin.Surname,
                    r.Admin.PhoneNumber,
                    r.MetodoPago.GetType().Name,
                    r.Comentario,
                    r.ReposicionItems
                        .Select(ri => new ReposicionItemDTO(
                        ri.LibroId,
                        ri.Libro.Titulo,
                        ri.Libro.Autor,
                        ri.CantidadReposicion,
                        ri.Libro.PrecioReposicion))
                    .ToList()))
                .FirstOrDefaultAsync();

            if (reposicion == null)
            {
                _logger.LogError("No se ha encontrado la reposición con ID: {Id}", id);
                return NotFound();
            }

            return Ok(reposicion);
        }
    }
}


