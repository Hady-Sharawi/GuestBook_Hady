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

        private readonly IApplicationUserService _applicationUserService;
        public MessageController(
            //IMapper mapper,
            IApplicationUserService applicationUserService,
                                UserManager<ExtendedUser> userManager,
                              IMessageService messageService
            )
        {
            _userManager = userManager;
            _messageService = messageService;
            _applicationUserService = applicationUserService;
            //_mapper = mapper;
        }
        [HttpGet]
        [Route("GetAllMessages")]
        public async Task<IActionResult> GetUserMessages()
        {
            var currentUserName = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(currentUserName))
                return NotFound();
            var user = await _userManager.FindByNameAsync(currentUserName);

            if (user == null)
            {
                return NotFound();
            }
            var messages = await _messageService.GetMessagesAsync(user.ApplicationUserId);
            List<MessageOutputVM> messageOutputList = new List<MessageOutputVM>();
            foreach (var message in messages)
            {
                ApplicationUser sender = await _applicationUserService.GetUserByIdAsync(message.SenderId);
                MessageOutputVM messageOutputVM = new MessageOutputVM();

                messageOutputVM.MessageId = message.Id;
                messageOutputVM.Message = message.MessageString;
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
                return NotFound();
            var user = await _userManager.FindByNameAsync(currentUserName);

            if (user == null)
            {
                return NotFound();
            }
            var message = await _messageService.GetMessageById(messageId);
            if (message == null)
            {
                return NotFound();
            }

            ApplicationUser sender = await _applicationUserService.GetUserByIdAsync(message.SenderId);
            MessageOutputVM messageOutputVM = new MessageOutputVM();

            messageOutputVM.MessageId = message.Id;
            messageOutputVM.Message = message.MessageString;
            messageOutputVM.SenderFullName = sender.FullName;

            return Ok(new { messageOutputVM });
        }
        [HttpDelete]
        [Route("DeleteMessage/{messageId}")]
        public async Task<IActionResult> DeleteMessage(int messageId)
        {
            var currentUserName = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(currentUserName))
                return NotFound();
            var user = await _userManager.FindByNameAsync(currentUserName);

            if (user == null)
            {
                return NotFound();
            }
            var message = await _messageService.GetMessageById(messageId);
            if (user.ApplicationUserId != message.SenderId)
                return Unauthorized();

            var isDeleted = await _messageService.DeleteMessageAsync(messageId);
            if (isDeleted)
                return Ok("Message Deleted");
            else
                return BadRequest();
        }
        [HttpPost]
        [Route("EditMessage")]
        public async Task<IActionResult> EditMessage([FromForm] MessageUpdateVM model)
        {
            var currentUserName = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(currentUserName))
                return NotFound();
            var user = await _userManager.FindByNameAsync(currentUserName);

            if (user == null)
            {
                return NotFound();
            }
            var message = await _messageService.GetMessageById(model.MessageId);

            if (user.ApplicationUserId != message.SenderId) 
                return Unauthorized();

            message.MessageString = model.Message;
            var isUpdated = await _messageService.UpdateMessageAsync(message);
            if (isUpdated)
                return Ok("Message Updated");
            else
                return BadRequest();
        }

        [HttpPost]
        [Route("SendMessage")]
        public async Task<IActionResult> SendMessage([FromForm] MessageInputVM messageInput )
        {
            var currentUserName = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(currentUserName))
                return NotFound();

           
            ApplicationUser sender = await GetAppUserByUserName(currentUserName);
            ApplicationUser reciever = await GetAppUserByUserName(messageInput.RecieverUserName); 

            if (reciever == null)
            {
                return NotFound();
            }

            Message msg = new Message();
            msg.DateAdded = DateTime.Now;
            msg.MessageString = messageInput.MessageString;
            msg.SenderId = sender.Id;
            msg.RecieverId = reciever.Id;
            var messages = await _messageService.AddMessageAsync(msg);
            return Ok(new { messages });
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
        //private async Task<ApplicationUser> GetUserNameById(int id)
        //{
        //    try
        //    {
        //        var user = await _userManager.FindByNameAsync(userName);
        //        ApplicationUser applicationUser = await _applicationUserService.GetUserByIdAsync(id);
        //        if (user == null)
        //            return null;
        //        else
        //            return applicationUser;
        //    }
        //    catch (Exception)
        //    {
        //        return null;
        //    }
        //}

    }
}
