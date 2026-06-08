namespace Labb_3.Models
{
    public class Person
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int PhoneNumber { get; set; }

        //navigation properties 
        //en person kan ha många intressen, därför en collection
        //kopplingen till kopplingstabellen PersonInterest
        public ICollection<PersonInterest> PersonInterests { get; set; } = new List<PersonInterest>();
        //navigation propery
        //en person kan ha flera länkar
        //public ICollection<Link> Links { get; set; } = new List<Link>();
    }
}
