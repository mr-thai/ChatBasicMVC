using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using chatsever.Models;

namespace chatsever.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        var messages = ChatStorage.GetMessages();
        return View(messages);
    }
}
