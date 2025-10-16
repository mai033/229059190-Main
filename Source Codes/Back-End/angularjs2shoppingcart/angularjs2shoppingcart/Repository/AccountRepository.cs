using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using angularjs2shoppingcart.Models;
namespace angularjs2shoppingcart.Repository
{
    public class AccountRepository : IAccountRepository
    {
        private angularjs2shoppingcartEntities _angularjs2shoppingcartEntities = new angularjs2shoppingcartEntities();

        public void create(Account account)
        {
            _angularjs2shoppingcartEntities.Accounts.Add(account);
            _angularjs2shoppingcartEntities.SaveChanges();
        }

        public void delete(int id)
        {
            var account = _angularjs2shoppingcartEntities.Accounts.Find(id);
            _angularjs2shoppingcartEntities.Accounts.Remove(account);
            _angularjs2shoppingcartEntities.SaveChanges();
        }

        public Account find(string username)
        {

            return _angularjs2shoppingcartEntities.Accounts.SingleOrDefault(
                   acc => acc.Username.Equals(username));
        }

        public Account find(int id)
        {
            return _angularjs2shoppingcartEntities.Accounts.Find(id);
        }

        public List<Account> findAll()
        {
            return _angularjs2shoppingcartEntities.Accounts.ToList();
        }

        public Account findpass(string username, string password)
        {
            return this._angularjs2shoppingcartEntities.Accounts.Where(acc => acc.Username.Equals(username)).SingleOrDefault(
                  acc => acc.Password.Equals(password));
        }

        public Account login(string username, string password)
        {
            return this._angularjs2shoppingcartEntities.Accounts.SingleOrDefault(
                   acc => acc.Username.Equals(username) && acc.Password.Equals(password));
        }

        public void update(Account account)
        {
            var existingEntity = _angularjs2shoppingcartEntities.Accounts.SingleOrDefault(e => e.Username == account.Username);
            if (account != null)
            {
                var attachedEntry = _angularjs2shoppingcartEntities.Entry(existingEntity);
                attachedEntry.CurrentValues.SetValues(account);
            }
            else
            { 
                _angularjs2shoppingcartEntities.Entry(account).State = EntityState.Modified; // This should attach entity
            }
            _angularjs2shoppingcartEntities.SaveChanges();
        }
    }
}