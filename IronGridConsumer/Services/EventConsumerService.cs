using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using IronGridConsumer.Data;
using IronGridConsumer.Models;
using Microsoft.EntityFrameworkCore;

namespace IronGridConsumer.Services
{
    public class EventConsumerService
    {
        private readonly IronGridDbContext _dbContext;
        public EventConsumerService(IronGridDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> ProcessUavAsync(string uavString)
        {
            try
            {
                var uavObj = JsonSerializer.Deserialize<AssetLiveKafka>(uavString);
                if(uavObj == null)
                {
                    System.Console.WriteLine("FAILED: When Serialized UAV");
                    return false;
                }

                string status = "";
                bool verified = true;

                if(int.TryParse(uavObj.RawValue, out int result))
                {
                    if(result >= 0 && result <= 19)
                        status = "Warning";
            
                    if(result >= 20 && result <= 100)
                        status = "Stable";

                    else
                    {
                        status = "Warning";
                        verified = false;
                    }
                }
                else
                {
                    status = "Warning";
                    verified = false;
                }

                var finalObj = new AssetLive
                {
                    AssetId = uavObj.AssetId,
                    AssetType = uavObj.AssetType,
                    RawValue = uavObj.RawValue,
                    ProcessedStatus = status,
                    IsVerified = verified,
                    LastUpdate = DateTime.UtcNow
                };

                var existAssetId = await _dbContext.AssetLiveStatus
                        .FirstOrDefaultAsync(a => a.AssetId == uavObj.AssetId);
                if(existAssetId == null)
                {
                    _dbContext.AssetLiveStatus.Add(finalObj);
                    await _dbContext.SaveChangesAsync();
                    System.Console.WriteLine($"ADDED: New UAV Added, ID={finalObj.AssetId}");
                    return true;
                }
                else
                {
                    _dbContext.AssetLiveStatus
                        .Where(a => a.AssetId == existAssetId.AssetId)
                        .Select(a => new AssetLive
                        {
                            AssetId = finalObj.AssetId,
                            AssetType = finalObj.AssetType,
                            RawValue = finalObj.RawValue,
                            ProcessedStatus = finalObj.ProcessedStatus,
                            IsVerified = finalObj.IsVerified,
                            LastUpdate = DateTime.UtcNow
                        });

                    
                    await _dbContext.SaveChangesAsync();
                    System.Console.WriteLine($"UPDATED: Update UAV ID={uavObj.AssetId}");
                    return true;
                }
            }
            catch(Exception ex)
            {
                System.Console.WriteLine($"ERROR: Failed to Add/Update UAV, {ex}");
                return false;
            }
        }

        public async Task<bool> ProcessSensorAsync(string sensorString)
        {
            try
            {
                var sensorObj = JsonSerializer.Deserialize<AssetLiveKafka>(sensorString);
                if(sensorObj == null)
                {
                    System.Console.WriteLine("FAILED: When Serialized PerimeterSensor");
                    return false;
                }

                var rawValue = "";
                string status = "";
                bool verified = true;
                string[] validGood = ["Good", "GOOD", "good", "gud"];
                string[] validBad = ["Bad", "BAD", "bad", "bed"];
                if (validGood.Contains(sensorObj.RawValue))
                {
                    rawValue = "Good";
                    status = "Stable";
                    verified = true;
                }else 
                if (validBad.Contains(sensorObj.RawValue))
                {
                    rawValue = "Bad";
                    status = "Warning";
                    verified = true;
                }
                else
                {
                    rawValue = sensorObj.RawValue;
                    status = "Warning";
                    verified = false;
                }

                var finalObj = new AssetLive
                {
                    AssetId = sensorObj.AssetId,
                    AssetType = sensorObj.AssetType,
                    RawValue = rawValue,
                    ProcessedStatus = status,
                    IsVerified = verified,
                    LastUpdate = DateTime.UtcNow
                };

                var existAssetId = await _dbContext.AssetLiveStatus
                        .FirstOrDefaultAsync(a => a.AssetId == finalObj.AssetId);

                if(existAssetId == null)
                {
                    _dbContext.AssetLiveStatus.Add(finalObj);
                    await _dbContext.SaveChangesAsync();
                    System.Console.WriteLine($"ADDED: New Sensor Added, ID={finalObj.AssetId}");
                    return true;
                }
                else
                {
                    _dbContext.AssetLiveStatus
                        .Where(a => a.AssetId == existAssetId.AssetId)
                        .Select(a => new AssetLive
                        {
                            AssetId = finalObj.AssetId,
                            AssetType = finalObj.AssetType,
                            RawValue = finalObj.RawValue,
                            ProcessedStatus = finalObj.ProcessedStatus,
                            IsVerified = finalObj.IsVerified,
                            LastUpdate = DateTime.UtcNow
                        });

                    
                    await _dbContext.SaveChangesAsync();
                    System.Console.WriteLine($"UPDATED: Update Sensor ID={finalObj.AssetId}");
                    return true;
                }
            }
            catch(Exception ex)
            {
                System.Console.WriteLine($"ERROR: Failed to Add/Update Sensor, {ex}");
                return false;
            }
        }
    }
}