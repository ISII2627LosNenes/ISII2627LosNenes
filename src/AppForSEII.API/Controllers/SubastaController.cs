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
        [ProducesResponseType(typeof(SubastaDetailDTO), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult> GetSubastas(int id)
        {
            var subasta = await _context.Subasta
             .Where(s => s.Id == id)
                 .Include(s => s.SubastaItems) 
                    .ThenInclude(si => si.Libro) 
                        .ThenInclude(libro => libro.Genero) 
                .Include (s => s.Cliente) 
             .Select(s => new SubastaDetailDTO(
                    s.Id,                                     // 1. int id
                    s.Cliente.Name,                           // 2. string nombre
                    s.Cliente.Surname,                        // 3. string apellidos
                    Convert.ToInt32(s.Cliente.PhoneNumber),   // 4. int telefono
                    s.PrecioSubasta,                          // 5. decimal precio
                    s.FechaSubasta,                           // 6. DateTime fecha
                    s.Descripcion,                            // 7. string descripcion
                    s.SubastaItems                            // 8. IList items
                        .Select(si => new SubastaItemDTO(
                                si.Libro.Id,
                                si.Descripcion, 
                                si.PrecioPuja,
                                si.Libro.Titulo, 
                                si.Libro.Genero.ToString()
                        )).ToList()
             ))
             .FirstOrDefaultAsync();

            if (subasta == null)
            {
                _logger.LogError($"Error: Subasta with id {id} does not exist");
                return NotFound();
            }

            return Ok(subasta);
        }
    }
}