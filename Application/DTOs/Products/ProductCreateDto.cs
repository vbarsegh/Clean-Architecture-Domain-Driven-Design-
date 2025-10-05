using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Products
{
    public class ProductCreateDto //For POST(create) | Used when a client wants to create a new entity.
    {                               //Passed from client → API → Application layer
        public string Name { get; set; }//DTOs are data carriers between layers or between your API and clients.If the properties were private, nothing outside the class could set or read them, making the DTO useless.
        public decimal Price{get ;}
        public List<int> CategoryIds { get; set; } = new List<int>();
        //In DTOs, we usually don’t send full entity objects.
        //CategoryIds is enough to tell the system which categories the product belongs to.
        //Sending List<Category> would couple your API to the domain entities, which breaks the separation of layers (Application shouldn’t expose domain entities directly).
    }
}
