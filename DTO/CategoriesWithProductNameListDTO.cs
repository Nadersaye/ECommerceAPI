namespace CWebApplication.DTO
{
    public class CategoriesWithProductNameListDTO
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public ICollection<string> ProductNames { get; set; } = new HashSet<string>();
    }
}
