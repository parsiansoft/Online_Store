using Microsoft.EntityFrameworkCore;
using ProductMicroservice.Models;

namespace ProductMicroservice.DbContexts
{
    public class DbContextClass : DbContext
    {
        protected readonly IConfiguration Configuration;
        public DbContextClass(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection"));
        }

        public DbSet<Product>? Products { get; set; }
		public DbSet<Category>? Category { get; set; }

		//protected override void OnModelCreating(ModelBuilder modelBuilder)
		//{
		//	modelBuilder.Entity<Category>().HasData(
		//	new Category
		//	{
		//		Id = 1,
		//		Name = "Notebook",
		//		Description = "Laptop Tools",
		//	},
		//	new Category
		//	{
		//		Id = 2,
		//		Name = "PCs",
		//		Description = "PC Tools",
		//	},
		//	new Category
		//	{
		//		Id = 3,
		//		Name = "Mobile",
		//		Description = "Mobile Tools",
		//	}
		//	);
		//}

	}

}
