using Microsoft.EntityFrameworkCore;
using PizzariaSenaiMVC.Contexts;
using PizzariaSenaiMVC.Interfaces;
using PizzariaSenaiMVC.Repositories;
using PizzariaSenaiMVC.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuração dos serviços (Injeção de Dependência)
// Adiciona o suporte ao padrão MVC (Controllers + Views)
builder.Services.AddControllersWithViews();

// Registra o DbContext do Entity Framework Core, configurado para usar
// SQL Server com a connection string "ConexaoPizzaria" do appsettings.json.
// Este projeto NÃO usa Migrations: o banco já é criado manualmente através
// do script em Database/bdpizzaria_sqlserver.sql.
string connectionString = builder.Configuration.GetConnectionString("ConexaoPizzaria")
    ?? throw new InvalidOperationException("Connection string 'ConexaoPizzaria' não encontrada em appsettings.json.");

builder.Services.AddDbContext<PizzariaContext>(options =>
    options.UseSqlServer(connectionString));

// Registra a camada de Repository (Repositories/PizzaRepository.cs)
// AddScoped: uma instância nova por requisição HTTP, alinhada ao ciclo de
// vida do próprio DbContext (que também é Scoped por padrão no AddDbContext).
builder.Services.AddScoped<IPizzaRepository, PizzaRepository>();

// Registra a camada de Service (Services/PizzaService.cs), que aplica as
// regras de negócio antes de delegar ao Repository.
builder.Services.AddScoped<IPizzaService, PizzaService>();

// Registra a sessão, usada para guardar o estado de "usuário logado" entre requisições
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// 2. Configuração do pipeline HTTP (Middlewares)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Erro");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Permite servir arquivos da pasta wwwroot (css, js, imagens)

app.UseRouting();

app.UseSession(); // Habilita o uso de Session nos Controllers

app.UseAuthorization();

// 3. Definição da rota padrão do MVC
// Por padrão, o sistema abre na Home (página inicial da pizzaria)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
