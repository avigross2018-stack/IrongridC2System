using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using AssetsApi.DTOs;
using AssetsApi.Repos;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;

namespace AssetsApi.Controllers
{
    [ApiController]
    [Route("api/assets-status")]
    public class AssetsStatusController : ControllerBase
    {
        private readonly IAssetRepo _assetRepo;
        private readonly IDatabase _redis;
        public AssetsStatusController(IAssetRepo assetRepo, IConnectionMultiplexer muxer)
        {
            _assetRepo = assetRepo;
            _redis = muxer.GetDatabase();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AllAssetsInfoDto>>> GetAllAssetsinfo()
        {
            return Ok(await _assetRepo.GetAllAssetsInfo());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AllAssetsInfoDto>> GetAssetInfoById(int id)
        {
            string json;
            var watch = Stopwatch.StartNew();
            var keyName = $"asset-status:{id}";
            json = await _redis.StringGetAsync(keyName);
            // System.Console.WriteLine($"FROM REDIS{json}");

            if (string.IsNullOrEmpty(json))
            {
                var exist = await _assetRepo.GetAllAssetInfoById(id);
                json = JsonSerializer.Serialize(exist);
                // System.Console.WriteLine($"FROM SQL{json}");
                var setTask = _redis.StringSetAsync(keyName, json);
                var expireTask = _redis.KeyExpireAsync(keyName, TimeSpan.FromMinutes(5));
                await Task.WhenAll(setTask, expireTask);
                
            }
            var result = JsonSerializer.Deserialize<AllAssetsInfoDto>(json);
            watch.Stop();
            if(result == null)
                    return NotFound();

            return Ok(result);
        }

        [HttpGet("status")]
        public async Task<ActionResult<IEnumerable<AllAssetsInfoDto>>> FilterAsseteByStatus([FromQuery]string status)
        {
            return Ok(await _assetRepo.FilterAssetsByStatus(status));
        }
    }
}