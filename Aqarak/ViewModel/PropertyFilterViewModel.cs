namespace Aqarak.ViewModel
{
    public class PropertyFilterViewModel
    {
        public int? GovernorateId { get; set; }
        public int? CategoryId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        public List<Property> Properties { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<Governorate> Governorates { get; set; } = new();
        public List<int> FavoritePropertyIds { get; set; } = new List<int>();
    }
}
