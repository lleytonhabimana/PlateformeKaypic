using Microsoft.AspNetCore.Mvc;
using PlateformeKaypic.Models;
using PlateformeKaypic.Repositories;
using PlateformeKaypic.Repositories.interfaces;

namespace PlateformeKaypic.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TMessagingPersonasController : ControllerBase
    {
        private readonly IMessagingPersonaRepository _repository;

        public TMessagingPersonasController(IMessagingPersonaRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _repository.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var persona = await _repository.GetByIdAsync(id);
            return persona == null ? NotFound() : Ok(persona);
        }

        [HttpPost]
        public async Task<IActionResult> Create(TMessagingPersona persona)
        {
            var created = await _repository.AddAsync(persona);
            return CreatedAtAction(nameof(GetById), new { id = created.MpId }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TMessagingPersona persona)
        {
            if (id != persona.MpId) return BadRequest();
            var updated = await _repository.UpdateAsync(persona);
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
