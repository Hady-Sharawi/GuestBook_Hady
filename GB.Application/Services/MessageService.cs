using GB.Core.Interfaces.ICommon;
using GB.Core.Interfaces.IServices;
using GB.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace GB.Application.Services
{
    internal class MessageService : IMessageService
    {
        private readonly IUnitOfWork _unitOfWork;
        public MessageService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public Task<bool> AddMessageAsync(Message message)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteMessageAsync(Message message)
        {
            throw new NotImplementedException();
        }

        public Task<List<Message>> GetArchivedMessagesAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Message> GetLatestMessageAsync()
        {
            throw new NotImplementedException();
        }

        public Task<List<Message>> GetMessagesAsync()
        {
            throw new NotImplementedException();
        }

        public Task<List<Message>> GetMessagesByWordAsync()
        {
            throw new NotImplementedException();
        }

        public Task<List<Message>> GetMessagesSentAsync()
        {
            throw new NotImplementedException();
        }

        public Task<List<Message>> GetUnSeenMessagesAsync()
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateMessageAsync(Message message)
        {
            throw new NotImplementedException();
        }
    }
}
