using ProductMicroservice.Models;

namespace ProductMicroservice.Repository.Interface
{
    public interface ICategory_Repository
	{
        public IEnumerable<Category> GetCategoryList();

        public Category GetCategoryById(int id);

        public Category GetCategoryByName(string category);

		public Category AddCategory(Category category);

        public Category UpdateCategory(Category category);

        public bool DeleteCategory(int id);

    }
}
