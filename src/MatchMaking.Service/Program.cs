using MatchMaking.Domain;
using MatchMaking.Domain.DTO;
using MatchMaking.Infra;
using MatchMaking.Infra.Core.Kafka;
using MatchMaking.Infra.Domain;
using MatchMaking.Service.Consumers;
using MatchMaking.Service.Endpoints;

var builder = WebApplication.CreateBuilder(args);

#region Services registrar

builder.Services.AddSingleton<IMatchingService, MatchingService>();

builder.Services.AddSingleton<IMatchRequester, KafkaMatchRequester>();
builder.Services.AddKafkaProducer<MatchRequestMessage>(
    builder.Configuration.Parse<KafkaProducerSettings>("Kafka:MatchRequest"));

builder.Services.AddKafkaConsumer<MatchCompleteConsumer, MatchCompleteMessage>(
    builder.Configuration.Parse<KafkaConsumerSettings>("Kafka:MatchComplete"));

#endregion

var app = builder.Build();

#region Configuration

app.UseHttpsRedirection();
app.MapMatchEndpoints();

#endregion

app.Run();