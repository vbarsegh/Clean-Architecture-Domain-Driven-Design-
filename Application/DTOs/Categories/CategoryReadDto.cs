using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Categories
{
    public class CategoryReadDto//Used when returning data from API.
                                  //Contains fields the client needs to see, often including Id, Name, and sometimes related data.
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
