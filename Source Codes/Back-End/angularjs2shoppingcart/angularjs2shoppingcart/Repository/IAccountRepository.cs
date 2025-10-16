using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using angularjs2shoppingcart.Models;
namespace angularjs2shoppingcart.Repository
{
    public interface IAccountRepository 
    {
        List<Account> findAll();
        Account find(int id);
        Account find(string username);
        Account findpass(string username,string password);
        Account login(string username, string password);
        void create(Account accounts);
        void delete(int id);
        void update(Account account);
    }
}
