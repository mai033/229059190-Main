using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using angularjs2shoppingcart.Models;
using System.Data.Entity;
namespace angularjs2shoppingcart.Repository
{
    public class PageRepository : IPageRepository
    {
        private angularjs2shoppingcartEntities _angularjs2shoppingcartEntities = new angularjs2shoppingcartEntities();
        public void create(Page page)
        {
            _angularjs2shoppingcartEntities.Pages.Add(page);
            _angularjs2shoppingcartEntities.SaveChanges();
        }

        public void delete(int id)
        {
            var page = _angularjs2shoppingcartEntities.Pages.Find(id);
            _angularjs2shoppingcartEntities.Pages.Remove(page);
            _angularjs2shoppingcartEntities.SaveChanges();
        }

        public Page find(string name)
        {
            return _angularjs2shoppingcartEntities.Pages.SingleOrDefault(
                    p => p.Name.Equals(name));
        }

        public Page find(int id)
        {
            return _angularjs2shoppingcartEntities.Pages.Find(id);
        }

        public List<Page> findAll()
        {
            return _angularjs2shoppingcartEntities.Pages.ToList();
        }

        public void update(Page page)
        {
            _angularjs2shoppingcartEntities.Entry(page).State = System.Data.Entity.EntityState.Modified;
            _angularjs2shoppingcartEntities.SaveChanges();
        }
    }
}