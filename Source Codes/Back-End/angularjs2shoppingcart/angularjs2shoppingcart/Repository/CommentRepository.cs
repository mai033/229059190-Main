using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using angularjs2shoppingcart.Models;
using System.Data.Entity;

namespace angularjs2shoppingcart.Repository
{
    public class CommentRepository : ICommentRepitory
    {
        private angularjs2shoppingcartEntities _angularjs2shoppingcartEntities = new angularjs2shoppingcartEntities();
        public List<Comment> findAll()
        {
            return _angularjs2shoppingcartEntities.Comments.ToList();
        }
    }
      
}