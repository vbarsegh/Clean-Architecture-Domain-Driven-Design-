using Application.Common;
using Application.DTOs.Categories;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces_contracts_
{
    //Think of IProductService like a menu in a restaurant:
    //The menu lists all the dishes you can order(methods).
    //It doesn’t tell you how the chef cooks them(implementation).
    //The kitchen(Infrastructure) decides how to cook the food.
    //You(Presentation/API) just order from the menu.
    public interface ICategoryService
    {
        //Services usually use DTOs as input/output (not domain entities directly)
        //Services->They describe operations the API layer can call.
        //Anything your application needs but doesn’t implement itself goes here.
        Task<CategoryReadDto?> GetByIdAsync(int id);// Get a single category by Id
        Task<PagedResult<CategoryReadDto>> GetPagedAsync(int page, int pageSize);
        Task<CategoryReadDto> CreateAsync(CategoryCreateDto dto);//// Create a new category
        Task<CategoryReadDto?> UpdateAsync(int id, CategoryUpdateDto dto);// Update category fields
        Task<bool> DeleteAsync(int id); // Delete a category
    }
}
