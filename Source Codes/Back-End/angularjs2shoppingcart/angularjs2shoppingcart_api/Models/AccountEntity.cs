using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace angularjs2shoppingcart_api.Models
{

    public class AccountEntity
    {
        [JsonProperty(PropertyName = "id")]
        public int id { get; set; }

        [JsonProperty(PropertyName = "username")]
        public string username { get; set; }

        [JsonProperty(PropertyName = "password")]
        public string password { get; set; }

        [JsonProperty(PropertyName = "fullName")]
        public string fullName { get; set; }

        [JsonProperty(PropertyName = "email")]
        public string Email { get; set; }

    }
}