using MyApp.Application.Interfaces;
using MyApp.Domain.Entities;
using MyApp.Infrastructure.Interfaces;

namespace MyApp.Application.Services
{
   
    public class MobileMessageService : IMobileMessageService
    {
        private readonly IMobileMessageRepository _repository;

        public MobileMessageService(IMobileMessageRepository repository)
        {
            _repository = repository;
        }

        public async Task SaveMessage(string message)
        {
            var mobileMessage = new MobileMessage
            {
                Message = message,
                ReceivedAt = DateTime.Now
            };

            await _repository.AddMessageAsync(mobileMessage);
        }
    }

}
