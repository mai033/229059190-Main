using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using angularjs2shoppingcart.Models;
namespace angularjs2shoppingcart.Repository
{
    public interface IPageRepository

    {
        List<Page> findAll();
        Page find(int id);
        Page find(string name);
        void create(Page page);
        void update(Page page);
        void delete(int id);
    }
}
