namespace AlmostNewOutpost.Api.Models.Responses
{
    public class LookupDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int PriceCredits { get; set; }
    }
}
