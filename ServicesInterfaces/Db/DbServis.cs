using System;
using System.Collections.Generic;
using HM_webapi_7.Model;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using HM_webapi_7.ModelDto;
namespace HM_webapi_7.ServicesInterfaces.Db
{
    public class DbServis : IDbServis
    {
        private readonly ProductsDbContext _DbContext;
        private readonly IMapper _mapper;
        private readonly ILogger<DbServis> _logger;


        public DbServis(ProductsDbContext dbContext, IMapper mapper, ILogger<DbServis> logger)
        {
            _DbContext = dbContext;
            _mapper = mapper;
            this._logger = logger;
        }

        public bool AddProductImage(ProductImageEntityDto productImage)
        {
                _DbContext.ProductImages.Add(_mapper.Map<ProductImageEntity>(productImage));
                _DbContext.SaveChanges();
            _logger.LogInformation($"Added product image for product ID {productImage.ProductId} to the database.");
            return true;
        }
        public bool DeleteProductImage(Guid productId)
        {
            var productImage = _DbContext.ProductImages
                .FirstOrDefault(x => x.ProductId == productId);

            if (productImage == null)
            {
                _logger.LogWarning(
                    "Product image for ProductId {ProductId} not found.",
                    productId
                );
                return false;
            }

            _DbContext.ProductImages.Remove(productImage);
            _DbContext.SaveChanges();

            _logger.LogInformation(
                "Deleted image for ProductId {ProductId}.",
                productId
            );

            return true;
        }


        public UserEntity AddUser(string username, string email, string passwordHash)
        {
            var userEntity = new UserEntity(username, email, passwordHash);
            _DbContext.Users.Add(userEntity);
            _DbContext.SaveChanges();
            _logger.LogInformation($"Added user with username {username} to the database.");
            return userEntity;
        }

        public UserEntity? GetUserByUsername(string username)
        {
            var normalized = username.ToLower();
            return _DbContext.Users.FirstOrDefault(x => x.Username.ToLower() == normalized);
        }

        public UserEntity? GetUserByEmail(string email)
        {
            var normalized = email.ToLower();
            return _DbContext.Users.FirstOrDefault(x => x.Email.ToLower() == normalized);
        }

        public UserEntity? GetUserById(Guid userId)
        {
            return _DbContext.Users.FirstOrDefault(x => x.Id == userId);
        }

        public void UpdateUser(UserEntity user)
        {
            _DbContext.Users.Update(user);
            _DbContext.SaveChanges();
        }
    }
}