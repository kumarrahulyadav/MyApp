using MyApp.Application.DTOs;

namespace MyApp.Application.Interfaces
{
    public interface ICustomerService
    {
        Task<List<CustomerResponseDto>> GetCustomersAsync();
        Task<CustomerResponseDto?> GetCustomerAsync(int id);
        Task CreateAsync(CreateCustomerDto dto);
        Task UpdateAsync(int id, CreateCustomerDto dto);
        Task DeleteAsync(int id);
    }
}
