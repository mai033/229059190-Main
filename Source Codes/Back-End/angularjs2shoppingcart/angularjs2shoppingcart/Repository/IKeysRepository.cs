using System.Collections.Generic;
using angularjs2shoppingcart.Models;

namespace angularjs2shoppingcart.Repository
{
    public interface IKeysRepository
    {
        void create(Key key);
        void delete(int id);
        Key find(int id);
        List<Key> findAll();
        void update(Key key);
    }
}