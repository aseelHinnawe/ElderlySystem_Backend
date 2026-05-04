using Elderly_System.BLL.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Elderly_System.PL.Area.Sponsor.Controller
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Sponsor")]
    //[Authorize(Roles = "FirstSponsor,SecondSponsor")]
    public class MatchingController : ControllerBase
    {
        private readonly IMatchingService _service;

        public MatchingController(IMatchingService service)
        {
            _service = service;
        }

        [HttpGet("{elderlyId}")]
        public async Task<IActionResult> GetMatching(int elderlyId)
        {
            var result = await _service.GetMatchingDataAsync(elderlyId);

            if (result == null)
                return NotFound(new { message = "No data found" });

            return Ok(result);
        }
    }
}
