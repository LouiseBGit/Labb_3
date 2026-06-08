namespace Labb_3.Models
{

    //kopplingstabell mellan Person och Interest. Many-many
    public class PersonInterest
    {
        public int Id { get; set; }
        //foreign key till Person-tabell
        public int PersonId { get; set; }
        //navigation property (kan nå hela Person-objektet)
        public Person? Person { get; set; }

        //foreign key till Interest-tabellen
        public int InterestId { get; set; }
        //navigation property  (kan nå hela Interest-objektet)
        public Interest? Interest { get; set; }

        public ICollection<Link> Links { get; set; } = new List<Link>();
    }
}