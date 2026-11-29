using Microsoft.AspNetCore.Mvc;
using PlateformeKaypic.Models;
using PlateformeKaypic.Repositories;

namespace PlateformeKaypic.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TPlayersController : ControllerBase
    {
        private readonly PlayerRepository _repository;

        public TPlayersController(PlayerRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _repository.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var player = await _repository.GetByIdAsync(id);
            return player == null ? NotFound() : Ok(player);
        }

        [HttpPost]
        public async Task<IActionResult> Create(TPlayer player)
        {
            var created = await _repository.AddAsync(player);
            return CreatedAtAction(nameof(GetById), new { id = created.PlayerId }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TPlayer player)
        {
            if (id != player.PlayerId) return BadRequest();
            var updated = await _repository.UpdateAsync(player);
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repository.DeleteAsync(id);
            return deleted ? Ok() : NotFound();
        }
    }
}
