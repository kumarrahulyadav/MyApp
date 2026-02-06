using MyApp.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyApp.Application.Interfaces
{
    public interface IMobileMessageService
    {
        Task SaveMessage(string message);

    }
}
