using Kolosium.DTOs;

namespace Kolosium.Services;

public interface IDbService
{

    Task CreateCustomerAsync(CreateCustomerDto dto);
    Task<GetCustomerDto> GetPurchasesForCustomerAsync(int id);
}