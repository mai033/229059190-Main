using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using angularjs2shoppingcart.Models;
using System.Data.Entity;

namespace angularjs2shoppingcart.Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        private angularjs2shoppingcartEntities angularjs2shoppingcartEntities = new angularjs2shoppingcartEntities();
        public List<Category> findAll()
        {
            return angularjs2shoppingcartEntities.Categories.ToList();
        }

        public void update(Category category)
        {
            angularjs2shoppingcartEntities.Entry(category).State = System.Data.Entity.EntityState.Modified;
            angularjs2shoppingcartEntities.SaveChanges();
        }
        public Category find(int id)
        {
            return angularjs2shoppingcartEntities.Categories.Find(id);
        }
        public List<Category> findParent()
        {
            return angularjs2shoppingcartEntities.Categories.Where(c => c.ParentId == null).ToList();
        }

        public void create(Category category)
        {
            angularjs2shoppingcartEntities.Categories.Add(category);
            angularjs2shoppingcartEntities.SaveChanges();
        }

        public void delete(int id)
        {
            var category = angularjs2shoppingcartEntities.Categories.Find(id);
            angularjs2shoppingcartEntities.Categories.Remove(category);
            angularjs2shoppingcartEntities.SaveChanges();
        }

  

        public Category find(string name)
        {
            return angularjs2shoppingcartEntities.Categories.SingleOrDefault(
                                           p => p.Name.Equals(name));
        }

        
    }
}