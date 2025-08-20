using MatchMaking.Domain;
using MatchMaking.Domain.DTO;
using MatchMaking.Infra;
using MatchMaking.Infra.Core.Kafka;
using MatchMaking.Infra.Core.Redis;
using MatchMaking.Infra.Domain;
using MatchMaking.Worker;
using MatchMaking.Worker.Consumers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IMatchingCompletingService, MatchingCompletingService>();
builder.Services.AddScoped<IUsersMatchingStore, RedisUsersMatchingStore>();

builder.Services.AddKafkaConsumer<MatchRequestConsumer, MatchRequestMessage>(
    builder.Configuration.Parse<KafkaConsumerSettings>("Kafka:MatchRequest"));

builder.Services.AddSingleton<IMatchCompleter, KafkaMatchCompleter>();
builder.Services.AddKafkaProducer<MatchCompleteMessage>(
    builder.Configuration.Parse<KafkaProducerSettings>("Kafka:MatchComplete"));

builder.Services.AddRedisManager(builder.Configuration["Redis:ConnectionString"]!);
builder.Services.AddSingleton(new RedisUsersMatchingStore.Settings { UsersCount = builder.Configuration.ParseInt("UsersCount") });

var app = builder.Build();

app.Run();