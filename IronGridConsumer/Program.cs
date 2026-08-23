

using Confluent.Kafka;
using IronGridConsumer.Data;
using IronGridConsumer.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

var config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", false)
    .Build();


string BOOTSTRAP_SERVER = config["Kafka:BootstrapServer"] ?? "localhost:9092";
string UAV_TOPIC = config["Kafka:Topics:UAV"] ?? "uav-topic";
string PERIMETER_SENSOR_TOPIC = config["Kafka:Topics:PerimeterSensor"] ?? "perimeter-sensor-topic";
string GROUP_ID = config["Kafka:GroupId"] ?? "iron-grid-group";


var services = new ServiceCollection();

services.AddDbContext<IronGridDbContext>(op =>
    op.UseMySql(config["MySql"],
    ServerVersion.AutoDetect(config["MySql"])));

services.AddScoped<EventConsumerService>();

var serviceProvider = services.BuildServiceProvider();
using var scope = serviceProvider.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<IronGridDbContext>();
    db.Database.EnsureCreated();

var consumerConfig = new ConsumerConfig
{
    BootstrapServers = BOOTSTRAP_SERVER,
    GroupId = GROUP_ID,
    AutoOffsetReset = AutoOffsetReset.Earliest,
    EnableAutoOffsetStore = false
};

var consumer = new ConsumerBuilder<Ignore, string>(consumerConfig).Build();


