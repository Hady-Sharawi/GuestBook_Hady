using GB.Core.Models;
using GB.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using GB.Core.Interfaces.IServices;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using GB.WebAPI.ViewModels;
using GB.Core.Interfaces.ICommon;
using AutoMapper;

namespace GB.WebAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    //[Authorize(Roles = "GuestBookUser")]
    public class MessageController : ControllerBase
    {
        private readonly UserManager<ExtendedUser> _userManager;
        private readonly IMessageService _messageService;
        private readonly IUnitOfWork _unitOfWork;

        private readonly IApplicationUserService _applicationUserService;
        public MessageController(
            IUnitOfWork unitOfWork,
            IApplicationUserService applicationUserService,
                                UserManager<ExtendedUser> userManager,
                              IMessageService messageService
            )
        {
            _userManager = userManager;
            _messageService = messageService;
            _applicationUserService = applicationUserService;
            _unitOfWork = unitOfWork;
        }
        [HttpGet]
        [Route("GetAllMessages")]
        public async Task<IActionResult> GetUserMessages()
        {
            var currentUserName = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(currentUserName))
                return NotFound("User Not Found");
            var user = await _userManager.FindByNameAsync(currentUserName);

            if (user == null)
            {
                return NotFound("User Not Found");
            }
            var messages = await _messageService.GetMessagesAsync(user.ApplicationUserId);
            List<MessageOutputVM> messageOutputList = new List<MessageOutputVM>();
            foreach (var message in messages)
            {
                ApplicationUser sender = await _applicationUserService.GetUserByIdAsync(message.SenderId);
                
                MessageOutputVM messageOutputVM = new MessageOutputVM();
                messageOutputVM.MessageId = message.Id;
                messageOutputVM.Message = message.MessageString;
                messageOutputVM.SenderUserName = GetIdentityUserById(message.SenderId).UserName;
                messageOutputVM.SenderFullName = sender.FullName;
                messageOutputList.Add(messageOutputVM);
            }
            return Ok(new { messageOutputList });
        }
        [HttpGet]
        [Route("GetMessage/{messageId}")]
        public async Task<IActionResult> GetMessage(int messageId)
        {
            var currentUserName = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(currentUserName))
                return NotFound("User Not Found");
            var user = await _userManager.FindByNameAsync(currentUserName);

            if (user == null)
                return NotFound("User Not Found");

            var message = await _messageService.GetMessageById(messageId);

            if (message == null)
                return NotFound("Message NOT Found");

            ApplicationUser sender = await _applicationUserService.GetUserByIdAsync(message.SenderId);
            var senderUser = GetIdentityUserById(message.SenderId);
            if (senderUser == null)
                return NotFound("Message Sender NOT Found");

            MessageOutputVM messageOutputVM = new MessageOutputVM();
            messageOutputVM.MessageId = message.Id;
            messageOutputVM.Message = message.MessageString;
            messageOutputVM.SenderUserName = senderUser.UserName;
            messageOutputVM.SenderFullName = sender.FullName;

            return Ok(new { messageOutputVM });
        }
        [HttpDelete]
        [Route("DeleteMessage/{messageId}")]
        public async Task<IActionResult> DeleteMessage(int messageId)
        {
            var currentUserName = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(currentUserName))
                return NotFound("User Not Found");
            var user = await _userManager.FindByNameAsync(currentUserName);

            if (user == null)
            {
                return NotFound("User Not Found");
            }
            var message = await _messageService.GetMessageById(messageId);
            if (user.ApplicationUserId != message.SenderId)
                return Unauthorized("Only Message Sender Can Delete message");

            var isDeleted = await _messageService.DeleteMessageAsync(messageId);
            _unitOfWork.SaveChanges();
            if (isDeleted)
                return Ok("Message Deleted");
            else
                return BadRequest("Message NOT Deleted");
        }
        [HttpPost]
        [Route("EditMessage")]
        public async Task<IActionResult> EditMessage([FromForm] MessageUpdateVM model)
        {
            var currentUserName = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(currentUserName))
                return NotFound("User Not Found");
            var user = await _userManager.FindByNameAsync(currentUserName);

            if (user == null)
            {
                return NotFound("User Not Found");
            }
            var message = await _messageService.GetMessageById(model.MessageId);

            if(message == null)
                return BadRequest("Message Not Found");

            if (user.ApplicationUserId != message.SenderId) 
                return Unauthorized("Only Message Sender Can Edit");

            message.MessageString = model.Message;
            var isUpdated = await _messageService.UpdateMessageAsync(message);
            _unitOfWork.SaveChanges();
            if (isUpdated)
                return Ok("Message Updated");
            else
                return BadRequest("Message NOT Updated");
        }

        [HttpPost]
        [Route("SendMessage")]
        public async Task<IActionResult> SendMessage([FromForm] MessageInputVM messageInput )
        {
            var currentUserName = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(currentUserName))
                return NotFound("User Not Found");

           
            ApplicationUser sender = await GetAppUserByUserName(currentUserName);
            if (sender == null)
            {
                return NotFound("User Not Found");
            }
            ApplicationUser reciever = await GetAppUserByUserName(messageInput.RecieverUserName);
            if (reciever == null)
            {
                return NotFound("Message Reciever Not Found");
            }

            Message msg = new Message();
            msg.DateAdded = DateTime.Now;
            msg.MessageString = messageInput.MessageString;
            msg.SenderId = sender.Id;
            msg.RecieverId = reciever.Id;
            bool isMessageSent = await _messageService.AddMessageAsync(msg);
            _unitOfWork.SaveChanges();
            if (isMessageSent)
                return Ok("Message Sent");
            else
                return BadRequest("Message NOT Sent");
        }

        private async Task<ApplicationUser> GetAppUserByUserName(string userName)
        {
            try
            {
             var user = await _userManager.FindByNameAsync(userName);
                ApplicationUser applicationUser = await _applicationUserService.GetUserByIdAsync(user.ApplicationUserId);
                if (user==null)
                    return null;
                else
                    return applicationUser;
            }
            catch (Exception)
            {
                return null;
            }
        }
        private ExtendedUser GetIdentityUserById(int id)
        {
            try
            {
                var senderUser =  _userManager.Users.FirstOrDefault(x => x.ApplicationUserId == id);
                if (senderUser == null)
                    return null;
                else
                    return senderUser;
            }
            catch (Exception)
            {
                return null;
            }
        }

    }
}
