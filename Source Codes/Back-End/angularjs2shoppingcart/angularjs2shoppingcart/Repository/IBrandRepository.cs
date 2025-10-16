using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using angularjs2shoppingcart.Models;
namespace angularjs2shoppingcart.Repository
{
    public interface IBrandRepository 
    {
        List<Brand> findAll();
        Brand find(int id);
        Brand find(string name);
        void create(Brand brand);
        void delete(int id);
        void update(Brand brand);
    }
}
