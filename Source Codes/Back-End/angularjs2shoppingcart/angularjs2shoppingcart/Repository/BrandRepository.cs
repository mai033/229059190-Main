using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using angularjs2shoppingcart.Models;
namespace angularjs2shoppingcart.Repository
{
    public class BrandRepository : IBrandRepository
    {
        private angularjs2shoppingcartEntities angularjs2shoppingcartEntities = new angularjs2shoppingcartEntities();

        public void create(Brand brand)
        {
            angularjs2shoppingcartEntities.Brands.Add(brand);
            angularjs2shoppingcartEntities.SaveChanges();
        }

        public void delete(int id)
        {
            var brand = angularjs2shoppingcartEntities.Brands.Find(id);
            angularjs2shoppingcartEntities.Brands.Remove(brand);
            angularjs2shoppingcartEntities.SaveChanges();
        }

        public Brand find(string name)
        {
            return angularjs2shoppingcartEntities.Brands.SingleOrDefault(
                  b => b.Name.Equals(name));
        }

        public Brand find(int id)
        {
            return angularjs2shoppingcartEntities.Brands.Find(id);
        }

        public List<Brand> findAll()
        {
            return angularjs2shoppingcartEntities.Brands.ToList();
        }

    

        public void update(Brand brand)
        {
            var existingEntity = angularjs2shoppingcartEntities.Brands.SingleOrDefault(e => e.Id == brand.Id);
            if (brand != null)
            {
                var attachedEntry = angularjs2shoppingcartEntities.Entry(existingEntity);
                attachedEntry.CurrentValues.SetValues(brand);
            }
            else
            { 
                angularjs2shoppingcartEntities.Entry(brand).State = EntityState.Modified; // This should attach entity
            }
            angularjs2shoppingcartEntities.SaveChanges();
        }
    }
}