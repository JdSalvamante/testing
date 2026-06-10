using Microsoft.EntityFrameworkCore;
using VINTA_VIP_Module.Models;

namespace VINTA_VIP_Module.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Admin> Admins { get; set; }
        public DbSet<LoyaltySetting> LoyaltySettings { get; set; }
        public DbSet<TierConfig> TierConfigs { get; set; }
        public DbSet<CustomerLoyalty> CustomerLoyalties { get; set; }
    }
}
