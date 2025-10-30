using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Добавляем поддержку сессий
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".lab8.session";
    options.IdleTimeout = TimeSpan.FromMinutes(10);
});

var app = builder.Build();

app.UseSession();
app.UseStaticFiles();

// Главная страница
app.MapGet("/", async context =>
{
    context.Response.ContentType = "text/html";
    await context.Response.SendFileAsync("Pages/index.html");
});

// Установить значение в сессии
app.MapPost("/set-session", async context =>
{
    var form = await context.Request.ReadFormAsync();
    string value = form["sessionValue"];
    context.Session.SetString("SessionData", value);
    await context.Response.WriteAsync("Session value saved");
});

// Получить значение из сессии
app.MapGet("/get-session", context =>
{
    string value = context.Session.GetString("SessionData") ?? "Session empty";
    return context.Response.WriteAsync(value);
});

// Установить cookie
app.MapPost("/set-cookie", async context =>
{
    var form = await context.Request.ReadFormAsync();
    string value = form["cookieValue"];
    context.Response.Cookies.Append("ClientCookie", value);
    await context.Response.WriteAsync("Cookie saved");
});

// Получить cookie
app.MapGet("/get-cookie", context =>
{
    string value = context.Request.Cookies["ClientCookie"] ?? "Cookie empty";
    return context.Response.WriteAsync(value);
});

app.Run();

