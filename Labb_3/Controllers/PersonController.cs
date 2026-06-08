using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Labb_3.Data;
using Labb_3.Models;
using Labb_3.DTOs;

namespace Labb_3.Controllers
{
    //[controller] är namnet vilket kan bytas
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {
        //koppling till databasen
        //koppla controller till databasen
        private readonly AppDbContext _context;
        //systemet skickar in databasen automatiskt (dependency injection)
        public PersonController(AppDbContext context)
        {
            _context = context;
        }

        //hämta alla personer
        [HttpGet]
        public async Task<ActionResult<List<PersonDto>>> GetPersons()
        {
            //hämta alla personer från databasen
            var persons = await _context.Persons
                .Select(p => new PersonDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    PhoneNumber = p.PhoneNumber
                })
                .ToListAsync();
            //returnerar som JSON och status 200 --> OK
            return Ok(persons);
        }

        //hämtar kopplingarna mellan en viss person och intresse
        [HttpGet("{personId}/interests")]
        //hämtar intressena och skickar tillbaka en lista
        public async Task<ActionResult> GetPersonInterests(int personId)
        {
            var interests = await _context.PersonInterests
                .Where(pi => pi.PersonId == personId)
                .Select(pi => new InterestDto
                {
                    Id = pi.Interest.Id,
                    Title = pi.Interest.Title,
                    Description = pi.Interest.Description
                })
                .ToListAsync();

            return Ok(interests);
        }

        //skapar ny person
        [HttpPost]
        public async Task<ActionResult<PersonDto>> AddPerson(CreatePersonDto dto)
        {
            var personAlreadyExists = await _context.Persons
                .AnyAsync(p =>
                p.Name == dto.Name &&
                p.PhoneNumber == dto.PhoneNumber);

            if(personAlreadyExists)
            {
                return BadRequest("Personen finns redan!");
            }

            var person = new Person
            {
                Name = dto.Name,
                PhoneNumber = dto.PhoneNumber
            };

            //lägger till personen i databasen
            _context.Persons.Add(person);
            //sparar 
            await _context.SaveChangesAsync();
            //returnerar den skapade personen
            return Ok(new PersonDto
            {
                Id = person.Id,
                Name = person.Name,
                PhoneNumber = person.PhoneNumber
            });
        }
        
        //skicka in två id via ULR
        //kopplar person till intresse
        [HttpPost("{personId}/interests/{interestId}")]
        public async Task<IActionResult> AddInterestToPerson(int personId, int interestId)
        {
            //finns personen i databasen?
            var person = await _context.Persons.FindAsync(personId);
            //finns intresset?
            var interest = await _context.Interests.FindAsync(interestId);

            //om något av det inte finns -stop
            if (person == null || interest == null)
            { 
                return NotFound("personen eller intresset finns inte");
            }

            var alreadyExist = await _context.PersonInterests
                .AnyAsync(pi =>
                pi.PersonId == personId &&
                pi.InterestId == interestId);

            if(alreadyExist)
            {
                return BadRequest("Personen har redan detta intresse!");
            }

            // skapar kopplingen 
            var personInterest = new PersonInterest
            {
                PersonId = personId,
                InterestId = interestId
            };

            //sparar relationen/kopplingen i databasen
            _context.PersonInterests.Add(personInterest);
            //lägger till kopplingen i databasen
            await _context.SaveChangesAsync();
            //returnerar att det lyckades
            return NoContent();



        }
    }
}
