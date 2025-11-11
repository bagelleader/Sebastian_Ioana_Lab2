using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Sebastian_Ioana_Lab2.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Contextul aplicației (Books, Authors, etc.)
builder.Services.AddDbContext<Sebastian_Ioana_Lab2Context>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("Sebastian_Ioana_Lab2Context")
        ?? throw new InvalidOperationException("Connection string 'Sebastian_Ioana_Lab2Context' not found.")
    ));

// Contextul pentru Identity (LibraryIdentityContext) - folosește al doilea connection string
builder.Services.AddDbContext<LibraryIdentityContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("LibraryIdentityContextConnection")
        ?? throw new InvalidOperationException("Connection string 'LibraryIdentityContextConnection' not found.")
    ));

// Configurarea Identity, cu stocare în LibraryIdentityContext
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
        options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<LibraryIdentityContext>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();   // important: întâi autentificare
app.UseAuthorization();   // apoi autorizare

app.MapRazorPages();

app.Run();
