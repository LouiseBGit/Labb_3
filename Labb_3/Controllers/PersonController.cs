using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Labb_3.Data;
using Labb_3.Models;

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
        public async Task<ActionResult> GetPersons()
        {
            //hämta alla personer från databasen
            var persons = await _context.Persons.ToListAsync();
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
                .Select(pi => pi.Interest)
                .ToListAsync();

            return Ok(interests);
        }

        //skapar ny person
        [HttpPost]
        public async Task<ActionResult> AddPerson(Person person)
        {
            //lägger till personen i databasen
            _context.Persons.Add(person);
            //sparar 
            await _context.SaveChangesAsync();
            //returnerar den skapade personen
            return Ok(person);
        }
        
        //skicka in två id via ULR
        //kopplar person till intresse
        [HttpPost("{personId}/interests/{interestId}")]
        public async Task<ActionResult> AddInterestToPerson(int personId, int interestId)
        {
            //finns personen i databasen?
            var person = await _context.Persons.FindAsync(personId);
            //finns intresset?
            var interest = await _context.Interests.FindAsync(interestId);

            //om något av det inte finns -stop
            if (person == null || interest == null)
                return NotFound("personen eller intresset finns inte");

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
            return Ok("Koppling är skapad");



        }
    }
}
