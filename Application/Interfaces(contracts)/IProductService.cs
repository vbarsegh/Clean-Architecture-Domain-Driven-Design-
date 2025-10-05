using Application.Common;
using Application.DTOs.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces_contracts_
{
    //Application layer is coordinator, not executor of business rules
    //They describe use cases (business operations).
    public interface IProductService
    {
        Task<ProductReadDto?> GetByIdAsync(int id);//for retrieving a product
        Task<PagedResult<ProductReadDto>> GetPagedAsync(int page, int pageSize);//for paginated listing
        Task<ProductReadDto> CreateAsync(ProductCreateDto dto);//create new product
        Task<ProductReadDto?> UpdateNameAsync(int id, string newName);//update just the name
        Task<ProductReadDto?> AddCategoryAsync(int productId, int categoryId);//add category to product
        Task<ProductReadDto?> RemoveCategoryAsync(int productId, int categoryId);//remove category from product
        Task<ProductReadDto?> UpdateCategoriesAsync(int productId, List<int> categoryIds);//replace all categories
        Task<bool> DeleteAsync(int id);
    }
}
