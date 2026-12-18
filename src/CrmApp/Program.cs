using CrmApp;
using CrmApp.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped<ICrmService, CrmService>();
builder.Services.AddScoped<INoteService, NoteService>();
builder.Services.AddScoped(_ => new PriceCalculator(new Dictionary<string, IDiscountRule>
{
    ["Premium"] = new PremiumDiscountRule(),
    ["VIP"] = new VipDiscountRule()
}));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
