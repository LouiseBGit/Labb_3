namespace Labb_3.Models
{
    //klass för länk -en länk är kopplad till person och intresse
    public class Link
    {
        public int Id { get; set; }
        public string URL { get; set; } = string.Empty;
        //foreign key till person för att visa vilken person länken hör till
        public int PersonInterestId { get; set; }
        //public int PersonId { get; set; }
        ////navigation property till Person 
        ////så man kan hämta hela person-objektet
        //public Person? Person { get; set; }
        ////foreign key till Interest, visar vilket intresse länken hör till 
        //public int InterestId { get; set; }
        ////navigation property till Interest
        ////så man kan hämta hela Interest-objektet
        //public Interest? Interest { get; set; }
    }
}