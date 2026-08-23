using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace IronGridProducer.Services
{
    public class RawDataHandler
    {
        public List<T> LoadDataFromJson<T>(string filePath)
        {
            string jsonString = File.ReadAllText(filePath);
            var jsonListObj = JsonSerializer.Deserialize<List<T>>(jsonString) ?? [];
            return jsonListObj;
        }
    }
}