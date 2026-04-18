using FoodConnect.Application.Interfaces;
using FoodConnect.Application.Interfaces.Repositories;
using FoodConnect.Shared.DTOs;

namespace FoodConnect.Application.Services;

public class CoinService : ICoinService
{
    private readonly ICoinRepository _coinRepository;

    public CoinService(ICoinRepository coinRepository)
    {
        _coinRepository = coinRepository;
    }

    public async Task<ApiResponse<decimal>> GetUserCoinsAsync(int userId)
    {
        var coin = await _coinRepository.GetByUserIdAsync(userId);
        return new ApiResponse<decimal>
        {
            Success = true,
            Data = coin?.Balance ?? 0
        };
    }

    public async Task<ApiResponse<decimal>> GetTotalAdminCoinsAsync()
    {
        var total = await _coinRepository.GetTotalAdminCoinsAsync();
        return new ApiResponse<decimal>
        {
            Success = true,
            Data = total
        };
    }

    public async Task<ApiResponse<bool>> UpdateCoinsAsync(int userId, decimal amount)
    {
        var response = new ApiResponse<bool>();

        var coin = await _coinRepository.GetByUserIdAsync(userId);
        if (coin == null)
        {
            response.Success = false;
            response.Message = "Coin account not found";
            return response;
        }

        coin.Balance += amount;
        coin.UpdatedAt = DateTime.UtcNow;
        await _coinRepository.UpdateAsync(coin);

        response.Success = true;
        response.Message = "Coins updated successfully";
        response.Data = true;

        return response;
    }
}

