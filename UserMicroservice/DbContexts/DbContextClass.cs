using Microsoft.EntityFrameworkCore;
using UserMicroservice.Models;

namespace UserMicroservice.DbContexts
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

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<User>()
				.HasKey(x => x.UserId);


			base.OnModelCreating(modelBuilder);
		}

		public DbSet<User>? Users { get; set; }

	}
}
