using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using angularjs2shoppingcart.Models;
using System.Data.Entity;

namespace angularjs2shoppingcart.Repository
{
    public class KeysRepository : IKeysRepository
    {
        private angularjs2shoppingcartEntities _angularjs2shoppingcartEntities = new angularjs2shoppingcartEntities();


        public void delete(int id)
        {
            var key = _angularjs2shoppingcartEntities.Keys.Find(id);
            _angularjs2shoppingcartEntities.Keys.Remove(key);
            _angularjs2shoppingcartEntities.SaveChanges();
        }

      

        public void create(Key key)
        {
            _angularjs2shoppingcartEntities.Keys.Add(key);
            _angularjs2shoppingcartEntities.SaveChanges();
        }

       

        public void update(Key key)
        {
            var existingEntity = _angularjs2shoppingcartEntities.Keys.SingleOrDefault(e => e.Id == key.Id);
            if (key != null)
            {
                var attachedEntry = _angularjs2shoppingcartEntities.Entry(existingEntity);
                attachedEntry.CurrentValues.SetValues(key);
            }
            else
            {
                _angularjs2shoppingcartEntities.Entry(key).State = EntityState.Modified; // This should attach entity
            }
            _angularjs2shoppingcartEntities.SaveChanges();
        }

        public Key find(int id)
        {
            return _angularjs2shoppingcartEntities.Keys.Find(id);
        }

        public List<Key> findAll()
        {
            return _angularjs2shoppingcartEntities.Keys.ToList();
        }
    }
}