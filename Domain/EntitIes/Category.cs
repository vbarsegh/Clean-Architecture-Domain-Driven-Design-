using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Domain.Entities
{
    public class Category //Entity
    {
        public int _id { get; private set; }//identifier
        public string _name { get; private set; }//domain properties
        public Category() { }
        public Category(int id, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Fill the name.", nameof(name));
            }
            _name = name;
        }
        public void UpdateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Fill the name, to update.", nameof(name));
            }
            _name = name;
        }

    }
}
