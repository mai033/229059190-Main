using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using angularjs2shoppingcart.Models;
using System.Data.Entity;

namespace angularjs2shoppingcart.Repository
{
    public class SettingRepository : ISettingRepository
    {
        private angularjs2shoppingcartEntities angularjs2shoppingcartEntities = new angularjs2shoppingcartEntities();
 
    

        public void update(Setting setting)
        {
            angularjs2shoppingcartEntities.Entry(setting).State = EntityState.Modified;
            angularjs2shoppingcartEntities.SaveChanges();
        }
    

      
        public Setting find(string key)
        {
            return angularjs2shoppingcartEntities.Settings.SingleOrDefault(
                     s => s.Key.Equals(key));
        }

        public List<Setting> findGroup(string name)
        {
            return angularjs2shoppingcartEntities.Settings.Where(s => s.Group == name).ToList();
        }
    }
}