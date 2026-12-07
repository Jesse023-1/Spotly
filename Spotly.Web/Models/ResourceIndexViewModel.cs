namespace Spotly.Models
{
    public class ResourceIndexViewModel
    {
        public List<Resource> Resources { get; set; } = new();
        public string? Search { get; set; }
        public ResourceCategory? Category { get; set; }
        public DateTime? Date { get; set; }
        public DateTime Today { get; set; }

        public bool HasFilters => !string.IsNullOrWhiteSpace(Search) || Category != null || Date != null;
    }
}
