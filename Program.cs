using Advanced_TODO_list.Components;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Додаємо сервіси MudBlazor
builder.Services.AddMudServices();

// Додаємо підтримку Razor Components та інтерактивного серверного режиму
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Налаштування конвеєра запитів (HTTP pipeline)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();