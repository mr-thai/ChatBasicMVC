// New-NetFirewallRule -DisplayName "ChatApp" -Direction Inbound -Protocol TCP -LocalPort 5000 -Action Allow

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}
app.UseStaticFiles();
app.UseRouting();

// route mặc định trỏ tới Home/Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapHub<ChatHub>("/chatHub");

// đặt đường dẫn file chat.json ở root của app
ChatStorage.FilePath = Path.Combine(app.Environment.ContentRootPath, "chat.json");

app.Run();