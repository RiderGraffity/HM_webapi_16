using HM_webapi_7.Model;
using HM_webapi_7.ModelDto;

namespace HM_webapi_7.ServicesInterfaces.Db
{
    public interface IDbServis
    {
        public bool AddProductImage(ProductImageEntityDto productImage);
        public bool DeleteProductImage(Guid productImageId); 
        public UserEntity AddUser(string username, string email, string passwordHash);
        public UserEntity? GetUserByUsername(string username);
        public UserEntity? GetUserByEmail(string email);
        public UserEntity? GetUserById(Guid userId);
        public void UpdateUser(UserEntity user);


    }
}
