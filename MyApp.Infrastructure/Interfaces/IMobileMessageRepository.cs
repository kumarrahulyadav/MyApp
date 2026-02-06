using MyApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyApp.Infrastructure.Interfaces
{
    public interface IMobileMessageRepository
    {
        Task AddMessageAsync(MobileMessage message);
    }
}
