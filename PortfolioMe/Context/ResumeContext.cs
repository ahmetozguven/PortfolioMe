using Microsoft.EntityFrameworkCore;
using PortfolioMe.Entities;

namespace PortfolioMe.Context
{
    public class ResumeContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=31.186.11.164;initial catalog=PortfolioMe;User=Afmeyan;Password=Af@7901920;TrustServerCertificate=true");
        }
        public DbSet<About> Abouts { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Experience> Experiences { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Portfolio> Portfolios { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Testimonial> Testimonials { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<AppUser> AppUsers { get; set; }

    }
}
