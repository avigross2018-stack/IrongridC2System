



using Dumpify;
using IronGridProducer.Models;
using IronGridProducer.Services;
using Microsoft.Extensions.Configuration;

const string JSON_FILE_NAME = "field_reports.json";


var basePath = Directory.GetCurrentDirectory();
var inputDir = Path.Combine(basePath, "Input");

var jsonFile = Path.Combine(inputDir, JSON_FILE_NAME);

var config = new ConfigurationBuilder()
    .SetBasePath(basePath)
    .AddJsonFile("appsettings.json", false)
    .Build();


string BOOTSTRAP_SERVER = config["Kafka:BootstrapServer"] ?? "localhost:9092";
string UAV_TOPIC = config["Kafka:Topics:UAV"] ?? "uav-topic";
string PERIMETER_SENSOR_TOPIC = config["Kafka:Topics:PerimeterSensor"] ?? "perimeter-sensor-topic";


System.Console.WriteLine("Loading data from Json file...");
var dataHandler = new RawDataHandler();
var loadAllData = dataHandler.LoadDataFromJson<AssetLive>(jsonFile);

var uavList = dataHandler.FilterDataByType(loadAllData, "UAV");
var perimeterSensorList = dataHandler.FilterDataByType(loadAllData, "PerimeterSensor");


var producerService = new KafkaProducerService(BOOTSTRAP_SERVER);

foreach (var uav in uavList)
{
    await producerService.SendAsync(uav, UAV_TOPIC);
}

foreach (var sensor in perimeterSensorList)
{
    await producerService.SendAsync(sensor, PERIMETER_SENSOR_TOPIC);
}

producerService.Dispose();