using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Labb_3.Data;
using Labb_3.Models;
using Microsoft.EntityFrameworkCore;

namespace Labb_3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LinkController : ControllerBase
    {
        //koppling till databasen
        private readonly AppDbContext _context;

        //systemet skickar in databasen automatiskt (dependency injection)
        public LinkController(AppDbContext context)
        {
            _context = context;
        }

        //lägga till -skapa länk
        [HttpPost("Add link")]
        public async Task<ActionResult> AddLink(Link link)
        {
            //lägger till länken i databasen
            _context.Links.Add(link);
            //sparar
            await _context.SaveChangesAsync();
            //returnerar länken
            return Ok(link);
        }
        //hämta länkar för en specifik person
        [HttpGet("person/{personId}")]
        public async Task<ActionResult> GetPersonLinks(int personId)
        {
            //hämta länkar där personId är samma
            var links = await _context.Links
                .Where(l => l.PersonId == personId)
                .ToListAsync();
            //returnerar en lista med länkar
            return Ok(links);
        }
    }
}
