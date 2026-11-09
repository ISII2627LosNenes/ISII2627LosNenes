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
            //Consulta a la base de datos para obtener la compra
            var compra = await _context.Compra

                //Filtramos para buscar la compra con el ID proporcionado
                .Where(c => c.Id == id)
                    .Include(c => c.Cliente)  //Trae los datos del ApplicationUser (nombre, teléfono...)
                    .Include(c => c.MetodoPago) //Trae el objeto del método de pago

                    //Cadena de carga 1: Trae los items -> Luego el Libro de cada item -> Luego el género de cada libro
                    .Include(c => c.CompraItems)   
                        .ThenInclude(ci => ci.Libro)
                            .ThenInclude(l => l.Genero)

                    //Cadena de carga 2: Vuelve a los items -> Luego el Libro -> Luego la editorial del libro     
                    .Include(c => c.CompraItems)
                        .ThenInclude(ci => ci.Libro)
                            .ThenInclude(l => l.Editorial)

            //Transformamos la Compra en un "ComprasDetailDTO" 
            .Select(c => new ComprasDetailDTO(
                c.Id,
                c.FechaCompra,
                c.Cliente.Name,                 //Sacado del Include(c => c.Cliente)            
                c.Cliente.Surname,            
                c.Direccion,                  
                c.Cliente.PhoneNumber,        
                c.MetodoPago.GetType().Name,    //Extrae el nombre de la clase hija (ej: "Visa", "PayPal") por la herencia
                c.CodigoDescuento,
            
                //Proyección anidada
                //Recorremos la lista de CompraItems original y transformamos cada uno en un CompraItemDTO
                c.CompraItems.Select(ci => new CompraItemDTO(
                    ci.LibroId,
                    ci.Libro.Titulo,            //Sacado del ThenInclude(ci => ci.Libro)
                    ci.Libro.Genero.Nombre,     //Sacado del ThenInclude(l => l.Genero)
                    ci.Libro.Editorial.Nombre,  //Sacado del ThenInclude(l => l.Editorial)
                    ci.Cantidad,
                    ci.Libro.PrecioCompra       
                )).ToList<CompraItemDTO>()      //Convertimos el resultado en una lista para que coincida con el constructor
            ))

            //FirstOrDefaultAsync() es quien realmente va a SQL Server, ejecuta todo y devuelve el primer resultado o null si no hay coincidencias
            .FirstOrDefaultAsync();

            if (compra == null)
            {
            //Si el ID no existe, registramos el fallo y devolvemos un error 404 (No Encontrado)
                    _logger.LogError($"No se ha encontrado la compra con ID: {id}");
                    return NotFound();
            }
            //Devolvemos un código HTTP 200 (ok) empaquetando el DTP que acabamos de construir
            return Ok(compra);
        }


        [HttpPost]
        [Route("[action]")]
        [ProducesResponseType(typeof(ComprasDetailDTO), (int)HttpStatusCode.Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.Conflict)]  
        public async Task<ActionResult> CreateCompra(CompraForCreateDTO compraForCreate)
        {

            if (!compraForCreate.Direccion.Contains("Calle"))
            {
                ModelState.AddModelError("Dirección", "¡Error! La dirección de envío debe contener la palabra Calle.");
            }

            //1. Flujo alternativo 2: Validar que el carrito no esté vacío
            if (compraForCreate.LibrosComprados == null || compraForCreate.LibrosComprados.Count == 0)
            {
                ModelState.AddModelError("LibrosComprados", "¡Error! Debes incluir al menos un libro en tu carrito de compra.");
            }

            //2. Identificación del usuario:
            // Lo buscamos por Nombre y Apellido, y aceptamos el teléfono que haya introducido para el envío.
            var user = _context.ApplicationUsers.FirstOrDefault(au => au.Name == compraForCreate.NombreCliente && au.Surname == compraForCreate.ApellidosCliente);

            if (user == null)
            {
                ModelState.AddModelError("Cliente", "¡Error! El usuario no está registrado o los datos no coinciden.");
            }

            //Si hay errores en los datos básicos, cortamos aquí (Flujo alternativo 4)
            if (ModelState.ErrorCount > 0)
            {
                return BadRequest(new ValidationProblemDetails(ModelState));
            }

            //3. Validar el método de pago
            //Como SQL no entiende GetType(), traemos los métodos a la memoria primero con ToListAsync()
            var metodosDisponibles = await _context.MetodoPago.ToListAsync();
            var metodoPago = metodosDisponibles.FirstOrDefault(mp => mp.GetType().Name == compraForCreate.MetodoPago);
            if (metodoPago == null)
            {
                ModelState.AddModelError("MetodoPago", $"¡Error! El método de pago '{compraForCreate.MetodoPago}' no es válido.");
                return BadRequest(new ValidationProblemDetails(ModelState));
            }

            //4. Flujo alternativo 0 (No hay stock): Buscar los libros en la BD
            var librosId = compraForCreate.LibrosComprados.Select(lc => lc.LibroId).ToList();

            var librosEnBd = await _context.Libro
                .Include(l => l.Genero)
                .Include(l => l.Editorial)
                .Where(l => librosId.Contains(l.Id))
                .ToListAsync();


            //5. Instanciar la nueva compra en memoria
            Compra nuevaCompra = new Compra(DateTime.Now, new List<CompraItem>(), compraForCreate.CodigoDescuento, user, metodoPago, compraForCreate.Direccion);


            //6. Recorrer los libros solicitados para validar stock, restarlo y crear los items
            foreach (var itemDTO in compraForCreate.LibrosComprados)
            {
                Libro? libro = librosEnBd.FirstOrDefault(l => l.Id == itemDTO.LibroId);

                if (libro == null)
                {
                    ModelState.AddModelError("LibrosComprados", $"¡Error! El libro con ID {itemDTO.LibroId} no existe en el catálogo.");
                }
                else if (libro.Stock < itemDTO.Cantidad)
                {
                    //Flujo alternativo 0: No hay stock suficiente
                    ModelState.AddModelError("LibrosComprados", $"¡Error! No hay suficiente stock para el libro '{libro.Titulo}'. Stock disponible: {libro.Stock}, cantidad solicitada: {itemDTO.Cantidad}.");
                }
                else
                {
                    //Restamos el stock
                    libro.Stock -= itemDTO.Cantidad;

                    // Creamos el ítem vinculando el libro, la compra y la cantidad solicitada
                    var nuevoItem = new CompraItem(itemDTO.Cantidad, libro, nuevaCompra);
                    nuevaCompra.CompraItems.Add(nuevoItem);

                    //Rellenamos el DTO con los textos reales para poder devolver el recibo final
                    itemDTO.Titulo = libro.Titulo;
                    itemDTO.Genero = libro.Genero.Nombre;
                    itemDTO.Editorial = libro.Editorial.Nombre;
                    itemDTO.PrecioCompra = libro.PrecioCompra;

                }
            }

            //Si hubo problemas con el stock de algún libro, abortamos antes de guardar nada
            if (ModelState.ErrorCount > 0)
            {
                return BadRequest(new ValidationProblemDetails(ModelState));
            }

            //Calculamos el precio total de la compra
            nuevaCompra.PrecioTotal = nuevaCompra.CompraItems.Sum(ci => ci.Libro.PrecioCompra * ci.Cantidad);

            //7. Guardar la compra y los cambios de stock en la BD
            _context.Add(nuevaCompra);


            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                ModelState.AddModelError("Compra", "¡Error! Ocurrió un problema al guardar su compra. Por favor, inténtelo de nuevo más tarde.");
                return Conflict("Error: " + ex.Message);

            }

            //8. Flujo básico (Paso 7): Devolver el DetailsDTO
            var compraDetailDTO = new ComprasDetailDTO(
                nuevaCompra.Id,
                nuevaCompra.FechaCompra,
                nuevaCompra.Cliente.Name,
                nuevaCompra.Cliente.Surname,
                nuevaCompra.Direccion,
                compraForCreate.Telefono,
                metodoPago.GetType().Name,
                nuevaCompra.CodigoDescuento,
                compraForCreate.LibrosComprados
            );

            return CreatedAtAction("GetDetailsForCompras", new { id = nuevaCompra.Id }, compraDetailDTO);

        }


    }
  

}