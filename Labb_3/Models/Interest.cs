namespace Labb_3.Models
{
    //klass för intresse
    public class Interest
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        //navigation property
        //en interest kan vara kopplad till flera personer via kopplingstabellen PersonInterest
        public ICollection<PersonInterest> PersonInterests { get; set; } = new List<PersonInterest>();
        //navigation property, en interest kan ha flera länkar kopplade
        //public ICollection<Link> Links { get; set; } = new List<Link>();
    }
}
