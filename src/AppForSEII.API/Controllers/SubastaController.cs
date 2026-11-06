using AppForSEII.API.Data;
using AppForSEII.API.DTOs.SubastaDTOs;
using AppForSEII.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace AppForSEII.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubastaController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SubastaController> _logger;

        public SubastaController(ApplicationDbContext context, ILogger<SubastaController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet] 
        [Route("[action]")]
        [ProducesResponseType(typeof(SubastaDetailDTO), (int)HttpStatusCode.OK)] //devuelvo un 200 y un objeto SubastaDetailDTO que contiene los datos de la subasta y los items que la componen 
        [ProducesResponseType((int)HttpStatusCode.NotFound)] //si no lo encuentro 404
        public async Task<ActionResult> GetSubastas(int id)
        {
            var subasta = await _context.Subasta
             .Where(s => s.Id == id)
                 .Include(s => s.SubastaItems)
                    .ThenInclude(si => si.Libro)
                        .ThenInclude(libro => libro.Editorial)
                .Include(s => s.Cliente)
             .Select(s => new SubastaDetailDTO( // Crear un SubastaDetailDTO para cada Subasta
                    s.Id,
                    s.Cliente.Name,
                    s.Cliente.Surname,
                    s.Cliente.PhoneNumber,
                    s.PrecioSubasta,
                    s.FechaSubasta,
                    s.Descripcion,
                    s.SubastaItems
                        .Select(si => new SubastaItemDTO( // Crear un SubastaItemDTO para cada SubastaItem
                                si.Libro.Titulo,
                                si.Libro.Autor,
                                si.Libro.Editorial.Nombre,
                                si.PrecioPuja,
                                si.Descripcion
                        )).ToList()
             ))
            var subasta = await _context.Subasta // accedo a la tabla Subasta de la base de datos 
             .Where(s => s.Id == id) // creo el atributo s y pongo que los id coincidan
                 .Include(s => s.SubastaItems) // hago join con la tala SubastaItems para tener los items que componen la subasta
                    .ThenInclude(si => si.Libro) // hago join con la tabla Libro para tener los datos del libro
                        .ThenInclude(libro => libro.Editorial) // hago join con la tabla Editorial para tener el nombre de la editorial
                .Include(s => s.Cliente) // hago join con la tabla ApplicationUser para tener los datos del cliente que creó la subasta
            .Select(s => new SubastaDetailDTO( // construye un objeto SubastaDetailDTO con los datos de la subasta y los items que la componen
                
              s.Id,
               s.Cliente.Name,
              s.Cliente.Surname,
              // Comprobamos si el teléfono es null antes de intentar convertirlo a Int32
              s.Cliente.PhoneNumber != null ? Convert.ToInt32(s.Cliente.PhoneNumber) : 0,
              s.PrecioSubasta,
              s.FechaSubasta,
               // Protegemos la descripción por si viene nula de la BD
               s.Descripcion ?? "",
              s.SubastaItems.Select(si => new SubastaItemDTO(
                si.Libro.Titulo,
               si.Libro.Autor,
               si.Libro.Editorial.Nombre,
              si.PrecioPuja,
               // Protegemos también la descripción del item
               si.Descripcion ?? ""
              )).ToList()
            ))
             .FirstOrDefaultAsync();

            if (subasta == null)
            {
                _logger.LogError($"Error: Subasta with id {id} does not exist"); // Log the error message
                return NotFound();
            }

            return Ok(subasta); // devuelvo 200 y la subasta encontrada
        }
        [HttpPost] // Define que este método responde a peticiones HTTP POST
        [Route("[action]")] // Define la ruta para este método
        // [Authorize(Roles = "Customer")] // Descomentar si se quiere que solo los clientes puedan crear subastas
        [ProducesResponseType(typeof(SubastaDetailDTO), (int)HttpStatusCode.Created)] // Si tiene éxito, devuelve un 201 y el DTO
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)] // Si el usuario comete un error, devuelve un 400
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.Conflict)] // Si la base de datos falla, devuelve un 409
        public async Task<ActionResult> CreateSubasta(SubastaForCreateDTO subastaForCreate)
        {
            // Flujo Alternativo 4: Comprobar que hay al menos un libro en la lista de pujas
            if (subastaForCreate.SubastaItems.Count == 0)
                ModelState.AddModelError("SubastaItems", "Error! Debes incluir al menos un libro para subastar");

            // Paso 5: Descripción opcional entre 20 y 100 caracteres
            if (!string.IsNullOrEmpty(subastaForCreate.Descripcion) &&
                (subastaForCreate.Descripcion.Length < 20 || subastaForCreate.Descripcion.Length > 100))
            {
                ModelState.AddModelError("Descripcion", "Error! La descripción debe tener entre 20 y 100 caracteres");
            }

            // Precondición: Comprobar que el cliente existe en la base de datos
            var user = _context.ApplicationUsers.FirstOrDefault(au =>
                au.Name == subastaForCreate.NombreCliente &&
                au.Surname == subastaForCreate.ApellidosCliente);

            if (user == null)
                ModelState.AddModelError("SubastaApplicationUser", "Error! El cliente no está registrado");

            // Comprobamos el método de pago en la BD
            var metodoPago = _context.MetodoPago.FirstOrDefault(mp => mp.Id == subastaForCreate.MetodoPago);
            if (metodoPago == null)
                ModelState.AddModelError("MetodoPago", "Error! El método de pago es obligatorio y debe existir");

            if (ModelState.ErrorCount > 0)
                return BadRequest(new ValidationProblemDetails(ModelState));

            var libroTitulos = subastaForCreate.SubastaItems.Select(si => si.LibroTitulo).ToList<string>();

            // Flujo Alternativo 0: Libros disponibles con stock > 0
            var libros = _context.Libro
            .Include(l => l.Editorial) // <-- ESTO ES VITAL PARA QUE NO FALLE ABAJO
             .Where(l => libroTitulos.Contains(l.Titulo) && l.Stock > 0)
             .ToList();

            //creo el objeto Subasta que es el que se guardará en la BD
            Subasta subasta = new Subasta
            {
                Cliente = user!,
                FechaSubasta = DateTime.Now, //como pone que tiene que tener una fecha, pongo la fecha a la hora de crearse
                Descripcion = subastaForCreate.Descripcion,
                MetodoPago = metodoPago!,
                SubastaItems = new List<SubastaItem>()
            };

            //CREACION DE LOS ITEMS DE LA SUBASTA (SubastaItems) Y VALIDACIONES
            // Paso 6: Validaciones de los items de la subasta

            foreach (var item in subastaForCreate.SubastaItems)
            {
                // Busco si el libro solicitado en el DTO realmente se descargó de la base de datos
                Libro? libro = libros.FirstOrDefault(l => l.Titulo == item.LibroTitulo);

                // Flujo Alternativo 0: No hay stock disponible (stock=0)
                if (libro == null)
                {
                    ModelState.AddModelError("SubastaItems", $"Error! El libro '{item.LibroTitulo}' no está disponible para subasta (stock=0)");
                }
                // Flujo Alternativo 2: Precio de puja incorrecto (menor o igual que 0)
                else if (item.PrecioPuja <= 0)
                {
                    ModelState.AddModelError("SubastaItems", $"Error! El precio de puja para '{item.LibroTitulo}' debe ser mayor que 0");
                }
                else
                {
                    // Si el libro es válido y el precio de puja es correcto, crea la entidad intermedia 'SubastaItem' vinculando los libros a la subasta principal.
                    subasta.SubastaItems.Add(new SubastaItem
                    {
                        Libro = libro,
                        Subasta = subasta,
                        PrecioPuja = item.PrecioPuja,
                        Descripcion = item.Descripcion
                    });
                }
            }

            // Paso 7: Precio total de la subasta
            subasta.PrecioSubasta = subasta.SubastaItems.Sum(si => si.PrecioPuja);

            if (ModelState.ErrorCount > 0)
            {
                return BadRequest(new ValidationProblemDetails(ModelState));
            }
            //INSERCIÓN EN LA BASE DE DATOS
            // Añade la subasta a la variable context que conecta con la BD 

            _context.Add(subasta);

            try
            {
                await _context.SaveChangesAsync(); //aquí es cuando insertamos en la BD
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                ModelState.AddModelError("Subasta", "Error! Hubo un error al guardar la subasta, inténtalo más tarde");
                return Conflict("Error" + ex.Message);
            }
            //FORMATEO DE LA RESPUESTA
            // Creamos un DTO para devolver la información de la subasta recién creada

            var subastaDetail = new SubastaDetailDTO(
                subasta.Id,
                subastaForCreate.NombreCliente,
                subastaForCreate.ApellidosCliente,
                subastaForCreate.Telefono,
                subasta.PrecioSubasta,
                subasta.FechaSubasta,
                subasta.Descripcion,
                subastaForCreate.SubastaItems
            subasta.Id,
            subastaForCreate.NombreCliente,
            subastaForCreate.ApellidosCliente,
            subastaForCreate.Telefono,
            subasta.PrecioSubasta,
            subasta.FechaSubasta,
            subasta.Descripcion,
            subasta.SubastaItems.Select(si => new SubastaItemDTO(
                si.Libro.Titulo,
                si.Libro.Autor,
                si.Libro.Editorial.Nombre,
                si.PrecioPuja,
                si.Descripcion
            )).ToList()
            );
            // Devuelve un código HTTP 201 (Created), incluyendo el DTO con los datos y la cabecera 'Location' apuntando al método GET.
            return CreatedAtAction("GetSubastas", new { id = subasta.Id }, subastaDetail);
            //el string es el nombre de la función del details
        }
    }
}