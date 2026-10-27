using AppForSEII.API.DTOs.CompraDTOs;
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
                    r.Admin.Name,
                    r.Admin.Surname,
                    r.Admin.PhoneNumber,
                    r.ReposicionItems.First().Libro.Titulo,
                    r.ReposicionItems.First().Libro.Autor,
                    r.ReposicionItems.Sum(ri => ri.CantidadReposicion),
                    r.MetodoPago.GetType().Name,
                    r.FechaReposicion,
                    r.PrecioTotal,
                    r.ReposicionItems.Select(ri => new ReposicionItemDTO(
                        ri.LibroId,
                        ri.Libro.Titulo,
                        ri.Libro.Autor,
                        ri.CantidadReposicion,
                        ri.Libro.PrecioReposicion
                    )).ToList()
                ))
                .FirstOrDefaultAsync();

            if (reposicion == null)
            {
                _logger.LogError("No se ha encontrado la reposición con ID: {Id}", id);
                return NotFound();
            }

            return Ok(reposicion);
        }
        [HttpPost]
        [Route("[action]")]
        [ProducesResponseType(typeof(ReposicionDetailDTO), (int)HttpStatusCode.Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.Conflict)]
        public async Task<ActionResult> CreateReposicion(ReposicionForCreateDTO reposicionForCreateDTO)
        {
            //Validación de que haya al menos un libro en la reposición
            if(reposicionForCreateDTO.ReposicionItems.Count == 0)
            {
                return BadRequest("La reposición debe contener al menos un libro.");
            }
            //Validación de que el administrador exista en la base de datos
            var admin = await _context.ApplicationUsers.OfType<ApplicationUser>().FirstOrDefaultAsync(a => a.Name == reposicionForCreateDTO.NombreAdmin && a.Surname == reposicionForCreateDTO.ApellidosAdmin);
            if (admin == null)
            {
                ModelState.AddModelError("Admin", $"No se encontró un administrador con nombre: {reposicionForCreateDTO.NombreAdmin} y apellidos: {reposicionForCreateDTO.ApellidosAdmin}");
            }
            //Validación de que el método de pago exista en la base de datos
            var metodoPago = await _context.MetodoPago.FirstOrDefaultAsync(mp => mp.GetType().Name == reposicionForCreateDTO.MetodoPago);
            if (metodoPago == null)
            {
                return BadRequest($"No se encontró un método de pago: {reposicionForCreateDTO.MetodoPago}");
            }

            var idLibro = reposicionForCreateDTO.ReposicionItems.Select(ri => ri.LibroId).ToList(); //Obtengo los id de los libros que vamos a reponer
            var libros = await _context.Libro.Where(l => idLibro.Contains(l.Id)).ToListAsync(); //Obtengo los libros que sean iguales con los id obtenidos antes

            var reposicion = new Reposicion
            {
                FechaReposicion = DateTime.UtcNow,
                Admin = admin,
                MetodoPago = metodoPago,
                Comentario = reposicionForCreateDTO.Comentario,
                ReposicionItems = new List<ReposicionItem>()
            };
            
            reposicion.PrecioTotal=0; //Lo ponemos a 0 antes de que empiece el bucle en el que se van metiendo los libros para reponer, con el cual ira suiendo el precio total de la reposición

            foreach (var item in reposicionForCreateDTO.ReposicionItems)
            {
                var libro = libros.FirstOrDefault(l => l.Id == item.LibroId);
                if (libro == null)
                {
                    return BadRequest($"No se encontró un libro con ID: {item.LibroId}");
                }
                else if(libro.Stock > 0){
                    return BadRequest($"El libro con ID: {item.LibroId} tiene stock disponible, no se peude reponer.");
                }
                else
                {
                    libro.Stock += item.CantidadReposicion; //Aumentamos el stock del libro que se va a reponer
                    reposicion.ReposicionItems.Add(new ReposicionItem(reposicion,  item.CantidadReposicion, libro)); //Añadimos el libro a la reposición
                    item.PrecioReposicion = libro.PrecioReposicion; //Asignamos el precio de reposición del libro al item de la reposición
                    reposicion.PrecioTotal += libro.PrecioReposicion * item.CantidadReposicion;//Echamos la cuenta final de lo que nos va a costar reponer
            
                }

                
            }
            //Añade la reposicion a la base de datos
            _context.Add(reposicion);

            try
            {
                await _context.SaveChangesAsync(); //Aquí lo guardamos en la base de datos
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al guardar la reposición en la base de datos.");
                return Conflict("Error" + ex.Message);
            }

            var reposicionDetail = new ReposicionDetailDTO(
                reposicion.Id,
                reposicion.Admin.Name,
                reposicion.Admin.Surname,
                reposicion.Admin.PhoneNumber,
                reposicion.ReposicionItems.First().Libro.Titulo, //Obtenemos el título del primer libro de la reposición
                reposicion.ReposicionItems.First().Libro.Autor, //Obtenemos el autor del primer libro de la reposición
                reposicion.ReposicionItems.Sum(ri => ri.CantidadReposicion), //Obtenemos la cantidad total de libros reponidos
                reposicion.MetodoPago.GetType().Name,
                reposicion.FechaReposicion,
                reposicion.PrecioTotal,
                reposicion.ReposicionItems.Select(ri => new ReposicionItemDTO(
                    ri.LibroId,
                    ri.Libro.Titulo,
                    ri.Libro.Autor,
                    ri.CantidadReposicion,
                    ri.Libro.PrecioReposicion))
                .ToList()
            );

            return CreatedAtAction("GetDetailsForReposicion", new { id = reposicion.Id }, reposicionDetail);
        }
    }
}


