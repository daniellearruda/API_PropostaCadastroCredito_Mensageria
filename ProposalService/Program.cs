using MassTransit;
using Microsoft.EntityFrameworkCore;
using ProposalService.Consumers;
using ProposalService.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuração do banco de dados (LocalDB)
builder.Services.AddDbContext<ProposalDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// Configuração do MassTransit com RabbitMQ
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<ClientCreatedConsumer>();
    x.UsingRabbitMq((ctx, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("user");
            h.Password("password");
        });

        cfg.ReceiveEndpoint("proposal-service-queue", e =>
        {
            e.ConfigureConsumer<ClientCreatedConsumer>(ctx);
            e.UseMessageRetry(r => r.Exponential(3, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(2)));
        });
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

app.Run();
