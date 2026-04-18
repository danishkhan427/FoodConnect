using FoodConnect.Domain.Entities;

namespace FoodConnect.Application.Interfaces.Repositories;

public interface IAdminCommissionSettingRepository : IRepository<AdminCommissionSetting>
{
    Task<AdminCommissionSetting> GetOrCreateAsync();
    Task<bool> IsEnabledAsync();
    Task<AdminCommissionSetting> SetStatusAsync(bool isEnabled);
}

