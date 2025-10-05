using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Products
{
    public class ProductUpdateDto //for PUT(update) | Used when a client wants to update an existing entity.
    {                               //Passed from client → API → Application layer
        public string Name { get; set; }//DTOs are data carriers between layers or between your API and clients.If the properties were private, nothing outside the class could set or read them, making the DTO useless.
        public decimal Price { get; }
        public List<int> CategoryIds { get; set; }
    }
}
