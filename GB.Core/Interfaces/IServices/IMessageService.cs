using GB.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace GB.Core.Interfaces.IServices
{
    public interface IMessageService
    {
        Task<List<Message>> GetMessagesAsync();
        Task<List<Message>> GetMessagesSentAsync();
        Task<List<Message>> GetArchivedMessagesAsync();
        Task<List<Message>> GetUnSeenMessagesAsync();
        Task<List<Message>> GetMessagesByWordAsync();
        Task<Message> GetLatestMessageAsync();
        Task<bool> AddMessageAsync(Message message);
        Task<bool> DeleteMessageAsync(Message message);
        Task<bool> UpdateMessageAsync(Message message);
    }
}
