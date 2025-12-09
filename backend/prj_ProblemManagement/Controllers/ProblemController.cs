using Microsoft.AspNetCore.Mvc;
using prj_ProblemManagement.Models;
using prj_ProblemManagement.Repositories;

namespace prj_ProblemManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProblemController : ControllerBase
    {
        private readonly ProblemRepository _repo;

        public ProblemController(ProblemRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _repo.GetAllAsync();
            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null)
                return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProblemDto model)
        {
            if (string.IsNullOrEmpty(model.ProblemId))
                return BadRequest("ProblemId is required");

            model.Status = model.Status ?? "Pending";

            await _repo.CreateAsync(model);

            return Ok(new { message = "Created" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, ProblemDto model)
        {
            model.ProblemId = id;
            await _repo.UpdateAsync(model);
            return Ok(new { message = "Updated" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _repo.DeleteAsync(id);
            return Ok(new { message = "Deleted" });
        }
    }
}
