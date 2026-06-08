using Labb_3.Models;
using Microsoft.EntityFrameworkCore;

namespace Labb_3.Data
{
    //länken mellan kod och databas
    public class AppDbContext : DbContext
    {
        //konstruktor skickar in inställningar för databasen
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        //DbSet -tabeller i databasen
        public DbSet<Person> Persons { get; set; }
        public DbSet<Interest> Interests { get; set; }
        //many-many mellan Person och Interest
        public DbSet<PersonInterest> PersonInterests { get; set; }
        //tabell för länkar
        public DbSet<Link> Links { get; set; }

        //hur databasen ska byggas upp -vilka relationer
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            ////koppling mellan Person och Interest med en unik Key
            //modelBuilder.Entity<PersonInterest>()
            //    .HasKey(pi => new
            //    {
            //        pi.PersonId,
            //        pi.InterestId
            //    });
            modelBuilder.Entity<PersonInterest>()
    .HasKey(pi => pi.Id);
        }

        
    }
}
