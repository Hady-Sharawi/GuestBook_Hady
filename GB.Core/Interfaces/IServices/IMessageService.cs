using GB.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace GB.Core.Interfaces.IServices
{
    public interface IMessageService
    {
        Task<IEnumerable<Message>> GetMessagesAsync(int recieverId);
        Task<IEnumerable<Message>> GetMessagesPaginatedAsync(int recieverId, int skip, int take);
        List<Message> GetMessagesSent(int recieverId);
        Task<IEnumerable<Message>> GetArchivedMessagesAsync(int recieverId);
        List<Message> GetUnSeenMessages(int recieverId);
        List<Message> GetMessagesByWord(int recieverId, string word);
        Task<Message> GetMessageById(int messageId);
        Message GetLatestMessage(int recieverId);
        Task<bool> AddMessageAsync(Message message);
        Task<bool> DeleteMessageAsync(int id);
        Task<bool> UpdateMessageAsync(Message message);
    }
}
