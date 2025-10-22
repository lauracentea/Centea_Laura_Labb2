using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Centea_Laura_Labb2.Data;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddDbContext<Centea_Laura_Labb2Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Centea_Laura_Labb2Context") ?? throw new InvalidOperationException("Connection string 'Centea_Laura_Labb2Context' not found.")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
