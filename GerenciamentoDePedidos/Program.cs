using FluentValidation;
using FluentValidation.AspNetCore;
using GerenciamentoDePedidos.Application.Mappings;
using GerenciamentoDePedidos.Application.Services;
using GerenciamentoDePedidos.Infrastructure;
using GerenciamentoDePedidos.Middlewares;
using GerenciamentoDePedidos.Validators;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(opt => opt.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opt =>
    opt.UseInlineDefinitionsForEnums());

builder.Services.AddDbContext<PedidoDbContext>(opt =>
    opt.UseInMemoryDatabase("PedidosDb"));

builder.Services.AddAutoMapper(cfg => cfg.AddProfile<PedidoProfile>());

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CriarPedidoValidator>();

builder.Services.AddScoped<IPedidoService, PedidoService>();

builder.Services.AddCors(opt => opt.AddDefaultPolicy(policy =>
    policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExcecaoMiddleware>();
app.UseCors();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
