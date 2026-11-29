using Microsoft.AspNetCore.Mvc;
using PlateformeKaypic.Models;
using PlateformeKaypic.Repositories.interfaces;

namespace PlateformeKaypic.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TTeamSeasonsController : ControllerBase
    {
        private readonly ITeamSeasonRepository _repository;

        public TTeamSeasonsController(ITeamSeasonRepository repository)
        {
            _repository = repository;
        }

        // GET: api/TTeamSeasons
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var seasons = await _repository.GetAllAsync();
            return Ok(seasons);
        }

        // GET: api/TTeamSeasons/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var season = await _repository.GetByIdAsync(id);
            if (season == null) return NotFound();
            return Ok(season);
        }

        // POST: api/TTeamSeasons
        [HttpPost]
        public async Task<IActionResult> Create(TTeamSeason season)
        {
            if (string.IsNullOrWhiteSpace(season.TsChatKey))
                return BadRequest("TsChatKey is required.");

            var created = await _repository.AddAsync(season);
            return CreatedAtAction(nameof(GetById), new { id = created.TsId }, created);
        }


        // PUT: api/TTeamSeasons/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TTeamSeason season)
        {
            // Vérifie que la saison existe
            var existingSeason = await _repository.GetByIdAsync(id);
            if (existingSeason == null)
                return NotFound();

            // Met à jour uniquement les champs scalaires
            existingSeason.TsStatus = season.TsStatus;
            existingSeason.TsChatKey = season.TsChatKey;
            existingSeason.TsName = season.TsName;
            existingSeason.CreatedAt = season.CreatedAt;

            // Sauvegarde les modifications
            var updated = await _repository.UpdateAsync(existingSeason);
            return Ok(updated);
        }


        // DELETE: api/TTeamSeasons/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repository.DeleteAsync(id);
            return deleted ? Ok() : NotFound();
        }
    }
}
