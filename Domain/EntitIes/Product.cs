using Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Domain.Entities
{
    public class Product //Aggregate Root
    {
        public int _id { get; private set; }//identifier
        public string _name { get; private set; } //domain properties
        public decimal _price { get; private set; }//domain properties    //For now, Price can stay as decimal. Later, if you want DDD purity, create a Price value object class.
        public readonly List<Category> _categories = new List<Category>();//readonly applies only to the reference of the list, not the contents.=>meji obyektnery karanq poxenq dra hamarel unenq update,remove,add methodnery,readonly-n veraberuma konkret listi glxi cucichin,toist senc ban chenq kara anenq`_categories = new List<Category>();
        public IReadOnlyCollection<Category> Categories => _categories.AsReadOnly();//makes sure outside code can only read, not modify directly.

        //Constructors
        protected Product() { } // needed by Ef Core, EF Core often requires a parameterless constructor for loading data.
        public Product(string name, decimal price, IEnumerable<Category> categories)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name cannot be empty");

            if (price < 0)
                throw new ArgumentException("Price cannot be negative");

            if (categories == null)
            {
                throw new ArgumentNullException(nameof(categories), "Categories cannot be null.");
            }
            var listOfCategories = categories.ToList();
            foreach (var category in listOfCategories)
            {
                AppendCategoryToList(category);
            }
            if (_categories.Count < 2 || _categories.Count > 3)
            {
                throw new ArgumentException("Product must have 2 or 3 categories.", nameof(categories));
            }
            _name = name;
            _price = price;
        }

        //business logic
        public void UpdateName(string newName)
        {
            if (string.IsNullOrEmpty(newName))
                throw new ArgumentNullException("eeee");
            _name = newName;
        }
        public void SetPrice(decimal price)
        {
            if (price < 0)
                throw new ArgumentException("Price cannot be negative");
            _price = price;
        }
        public void AppendCategoryToList(Category category) //Add Category
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category), "Category cannot be null");

            // Prevent duplicates
            foreach (var c in _categories)
            {
                if (c._id == category._id)
                    throw new InvalidOperationException("Product already has this category");
            }

            _categories.Add(category);
        }

        public void RemoveCategory(Category category)
        {
            if (category == null)
            {
                throw new ArgumentNullException(nameof(category));
            }
            if (!_categories.Contains(category))
            {
                throw new ArgumentException("Category not found in product.", nameof(category));
            }
            if (_categories.Count <= 2)
            {
                throw new InvalidOperationException("Product must have at least 2 categories.");
            }
            _categories.Remove(category);
        }
        public void updateCategory(Category category)
        {
            foreach (var c in _categories)
            {
                if (c._id == category._id)
                {
                    //c._name = category._name;//error
                    c.UpdateName(category._name);
                }
            }
        }
        public void updateCategoryList(List<Category> categories)
        {
            if (categories != null && categories.Count >= 2 && categories.Count <= 3)
            {
                foreach (var c in _categories)
                {
                    foreach (var w in categories)
                        if (c._id == w._id)
                        throw new InvalidOperationException("Product already has this category");
                }
                _categories.Clear();
                _categories.AddRange(categories);
            }
            else
                throw new Exception("Something went wrong");
        }
    }
}
