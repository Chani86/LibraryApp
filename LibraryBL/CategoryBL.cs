using System.Collections.Generic;
using LibraryDAL;

namespace LibraryBL
{
    public class CategoryBL
    {
        public List<Category> GetAll()
        {
            return new CategoryDAL().GetAll();
        }

        public void AddNew(Category c)
        {
            new CategoryDAL().AddNew(c);
        }
    }
}