namespace ProductCatalogAPI.Models.Domain
{
    public class Product
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int UserId { get; set; }
        public int CategoryId { get; set; }

        //Navigation properties
        public User User { get; set; }
        public Category Category { get; set; }

    }
}
