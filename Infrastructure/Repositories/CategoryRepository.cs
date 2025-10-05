using Application.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    internal class CategoryRepository : ICategoryRepository
    {
        private readonly ProductCatalogDbContext _context;

        public CategoryRepository(ProductCatalogDbContext context)
        {
            _context = context;
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories.FindAsync(id);
        }

        public async Task<IEnumerable<Category>> GetPagedAsync(int page, int pageSize)
        {
            return await _context.Categories
                                 .Skip((page - 1) * pageSize)////EF translates it to SQL like:OFFSET 20 ROWS,ete page=3,u pageSize=10(esi nshanakuma amen ejum inchqan parumaki)
                                 .Take(pageSize)//This tells EF: “After skipping, take only this many rows.”So if pageSize = 10, it takes 10 records.
                                 .ToListAsync();

        }

        public async Task<Category> AddAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
            return category;
        }

        public async Task<Category?> UpdateAsync(Category category)
        {
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
            return category;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return false;

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<List<Category>> GetByIdsAsync(List<int> ids)
        {
            return await _context.Categories
                        .Where(c => ids.Contains(c._id))
                        .ToListAsync();
        }
    }
}
