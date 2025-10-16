using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using angularjs2shoppingcart.Models;
namespace angularjs2shoppingcart.Repository
{
    public interface IProductRepository

    {
        List<Product> findByCate(int id);
        List<Product> findAll();
        Product find(int id);
        Product find(string name);
        void create(Product product);
        void update(Product product);
        void delete(int id);
    }
}
