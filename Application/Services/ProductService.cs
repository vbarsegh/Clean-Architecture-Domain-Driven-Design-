using Application.Common;
using Application.DTOs.Products;
using Application.Interfaces_contracts_;
using Application.Mappers;
using Application.Repositories;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IProductMapper _mapper;
        public ProductService(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository,
            IProductMapper mapper)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public async Task<ProductReadDto> CreateAsync(ProductCreateDto dto)
        {
            //In clean architecture / DDD, the Presentation Layer (API, MVC, UI, etc.) must not talk directly with Domain Entities (Product, Category).
            //Instead, the Application Layer is a "bridge" that receives DTOs(data-only classes) from outside.

            //Why not pass domain entity from API directly?
            //API clients(frontend, mobile app, etc.) must not know your domain entities → that would leak internal rules and break encapsulation.
            //If domain changes(e.g., you add Discount or rename _price to UnitPrice), your API would break.
            //With DTOs, you control the contract exposed to the outside world.

            // 1️. Fetch categories from DB
            var categories = await _categoryRepository.GetByIdsAsync(dto.CategoryIds);
            //if (categories.Count < 2 || categories.Count > 3)
            //    throw new InvalidOperationException("Product must have 2 or 3 categories.");

            // 2️. Create domain entity
            var product = new Product(dto.Name, dto.Price, categories);

            // 3️. Save entity via repository
            await _productRepository.AddAsync(product);//Saving to database, _productRepository knows how to translate the domain entity into a database record (using EF Core).

            // 4️. Map to Read DTO
           
            //This ensures the client only sees what it needs (Id, Name, Price, Categories) without exposing internal logic or references.
            return _mapper.ToReadDTO(product);

            //So the full flow:
            //Client sends ProductCreateDto(with category IDs).
            //Service fetches actual Category entities from repository.
            //Service creates a Product domain entity.
            //Repository persists the entity.
            //Service maps entity → ProductReadDto.
            //API returns DTO to client.
        }

        public async Task<ProductReadDto?> GetByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return null;
            return _mapper.ToReadDTO(product);
        }
        public async Task<PagedResult<ProductReadDto>> GetPagedAsync(int page, int pageSize)
        {
            var pagedProducts = await _productRepository.GetPagedAsync(page, pageSize);
            var dtoList = pagedProducts.Items.Select(p => _mapper.ToReadDTO(p)).ToList();
            return new PagedResult<ProductReadDto>
            {
                Items = dtoList,
                Page = pagedProducts.Page,
                PageSize = pagedProducts.PageSize,
                TotalCount = pagedProducts.TotalCount
            };
        }
        public async Task<ProductReadDto?> UpdateNameAsync(int id, string newName)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return null;

            product.UpdateName(newName);
            await _productRepository.UpdateAsync(product);

            return _mapper.ToReadDTO(product);
        }

        public async Task<ProductReadDto?> AddCategoryAsync(int productId, int categoryId)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null) return null;

            var category = await _categoryRepository.GetByIdAsync(categoryId);
            if (category == null) throw new InvalidOperationException("Category not found");

            product.AppendCategoryToList(category);
            await _productRepository.UpdateAsync(product);

            return _mapper.ToReadDTO(product);
        }

        public async Task<ProductReadDto?> RemoveCategoryAsync(int productId, int categoryId)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null) return null;

            var category = await _categoryRepository.GetByIdAsync(categoryId);
            if (category == null) throw new InvalidOperationException("Category not found");

            product.RemoveCategory(category);
            await _productRepository.UpdateAsync(product);

            return _mapper.ToReadDTO(product);
        }


        public async Task<ProductReadDto?> UpdateCategoriesAsync(int productId, List<int> categoryIds)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null) return null;

            var categories = await _categoryRepository.GetByIdsAsync(categoryIds);
            product.updateCategoryList(categories);

            await _productRepository.UpdateAsync(product);
            return _mapper.ToReadDTO(product);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return false;

            await _productRepository.DeleteAsync(product._id);
            return true;
        }


    }
}
