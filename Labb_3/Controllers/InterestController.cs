using Labb_3.Data;
using Labb_3.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Labb_3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InterestController : ControllerBase
    {
        //kopplingen till databasen
        private readonly AppDbContext _context;

        //systemet ger mej databasen automatiskt (dependency injection)
        public InterestController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("Get interests")]
        public async Task<ActionResult> GetInterests()
        {
            //hämtar alla intressen från databasen
            var interests = await _context.Interests.ToListAsync();
            //returnerar listan
            return Ok(interests);
        }

        [HttpPost("Add Interest")]
        public async Task<ActionResult> AddInterest(Interest interest)
        {
            //lägger till intressen i databasen
            _context.Interests.Add(interest);
            //sparar
            await _context.SaveChangesAsync();
            //returnerar det sparade intresset 
            return Ok(interest);
        }

        
    }
}
