using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using angularjs2shoppingcart.Models;


namespace angularjs2shoppingcart.Repository
{
    public interface ISettingRepository
    {

        List<Setting> findGroup(string name);
        Setting find(string key);
        void update(Setting setting);
    }
}
