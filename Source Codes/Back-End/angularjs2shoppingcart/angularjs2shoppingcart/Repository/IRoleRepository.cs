using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using angularjs2shoppingcart.Models;


namespace angularjs2shoppingcart.Repository
{
    public interface IRoleRepository
    {
        List<Role> findAll();
        Role find(int id);
        Role find(string name);
        void create(Role role);
        void delete(int id);
        void update(Role role);
    }
}
