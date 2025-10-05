using Application.DTOs.Categories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Products
{
    public class ProductReadDto //for GET(response) | Used when sending data back to the client.
    {                             ///Returned from Application → API → Client
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public List<CategoryReadDto> Categories { get; set; } // To show full info in API response
    }
}
