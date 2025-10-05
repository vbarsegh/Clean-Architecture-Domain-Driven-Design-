using Application.DTOs.Products;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mappers
{
    public interface IProductMapper
    {
        ProductReadDto ToReadDTO(Product product);
        //List<ProductReadDto> ToReadDTO(List<Product> products);   
    }
}
