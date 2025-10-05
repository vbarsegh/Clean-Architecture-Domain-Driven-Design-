using Application.Common;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repositories
{
    //Repositories = data access abstraction.
    //These interfaces do not know about EF Core. They are just contracts for your services.
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(int id);
        Task<PagedResult<Product>> GetPagedAsync(int page, int pageSize);
        Task<Product> AddAsync(Product product);
        Task<Product?> UpdateAsync(Product product);
        Task<bool> DeleteAsync(int id);
    }
}
