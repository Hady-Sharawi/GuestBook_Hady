using GB.Core.Interfaces.ICommon;
using GB.Core.Interfaces.IServices;
using GB.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GB.Application.Services
{
    public class MessageService : IMessageService
    {
        private readonly IUnitOfWork _unitOfWork;
        public MessageService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<bool> AddMessageAsync(Message message)
        {
            try
            {
                await _unitOfWork.Messages.Add(message);
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public async Task<bool> DeleteMessageAsync(int id)
        {
            try
            {
                var message = await _unitOfWork.Messages.GetById(id);
                message.IsDeleted = true;
                bool isDeleted = await UpdateMessageAsync(message);
                if (isDeleted)
                    return true;
                else
                    return false;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public async Task<IEnumerable<Message>> GetArchivedMessagesAsync(int recieverId)
        {
            try
            {
                var messages = await _unitOfWork.Messages.GetAllAsync(x=>x.IsArchived == true);
                return messages;
            }
            catch (Exception e)
            {
                IEnumerable<Message> emptyMessages = new List<Message>();
                return emptyMessages;
            }
        }

        public Message GetLatestMessage(int recieverId)
        {
            try
            {
                var message = _unitOfWork.Messages.GetAllQueryable()
                    .Where(x => x.RecieverId == recieverId)
                    .OrderByDescending(x=>x.DateAdded)
                    .FirstOrDefault();
                return message;
            }
            catch (Exception e)
            {
                Message emptyMessage = new Message();
                return emptyMessage;
            }
        }

        public async Task<IEnumerable<Message>> GetMessagesAsync(int recieverId)
        {
            try
            {
                var messages = await _unitOfWork.Messages.GetAllAsync(x=>x.RecieverId == recieverId);
                return messages;
            }
            catch (Exception e)
            {
                IEnumerable<Message> emptyMessages = new List<Message>();
                return emptyMessages;
            }
        }
        public async Task<IEnumerable<Message>> GetMessagesPaginatedAsync(int recieverId, int skip, int take)
        {
            try
            {
                var messages = await _unitOfWork.Messages.GetAllAsync(x=>x.RecieverId == recieverId, skip, take);
                return messages;
            }
            catch (Exception e)
            {
                IEnumerable<Message> emptyMessages = new List<Message>();
                return emptyMessages;
            }
        }

        public List<Message> GetMessagesByWord(int recieverId, string word)
        {
            try
            {
                var messages = _unitOfWork.Messages.GetAllQueryable()
                    .Where(x => x.RecieverId == recieverId)
                    .Where(x=>x.MessageString.Contains(word)).ToList();
                return messages;
            }
            catch (Exception e)
            {
                List<Message> emptyMessages = new List<Message>();
                return emptyMessages;
            }
        }

        public List<Message> GetMessagesSent(int recieverId)
        {
            try
            {
                var messages = _unitOfWork.Messages.GetAllQueryable()
                    .Where(x => x.RecieverId == recieverId)
                    .Where(x => x.IsSent==true).ToList();
                return messages;
            }
            catch (Exception e)
            {
                List<Message> emptyMessages = new List<Message>();
                return emptyMessages;
            }
        }

        public List<Message> GetUnSeenMessages(int recieverId)
        {
            try
            {
                var messages = _unitOfWork.Messages.GetAllQueryable()
                    .Where(x => x.RecieverId == recieverId)
                    .Where(x => x.IsSeen == false).ToList();
                return messages;
            }
            catch (Exception e)
            {
                List<Message> emptyMessages = new List<Message>();
                return emptyMessages;
            }
        }

        public Task<bool> UpdateMessageAsync(Message message)
        {
            try
            {
                _unitOfWork.Messages.Update(message);
                return Task.FromResult(true);
            }
            catch (Exception e)
            {
                return Task.FromResult(false);
            }
        }
    }
}
