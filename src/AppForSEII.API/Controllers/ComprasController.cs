using AppForSEII.API.DTOs.CompraDTOs;

namespace AppForSEII.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComprasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ComprasController> _logger;

        public ComprasController(ApplicationDbContext context, ILogger<ComprasController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(ComprasDetailDTO), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult> GetDetailsForCompras(int id)
        {
            var compra = await _context.Compra
                .Where(c => c.Id == id)
                    .Include(c => c.Cliente)
                    .Include(c => c.MetodoPago)
                    .Include(c => c.CompraItems)   
                        .ThenInclude(ci => ci.Libro)
                            .ThenInclude(l => l.Genero)
                    .Include(c => c.CompraItems)
                        .ThenInclude(ci => ci.Libro)
                            .ThenInclude(l => l.Editorial)

                .Select(c => new ComprasDetailDTO(
            c.Id,
            c.FechaCompra,
            c.Cliente.Name,               
            c.Cliente.Surname,            
            c.Direccion,                  
            c.Cliente.PhoneNumber,        
            c.MetodoPago.GetType().Name,  
            c.CodigoDescuento,
            
            c.CompraItems.Select(ci => new CompraItemDTO(
                ci.LibroId,
                ci.Libro.Titulo,
                ci.Libro.Genero.Nombre,     
                ci.Libro.Editorial.Nombre,  
                ci.Cantidad,
                ci.Libro.PrecioCompra       
            )).ToList<CompraItemDTO>() 
        ))
        .FirstOrDefaultAsync();

    if (compra == null)
    {
        _logger.LogError($"No se ha encontrado la compra con ID: {id}");
        return NotFound();
    }

    return Ok(compra);
        }


    }

}