namespace Labb_3.DTOs
{
    public class CreateLinkDto
    {
        //public int PersonInterestId { get; set; }
        public int PersonId { get; set; }
        public int InterestId { get; set; }
        public string URL { get; set; } = string.Empty;
    }
}
