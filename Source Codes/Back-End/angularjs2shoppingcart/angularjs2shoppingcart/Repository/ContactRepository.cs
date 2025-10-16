using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using angularjs2shoppingcart.Models;
using System.Data.Entity;

namespace angularjs2shoppingcart.Repository
{
    public class ContactRepository : IContactRepository
    {
        private angularjs2shoppingcartEntities _angularjs2shoppingcartEntities = new angularjs2shoppingcartEntities();
        public List<Contact> findAll()
        {
            return _angularjs2shoppingcartEntities.Contacts.ToList();
        }
    }
      
}