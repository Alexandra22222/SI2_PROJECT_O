using SI2_project_management.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseSetting("UseBrowserLink", "false");


// 🔹 Dodaj servise
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// 🔹 Ovde pozovi AddRazorRuntimeCompilation PRE Build()
builder.Services
    .AddRazorPages()
    .AddRazorRuntimeCompilation(); // opcioni parametar options.FileProviders.Clear() možeš izostaviti

var app = builder.Build();

// 🔹 Konfiguracija HTTP pipeline-a
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapRazorPages();

app.Run();

