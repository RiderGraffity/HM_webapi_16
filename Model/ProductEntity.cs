namespace HM_webapi_7.Model
{
    public class ProductEntity
    {
        public Guid Id { get;  set; }
        public string Name { get; set; } 
        public string Description { get; set; }
        public decimal Price { get; set; }  
        public int Quantity { get; set; }
        public DateTime CreatedAt { get; set;}

        public List<ProductImageEntity> Images { get; set; } = new(); 
    
        public ProductEntity(string name, string description, decimal price, int quantity)
        {
            Id = Guid.NewGuid();
            Name = name;
            Description = description;
            Price = price;
            Quantity = quantity;
            CreatedAt = DateTime.UtcNow;
        }
    }
}
