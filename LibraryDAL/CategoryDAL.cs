using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryDAL
{
    public class CategoryDAL
    {
        public List<Category> GetAll()
        {
            try
            {
                using LibraryContext ctx = new();
                return ctx.Categories.ToList();
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
                return new List<Category>();
            }
        }

        public void AddNew(Category c)
        {
            using LibraryContext ctx = new();
            ctx.Categories.Add(c);
            ctx.SaveChanges();
        }
    }
}