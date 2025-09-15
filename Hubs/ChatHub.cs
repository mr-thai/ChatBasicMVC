using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

public class ChatHub : Hub
{
    public async Task SendMessage(string name, string content)
    {
        var message = new Message { Name = name, Content = content };
        ChatStorage.AddMessage(message);
        await Clients.All.SendAsync("ReceiveMessage", name, content);
    }
}