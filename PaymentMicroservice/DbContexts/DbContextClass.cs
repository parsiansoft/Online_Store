using Microsoft.EntityFrameworkCore;
using PaymentMicroservice.Models;

namespace PaymentMicroservice.DbContexts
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
			modelBuilder.Entity<User_Cart>()
				.HasKey(x => x.CartId);

			modelBuilder.Entity<User_Purch>()
				.HasKey(x => x.PurchId);

			base.OnModelCreating(modelBuilder);
		}

		public DbSet<User_Cart>? User_Cart { get; set; }

		public DbSet<User_Purch>? User_Purch { get; set; }
	}
}
