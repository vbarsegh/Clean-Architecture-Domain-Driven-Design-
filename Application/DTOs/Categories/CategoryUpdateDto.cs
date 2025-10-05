using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Categories
{
    public class CategoryUpdateDto//Used when updating an existing category.
                                    //Contains fields that can be changed, usually including Id to identify which entity to update.
    {
        public string Name { get; set; }
    }
}
