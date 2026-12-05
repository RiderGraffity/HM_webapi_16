namespace HM_webapi_7.Model
{
    public class ProductImageEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ProductId { get; set;}
        public string ImageUrl { get; set; } 
    
        public ProductImageEntity( Guid productId, string imageUrl)
        {

            ProductId = productId;
            ImageUrl = imageUrl;
        }
    }



}
