using CustomerConnections.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CustomerConnections.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GridPlanningController : ControllerBase
    {
        private readonly DataContext _context;

        public GridPlanningController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> NewApplications()
        {
            return Ok(await _context.Planners.ToListAsync());
        }
    }
}
