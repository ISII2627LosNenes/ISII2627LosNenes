using AppForSEII.API.DTOs.CompraDTOs;
using AppForSEII.API.DTOs.ReposicionDTOs;
namespace AppForSEII.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReposicionController : ControllerBase
    {
        //Esta parte sirve para poder acceder a la base de datos y al logger, que nos sirve para poder ver los errores que se producen en la aplicación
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
                .Include(r => r.ReposicionItems) //Con los include y los theninclude hacemos los joins de las distitnas tablas que necesitamos para poder obtener los datos de la reposición y de los libros que se han repuesto
                    .ThenInclude(ri => ri.Libro)
                        .ThenInclude(l => l.Genero)
                .Include(r => r.ReposicionItems)
                    .ThenInclude(ri => ri.Libro)
                        .ThenInclude(l => l.Editorial)
                .Select(r => new ReposicionDetailDTO( //Creamos el DTO de la reposición con los datos que necesitamos, para que solo se nos devuelvan las columnas que necesitamos
                    r.Id,
                    r.TituloRepo,
                    r.Admin.Name,
                    r.Papellido,
                    r.Sapellido,
                    r.Telefono ?? r.Admin.PhoneNumber, //Estp lo arreglo ahora para que salga el telefono que no se pasaba bien
                    r.ReposicionItems.First().Libro.Titulo, //Coge el primer titulo de la lista de libros para reponer
                    r.ReposicionItems.First().Libro.Autor,
                    r.ReposicionItems.Sum(ri => ri.CantidadReposicion), //Suma la cantidad de libros repuestos
                    r.MetodoPago.GetType().Name,
                    r.FechaReposicion,
                    r.PrecioTotal,
                    r.ReposicionItems.Select(ri => new ReposicionItemDTO( //Combierte cada item de la reposición en un DTO para que solo se nos devuelvan las columnas que necesitamos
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
                return NotFound(); //404 Not Found
            }

            return Ok(reposicion); //200 OK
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
                ModelState.AddModelError("ReposicionItems", "La reposición debe contener al menos un libro.");
            }
            //Validación de que el administrador exista en la base de datos
            var admin = await _context.ApplicationUsers.OfType<ApplicationUser>().FirstOrDefaultAsync(a => a.Name == reposicionForCreateDTO.NombreAdmin);
            if (admin == null)
            {
                ModelState.AddModelError("Admin", $"No se encontró un administrador con nombre: {reposicionForCreateDTO.NombreAdmin}");
            }
            //Validación de que el método de pago exista en la base de datos
            var metodosDisponibles = await _context.MetodoPago.ToListAsync(); //Coge todos los metodos de pago disponibles en la base de datos y los mete en una lista
            var metodoPago = metodosDisponibles.FirstOrDefault(mp => mp.GetType().Name == reposicionForCreateDTO.MetodoPago); //Busca en la lista de metodos de pago el que coincida con el nombre del que nos han pasado
            if (metodoPago == null) //Si no encuentra el metodo de pago, devuelve un error
            {
                ModelState.AddModelError("MetodoPago", $"¡Error! El método de pago '{reposicionForCreateDTO.MetodoPago}' no es válido.");
            }

            if(ModelState.ErrorCount > 0) //Si hay algún error en el ModelState, devuelve un error
            {
                return BadRequest(new ValidationProblemDetails(ModelState));
            }
            var idLibro = reposicionForCreateDTO.ReposicionItems.Select(ri => ri.LibroId).ToList(); //Obtengo los id de los libros que vamos a reponer
            var libros = await _context.Libro.Where(l => idLibro.Contains(l.Id)).ToListAsync(); //Obtengo los libros que sean iguales con los id obtenidos antes

            var reposicion = new Reposicion //Creamos la reposición con los datos que nos han pasado
            {
                FechaReposicion = DateTime.Now,
                TituloRepo = reposicionForCreateDTO.TituloRepo,
                Admin = admin,
                Nombre = reposicionForCreateDTO.NombreAdmin,
                Papellido = reposicionForCreateDTO.Papellido,
                Sapellido = reposicionForCreateDTO.Sapellido,
                Telefono = reposicionForCreateDTO.TelefonoAdmin,
                MetodoPago = metodoPago,
                Comentario = reposicionForCreateDTO.Comentario,
                ReposicionItems = new List<ReposicionItem>()
            };
            
            reposicion.PrecioTotal=0; //Lo ponemos a 0 antes de que empiece el bucle en el que se van metiendo los libros para reponer, con el cual ira suiendo el precio total de la reposición

            foreach (var item in reposicionForCreateDTO.ReposicionItems) //Recorremos los libros que nos han pasado para reponer
            {
                var libro = libros.FirstOrDefault(l => l.Id == item.LibroId); //Buscamos el libro en la lista de libros que hemos obtenido antes, si no lo encuentra, devuelve un error
                if (libro == null)
                {
                    ModelState.AddModelError("ReposicionItems", $"No se encontró un libro con ID: {item.LibroId}");
                    return BadRequest(new ValidationProblemDetails(ModelState));
                }
                else if(libro.Stock > 0){
                    ModelState.AddModelError("ReposicionItems", $"El libro con ID: {item.LibroId} tiene stock disponible, no se peude reponer.");
                    return BadRequest(new ValidationProblemDetails(ModelState));
                }
                else if(item.CantidadReposicion%2 == 0)
                {
                    ModelState.AddModelError("ReposicionItems", $"¡Error!, no se puede reponer un numero par de libros");
                    return BadRequest(new ValidationProblemDetails(ModelState));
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

            try {
                await _context.SaveChangesAsync();  //aqui es cuando insertamos en BDA
                }
                catch (Exception ex) {
                    _logger.LogError(ex.Message);
                    ModelState.AddModelError("Resena", $"Error al guardar la reseña en la base de datos. Inténtelo más tarde.");
                    return Conflict("Error" + ex.Message);

                }
            var reposicionDetail = new ReposicionDetailDTO( //Creamos el "ticker" de ña reposicion
                reposicion.Id,
                reposicion.TituloRepo,
                reposicion.Admin.Name,
                reposicion.Papellido,
                reposicion.Sapellido,
                reposicion.Telefono ?? reposicion.Admin.PhoneNumber, //Lo cambio ahora porque no se estaba pasando bien el telefono del admin, ahora coge el telefono del admin si no se pasa el telefono en la reposicion
                reposicion.ReposicionItems.First().Libro.Titulo, //Obtenemos el título del primer libro de la reposición
                reposicion.ReposicionItems.First().Libro.Autor, //Obtenemos el autor del primer libro de la reposición
                reposicion.ReposicionItems.Sum(ri => ri.CantidadReposicion), //Obtenemos la cantidad total de libros repuestos
                reposicion.MetodoPago.GetType().Name,
                reposicion.FechaReposicion,
                reposicion.PrecioTotal,
                reposicion.ReposicionItems.Select(ri => new ReposicionItemDTO( //Creamos el DTO de los items de la reposición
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


