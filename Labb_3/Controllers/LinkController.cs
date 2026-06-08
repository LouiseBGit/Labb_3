using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Labb_3.Data;
using Labb_3.Models;
using Microsoft.EntityFrameworkCore;
using Labb_3.DTOs;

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
        public async Task<ActionResult<LinkDto>> AddLink(CreateLinkDto dto)
        {
            var personInterest = await _context.PersonInterests
                .FirstOrDefaultAsync(pi =>
                pi.PersonId == dto.PersonId &&
                pi.InterestId == dto.InterestId);

            if(personInterest == null)
            {
                return NotFound("Personen har inte detta intresse");
            }

            var link = new Link
            {
                PersonInterestId = personInterest.Id,
                URL = dto.URL
            };



            //var exists = await _context.PersonInterests
            //    .AnyAsync(pi => pi.Id == dto.PersonInterestId);

            //if (!exists)
            //{
            //    return NotFound("Finns inte");
            //}


            //var link = new Link
            //{
            //    PersonInterestId = dto.PersonInterestId,
            //    URL = dto.URL
            //};

            _context.Links.Add(link);
            await _context.SaveChangesAsync();

            return Ok(new LinkDto
            {
                Id = link.Id,
                URL = link.URL
            });
        }
        //hämta länkar för en specifik person
        [HttpGet("person/{personId}")]
        public async Task<ActionResult<IEnumerable<LinkDto>>> GetPersonLinks(int personId)
        {
            var personInterestId = await _context.PersonInterests
                .Where(pi => pi.PersonId == personId)
                .Select(pi => pi.Id)
                .ToListAsync();

            var links = await _context.Links
                .Where(l => personInterestId.Contains(l.PersonInterestId))
                .Select(l => new LinkDto
                {
                    Id = l.Id,
                    URL = l.URL
                })
                .ToListAsync();

            return Ok(links);
        }
    }
}
