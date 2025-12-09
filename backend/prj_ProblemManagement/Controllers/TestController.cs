using Microsoft.AspNetCore.Mvc;
using prj_ProblemManagement.Repositories;

namespace prj_ProblemManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly TestRepository _repo;

        public TestController(TestRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("sysdate")]
        public async Task<IActionResult> GetSysdate()
        {
            var result = await _repo.GetSysdateAsync();
            return Ok(new { OracleTime = result });
        }
    }
}
