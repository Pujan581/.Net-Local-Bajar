using LocalBazar.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LocalBazar.Controllers
{
    [Authorize] // chat गर्न user login हुनुपर्छ
    public class ChatController : Controller
    {
        public IActionResult Index(int receiverId, string receiverName)
        {
            var vm = new ChatViewModel
            {
                ReceiverId = receiverId,
                ReceiverName = receiverName
            };
            return View(vm);
        }
    }
}