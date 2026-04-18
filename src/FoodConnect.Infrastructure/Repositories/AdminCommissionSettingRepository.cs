using FoodConnect.Application.Interfaces.Repositories;
using FoodConnect.Domain.Entities;
using FoodConnect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FoodConnect.Infrastructure.Repositories;

public class AdminCommissionSettingRepository : Repository<AdminCommissionSetting>, IAdminCommissionSettingRepository
{
    public AdminCommissionSettingRepository(FoodConnectDbContext context) : base(context)
    {
    }

    public async Task<AdminCommissionSetting> GetOrCreateAsync()
    {
        await EnsureTableExistsAsync();

        var setting = await _dbSet.FirstOrDefaultAsync();
        if (setting != null)
        {
            return setting;
        }

        setting = new AdminCommissionSetting
        {
            IsEnabled = true,
            UpdatedAt = DateTime.UtcNow
        };
        await _dbSet.AddAsync(setting);
        await _context.SaveChangesAsync();
        return setting;
    }

    private async Task EnsureTableExistsAsync()
    {
        const string sql = """
                           IF OBJECT_ID(N'[AdminCommissionSettings]', N'U') IS NULL
                           BEGIN
                               CREATE TABLE [AdminCommissionSettings](
                                   [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                                   [IsEnabled] BIT NOT NULL,
                                   [UpdatedAt] DATETIME2 NOT NULL
                               );
                           END
                           """;

        await _context.Database.ExecuteSqlRawAsync(sql);
    }

    public async Task<bool> IsEnabledAsync()
    {
        var setting = await GetOrCreateAsync();
        return setting.IsEnabled;
    }

    public async Task<AdminCommissionSetting> SetStatusAsync(bool isEnabled)
    {
        var setting = await GetOrCreateAsync();
        setting.IsEnabled = isEnabled;
        setting.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return setting;
    }
}

