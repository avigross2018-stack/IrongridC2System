using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AssetsApi.DTOs;
using AssetsApi.Repos;
using Microsoft.AspNetCore.Mvc;

namespace AssetsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssetsController : ControllerBase
    {
        private readonly IAssetRepo _assetRepo;
        public AssetsController(IAssetRepo assetRepo)
        {
            _assetRepo = assetRepo;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AssetByIdDto>> GetAssetById(int id)
        {
            var exist = await _assetRepo.GetAssetByIdAsync(id);
            if(exist == null)
                return NotFound();

            return Ok(exist);
        }
    }
}