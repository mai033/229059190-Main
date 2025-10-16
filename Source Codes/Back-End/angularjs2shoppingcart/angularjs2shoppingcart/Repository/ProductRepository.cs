using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using angularjs2shoppingcart.Models;
using System.Data.Entity;

namespace angularjs2shoppingcart.Repository
{
    public class ProductRepository : IProductRepository
    {
        private angularjs2shoppingcartEntities angularjs2shoppingcartEntities = new angularjs2shoppingcartEntities();

        public void create(Product product)
        {
            angularjs2shoppingcartEntities.Products.Add(product);
            angularjs2shoppingcartEntities.SaveChanges();
        }

        public void delete(int id)
        {
            var product = angularjs2shoppingcartEntities.Products.Find(id);
            angularjs2shoppingcartEntities.Products.Remove(product);
            angularjs2shoppingcartEntities.SaveChanges();
        }

        public Product find(int id)
        {
            return angularjs2shoppingcartEntities.Products.Find(id);
        }
        public Product find(string name)
        {
            return angularjs2shoppingcartEntities.Products.SingleOrDefault(
                               p => p.Name.Equals(name));
        }


        public List<Product> findAll()
        {
            return angularjs2shoppingcartEntities.Products.ToList();

        }

        public List<Product> findByCate(int id)
        {
            return angularjs2shoppingcartEntities.Products.Where(p => p.CategoryId == id).ToList();
        }

        public void update(Product product)
        {
            var existingEntity = angularjs2shoppingcartEntities.Products.SingleOrDefault(e => e.Id == product.Id);
            if (product != null)
            {
                var attachedEntry = angularjs2shoppingcartEntities.Entry(existingEntity);
                attachedEntry.CurrentValues.SetValues(product);
            }
            else
            {
                angularjs2shoppingcartEntities.Entry(product).State = EntityState.Modified; // This should attach entity
            }
            angularjs2shoppingcartEntities.SaveChanges();
        }
    }
}