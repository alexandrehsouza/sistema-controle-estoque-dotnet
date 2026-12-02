using Estoque.Application;
using Estoque.Domain.Interfaces;
using Estoque.Infrastructure;
using Microsoft.EntityFrameworkCore;
System.Globalization.CultureInfo.DefaultThreadCurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<EstoqueDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("Estoque")));
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();
builder.Services.AddScoped<CategoriaService>();
builder.Services.AddScoped<ProdutoService>();
var app = builder.Build();

if (app.Configuration.GetValue<bool>("seed-demo"))
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<EstoqueDbContext>();
    var (categorias, produtos) = await DadosDemonstrativos.CarregarAsync(db);
    Console.WriteLine($"Dados demonstrativos: {categorias} categoria(s) e {produtos} produto(s) inserido(s).");
    return;
}

if (!app.Environment.IsDevelopment()) app.UseExceptionHandler("/Home/Erro");
app.UseStaticFiles();
app.UseRouting();
app.MapControllers();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
