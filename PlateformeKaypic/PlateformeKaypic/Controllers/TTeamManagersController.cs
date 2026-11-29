using Microsoft.AspNetCore.Mvc;
using PlateformeKaypic.Models;
using PlateformeKaypic.Repositories.interfaces;

namespace PlateformeKaypic.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TTeamManagersController : ControllerBase
    {
        private readonly ITeamManagerRepository _repository;

        public TTeamManagersController(ITeamManagerRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _repository.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var manager = await _repository.GetByIdAsync(id);
            return manager == null ? NotFound() : Ok(manager);
        }

        [HttpPost]
        public async Task<IActionResult> Create(TTeamManager manager)
        {
            var created = await _repository.AddAsync(manager);
            return CreatedAtAction(nameof(GetById), new { id = created.TmId }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TTeamManager manager)
        {
            // Vérifie que l'ID de l'URL correspond à l'ID du body
            if (id != manager.TmId)
                return BadRequest("URL id and body tmId must match.");

            // Tente la mise à jour via le repository
            var updated = await _repository.UpdateAsync(manager);

            if (updated == null)
            {
                // Si aucun manager trouvé pour cet ID
                return NotFound($"TeamManager with ID {id} not found.");
            }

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
