using AutoMapper;
using MyApp.Application.DTOs;
using MyApp.Application.Interfaces;
using MyApp.Domain.Entities;
using MyApp.Infrastructure.Interfaces;

namespace MyApp.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;
        private readonly IMapper _mapper;

        public CustomerService(ICustomerRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<CustomerResponseDto>> GetCustomersAsync()
        {
            var customers = await _repository.GetAllAsync();
            return _mapper.Map<List<CustomerResponseDto>>(customers);
        }

        public async Task<CustomerResponseDto?> GetCustomerAsync(int id)
        {
            var customer = await _repository.GetByIdAsync(id);
            return customer == null ? null : _mapper.Map<CustomerResponseDto>(customer);
        }

        public async Task CreateAsync(CreateCustomerDto dto)
        {
            var customer = _mapper.Map<Customer>(dto);
            await _repository.AddAsync(customer);
        }

        public async Task UpdateAsync(int id, CreateCustomerDto dto)
        {
            var customer = await _repository.GetByIdAsync(id)
                ?? throw new Exception("Customer not found");

            customer.Name = dto.Name;
            customer.Email = dto.Email;
            customer.Role = dto.Role;

            await _repository.UpdateAsync(customer);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
