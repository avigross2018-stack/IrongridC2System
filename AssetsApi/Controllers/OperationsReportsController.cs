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
    [Route("api/reports")]
    public class OperationsReportsController : ControllerBase
    {
        private readonly IAssetRepo _assetRepo;
        private readonly IUnitRepo _unitRepo;
        public OperationsReportsController(IAssetRepo assetRepo, IUnitRepo unitRepo)
        {
            _assetRepo = assetRepo;
            _unitRepo = unitRepo;
        }

        [HttpGet("critical-assets")]
        public async Task<ActionResult<IEnumerable<CriticalAsstetsDto>>> GetAllCriticalAssets()
        {
            return Ok(await _assetRepo.GetAllCriticalAssets());
        }

        [HttpGet("unit/{unitId}/assets")]
        public async Task<ActionResult<IEnumerable<GetUnitInfoByUnitId>>> GetUnitInfoById(int unitId)
        {
            var exist = await _assetRepo.GetUnitInfoByUd(unitId);
            if(exist == null)
                return NotFound();

            return Ok(exist);
        }

        [HttpGet("summary-by-unit")]
        public async Task<ActionResult<IEnumerable<GetSummaryByUnit>>> GetSummaryByUnit()
        {
            return Ok(await _unitRepo.GetSummaryByUnitsAsync());
        }
    }
}