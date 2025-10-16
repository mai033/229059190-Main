using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace angularjs2shoppingcart.Models
{
    public class SettingMetadata
    {
        public string Key { get; set; }
        public string Value { get; set; }
        [DisplayFormat(ConvertEmptyStringToNull = false)]

        public string Description { get; set; }
        public string Group { get; set; }
    }
   
    [MetadataType(typeof(SettingMetadata))]
    public partial class Setting
    {

    }
}