using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using angularjs2shoppingcart.Models;
namespace angularjs2shoppingcart.Repository
{
    public interface ICategoryRepository
    {
        List<Category> findAll();
        
        List<Category> findParent();
        Category find(int id);
        Category find(string name);
        void create(Category category);
        void delete(int id);
        void update(Category category);
    }
}
