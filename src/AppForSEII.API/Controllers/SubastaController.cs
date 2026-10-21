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
                 .Include(s => s.SubastaItems) //join table SubastaItems
                    .ThenInclude(si => si.Libro) //then join table Libros
                        .ThenInclude(libro => libro.Genero) //then join table Genero
                .Include (s => s.Cliente) //join table Cliente
             .Select(s => new SubastaDetailDTO(s.Id, s.FechaSubasta, s.PrecioSubasta, 
                    s.Cliente.Name, s.Cliente.Surname, 
                    s.Cliente.Telefono, s.MetodoPagoID, 
                    string.Empty, 
                    s.SubastaItems
                        .Select(si => new SubastaItemDTO(si.Libro.Id,
                                si.Descripcion, si.PrecioPuja,
                                si.Libro.Titulo, si.Libro.Genero.ToString())).ToList<SubastaItemDTO>()))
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