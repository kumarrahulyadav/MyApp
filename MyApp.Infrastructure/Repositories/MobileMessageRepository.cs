using MyApp.Domain.Entities;
using MyApp.Infrastructure.Data;
using MyApp.Infrastructure.Interfaces;

namespace MyApp.Infrastructure.Repositories
{

    public class MobileMessageRepository : IMobileMessageRepository
    {
        private readonly AppDbContext _context;

        public MobileMessageRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddMessageAsync(MobileMessage message)
        {
            _context.MobileMessages.Add(message);
            await _context.SaveChangesAsync();
        }
    }

}
