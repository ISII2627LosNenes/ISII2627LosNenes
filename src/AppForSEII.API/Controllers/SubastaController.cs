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
             .Select(s => new SubastaDetailDTO( // Crear un SubastaDetailDTO para cada Subasta
                    s.Id,                                     
                    s.Cliente.Name,                         
                    s.Cliente.Surname,                        
                    Convert.ToInt32(s.Cliente.PhoneNumber),   
                    s.PrecioSubasta,                          
                    s.FechaSubasta,                          
                    s.Descripcion,                           
                    s.SubastaItems                           
                        .Select(si => new SubastaItemDTO( // Crear un SubastaItemDTO para cada SubastaItem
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