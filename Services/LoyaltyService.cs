using Microsoft.EntityFrameworkCore;
using VINTA_VIP_Module.Data;
using VINTA_VIP_Module.Models;

namespace VINTA_VIP_Module.Services
{
    public class LoyaltyService
    {
        private readonly AppDbContext _context;

        public LoyaltyService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<LoyaltySetting?> GetPointsConversion()
        {
            return await _context.LoyaltySettings.FirstOrDefaultAsync();
        }

        public async Task UpdatePointsConversion(decimal amount, int points)
        {
            var setting = await _context.LoyaltySettings.FirstOrDefaultAsync();
            if (setting == null)
            {
                setting = new LoyaltySetting
                {
                    Amount = amount,
                    EquivalentPoints = points,
                    UpdatedAt = DateTime.Now
                };
                _context.LoyaltySettings.Add(setting);
            }
            else
            {
                setting.Amount = amount;
                setting.EquivalentPoints = points;
                setting.UpdatedAt = DateTime.Now;
                _context.LoyaltySettings.Update(setting);
            }

            await _context.SaveChangesAsync();
        }

        public async Task<List<TierConfig>> GetAllTiers()
        {
            return await _context.TierConfigs.ToListAsync();
        }

        public async Task<TierConfig?> GetTierById(int id)
        {
            return await _context.TierConfigs.FindAsync(id);
        }

        public async Task UpdateTier(int id, string tierName, decimal creditLimit, decimal discountPercentage)
        {
            var tier = await _context.TierConfigs.FindAsync(id)
                ?? throw new InvalidOperationException($"Tier with ID {id} not found.");

            tier.TierName = tierName;
            tier.CreditLimit = creditLimit;
            tier.DiscountPercentage = discountPercentage;
            tier.UpdatedAt = DateTime.Now;

            _context.TierConfigs.Update(tier);
            await _context.SaveChangesAsync();
        }

        public async Task<List<CustomerLoyalty>> GetCustomerPoints()
        {
            return await _context.CustomerLoyalties.ToListAsync();
        }
    }
}
