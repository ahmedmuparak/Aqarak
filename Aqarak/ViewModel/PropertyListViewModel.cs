namespace Aqarak.ViewModel
{
    public class PropertyListViewModel
    {
        public IEnumerable<Property> Properties { get; set; }
        public List<int> FavoritePropertyIds { get; set; } = new List<int>();
    }
}
