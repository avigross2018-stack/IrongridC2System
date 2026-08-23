

using Confluent.Kafka;
using IronGridConsumer.Data;
using IronGridConsumer.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
System.Console.WriteLine("1");
var config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", false)
    .Build();


string BOOTSTRAP_SERVER = config["Kafka:BootstrapServer"] ?? "localhost:9092";
string UAV_TOPIC = config["Kafka:Topics:UAV"] ?? "uav-topic";
string PERIMETER_SENSOR_TOPIC = config["Kafka:Topics:PerimeterSensor"] ?? "perimeter-sensor-topic";
string GROUP_ID = config["Kafka:GroupId"] ?? "iron-grid-group";

System.Console.WriteLine("2");
var services = new ServiceCollection();
System.Console.WriteLine("3");
services.AddDbContext<IronGridDbContext>(op =>
    op.UseMySql(config["MySql"],
    ServerVersion.AutoDetect(config["MySql"])));
System.Console.WriteLine("4");
services.AddScoped<EventConsumerService>();


System.Console.WriteLine("Creating Database...");
var serviceProvider = services.BuildServiceProvider();
using (var scope = serviceProvider.CreateScope())
{
    System.Console.WriteLine("5");
    var db = scope.ServiceProvider.GetRequiredService<IronGridDbContext>();
    System.Console.WriteLine("6");
    db.Database.EnsureCreated();
    System.Console.WriteLine("7");
}

System.Console.WriteLine("Database Created.");

var consumerConfig = new ConsumerConfig
{
    BootstrapServers = BOOTSTRAP_SERVER,
    GroupId = GROUP_ID,
    AutoOffsetReset = AutoOffsetReset.Earliest,
    EnableAutoOffsetStore = false
};

var consumer = new ConsumerBuilder<Ignore, string>(consumerConfig).Build();

string[] topics = [UAV_TOPIC, PERIMETER_SENSOR_TOPIC];


System.Console.WriteLine("RUNNING: Press Ctrl+C to Exit...");
consumer.Subscribe(topics);
while (true)
{
    var result = consumer.Consume(TimeSpan.FromSeconds(1));
    if(result == null || result.Message?.Value == null)
    {
        System.Console.WriteLine($"FAILED: Cannot consume");
        continue;
    }

    services.AddScoped<EventConsumerService>();
    using var provider = serviceProvider.CreateScope();
    var process = provider.ServiceProvider.GetRequiredService<EventConsumerService>();
    
    if(result.Topic == UAV_TOPIC)
    {
        if(await process.ProcessUavAsync(result.Message.Value))
        {
            consumer.Commit(result);
            System.Console.WriteLine($"ADDED: To MySql UAV {result.Message.Value}");
        }
    }
    if(result.Topic == PERIMETER_SENSOR_TOPIC)
    {
        if(await process.ProcessSensorAsync(result.Message.Value))
        {
            consumer.Commit(result);
            System.Console.WriteLine($"ADDED: To MySql Sensor {result.Message.Value}");
        }
    }
}

consumer.Close();
