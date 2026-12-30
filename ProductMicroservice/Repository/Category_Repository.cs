using ProductMicroservice.DbContexts;
using ProductMicroservice.Models;
using ProductMicroservice.Repository.Interface;
using System.Collections;
using System.Collections.Generic;

namespace ProductMicroservice.Repository
{
    public class Category_Repository : ICategory_Repository
	{
        private readonly DbContextClass _dbContext;

        public Category_Repository(DbContextClass dbContext)
        {
            _dbContext = dbContext;
        }
        public IEnumerable<Category> GetCategoryList()
        {
            return _dbContext.Category.ToList();
        }
        public Category GetCategoryById(int id)
        {
            return _dbContext.Category.Where(x => x.CategoryId == id).FirstOrDefault();
        }

        public Category GetCategoryByName(string category)
        {
			Category tmp_mycato = new Category();

            foreach (Category mycato in _dbContext.Category)
            {
                if (mycato.CategoryName.ToLower() == category.ToLower())
                {
                    tmp_mycato = mycato;
                    break;
                }
            }

            return tmp_mycato;
        }


		public Category AddCategory(Category category)
        {
            var result = _dbContext.Category.Add(category);
            _dbContext.SaveChanges();
            return result.Entity;
        }

        public Category UpdateCategory(Category category)
        {
            var result = _dbContext.Category.Update(category);
            _dbContext.SaveChanges();
            return result.Entity;
        }
        public bool DeleteCategory(int id)
        {
            var filteredData = _dbContext.Category.Where(x => x.CategoryId == id).FirstOrDefault();
            var result = _dbContext.Remove(filteredData);
            _dbContext.SaveChanges();
            return result != null ? true : false;
        }
    }
}
