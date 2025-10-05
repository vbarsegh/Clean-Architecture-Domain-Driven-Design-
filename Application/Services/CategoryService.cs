
//Each service class will :
//Receive DTOs from Presentation layer(API controllers).
//Call the repositories(which will be in Infrastructure) to read/write data.
//Apply domain logic via domain entities (e.g., Product and Category methods).
//Return DTOs to controllers.

//What happens inside ProductService:
//Receives ProductCreateDto → converts to Product entity via mapper → calls repository.AddAsync(product) → returns ProductReadDto.
//Receives ProductUpdateDto → fetches existing Product from DB → calls methods like UpdateName or AppendCategoryToList → saves changes → returns ProductReadDto.

using Application.Common;
using Application.DTOs.Categories;
using Application.Interfaces_contracts_;
using Application.Repositories;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
        }

        // Get category by Id
        public async Task<CategoryReadDto?> GetByIdAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return null;

            return new CategoryReadDto
            {
                Id = category._id,
                Name = category._name
            };
        }

        // Get paged categories
        public async Task<PagedResult<CategoryReadDto>> GetPagedAsync(int page, int pageSize)
        {
            var categories = (await _categoryRepository.GetPagedAsync(page, pageSize)).ToList();
            var totalCount = categories.Count; // If repository supports full count, replace this with actual total count from DB

            var categoryDtos = categories.Select(c => new CategoryReadDto
            {
                Id = c._id,
                Name = c._name
            }).ToList();

            return new PagedResult<CategoryReadDto>(categoryDtos, totalCount, page, pageSize);
        }

        // Create new category
        public async Task<CategoryReadDto> CreateAsync(CategoryCreateDto dto)
        {
            var category = new Category(0, dto.Name); // Id = 0, EF Core will generate,onshuc anhaskanlia bayc iroqoic taki toxi irakanacumic heto tvyal category object@ vory pti create anenq db-um chisht hamari id e stanum!!!
            await _categoryRepository.AddAsync(category);

            return new CategoryReadDto
            {
                Id = category._id,
                Name = category._name
            };
        }

        // Update category
        public async Task<CategoryReadDto?> UpdateAsync(int id, CategoryUpdateDto dto)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return null;

            category.UpdateName(dto.Name);
            await _categoryRepository.UpdateAsync(category);

            return new CategoryReadDto
            {
                Id = category._id,
                Name = category._name
            };
        }

        // Delete category
        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return false;

            await _categoryRepository.DeleteAsync(category._id);
            return true;
        }
    }
}
