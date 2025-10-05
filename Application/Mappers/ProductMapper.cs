using Application.DTOs.Categories;
using Application.DTOs.Products;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
namespace Application.Mappers
{
    public class ProductMapper : IProductMapper
    {
        public Product ToEntity(ProductCreateDto dto, List<Category> categories)//creates a domain object from a DTO (for new entities).
        {
            return new Product(dto.Name, dto.Price, categories);
        }

        public ProductReadDto ToReadDTO(Product product)//converts a domain object into a DTO for API/UI.
        {
            return new ProductReadDto
            {
                Id = product._id,
                Name = product._name,
                Price = product._price,
                Categories = product.Categories
                    .Select(c => new CategoryReadDto
                    {
                        Id = c._id,
                        Name = c._name
                    })
                    .ToList()
            };
        }

        public void UpdateEntity(Product product, ProductUpdateDto dto, List<Category> categories)//modifies an existing domain object using update DTO.
        {
            product.SetPrice(dto.Price);

            if (!string.IsNullOrWhiteSpace(dto.Name))
                product.UpdateName(dto.Name);

            product.updateCategoryList(categories);
        }
    }
}
