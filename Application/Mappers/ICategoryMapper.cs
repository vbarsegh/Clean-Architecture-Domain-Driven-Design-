using Application.DTOs.Categories;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mappers
{
    public interface ICategoryMapper
    {
        Category ToEntity(CategoryCreateDto dto);
        CategoryReadDto ToReadDto(Category category);
        void UpdateEntity(Category category, CategoryUpdateDto dto);
    }
}
