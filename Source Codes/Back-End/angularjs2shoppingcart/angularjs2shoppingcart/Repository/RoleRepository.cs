using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using angularjs2shoppingcart.Models;

namespace angularjs2shoppingcart.Repository
{
    public class RoleRepository : IRoleRepository
    {
        private angularjs2shoppingcartEntities _angularjs2shoppingcartEntities = new angularjs2shoppingcartEntities();
        public List<Role> findAll()
        {
            return _angularjs2shoppingcartEntities.Roles.ToList();
        }
        public Role find(int id)
        {
            return _angularjs2shoppingcartEntities.Roles.Find(id);
        }

        public void create(Role role)
        {
            _angularjs2shoppingcartEntities.Roles.Add(role);
            _angularjs2shoppingcartEntities.SaveChanges();
        }

        public void delete(int id)
        {
            var role = _angularjs2shoppingcartEntities.Roles.Find(id);
            _angularjs2shoppingcartEntities.Roles.Remove(role);
            _angularjs2shoppingcartEntities.SaveChanges();
        }

        public void update(Role role)
        {
            _angularjs2shoppingcartEntities.Entry(role).State = System.Data.Entity.EntityState.Modified;
            _angularjs2shoppingcartEntities.SaveChanges();
        }

        public Role find(string name)
        {
            return _angularjs2shoppingcartEntities.Roles.SingleOrDefault(
                     r => r.Name.Equals(name));
        }

        public Role find(Role role)
        {
            return _angularjs2shoppingcartEntities.Roles.SingleOrDefault(
                r=>r.Name.Equals(role.Name)&& r.Status.Equals(role.Status)&& r.Id.Equals(role.Id));
        }

    }
}