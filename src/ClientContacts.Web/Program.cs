using ClientContacts.Web.Data;
using ClientContacts.Web.Services;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Every POST/PUT/DELETE must carry a valid antiforgery token (blocks cross-site request forgery).
// Forms send it as a hidden field; the AJAX calls send it in this header.
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddAntiforgery(options => options.HeaderName = "RequestVerificationToken");

// Data access. The factory only holds the connection string, so one instance is shared (singleton).
// Repositories and services get a fresh instance per HTTP request (scoped).
builder.Services.AddSingleton<ISqlConnectionFactory, SqlConnectionFactory>();
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IContactRepository, ContactRepository>();
builder.Services.AddScoped<IClientContactRepository, ClientContactRepository>();

// Business rules.
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IContactService, ContactService>();
builder.Services.AddScoped<ILinkService, LinkService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.MapStaticAssets();

// Clients and Contacts use attribute routes ([Route] on the controller); this route serves /Home/Error.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller}/{action}/{id?}")
    .WithStaticAssets();

app.Run();
