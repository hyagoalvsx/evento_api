using eventos_api.Dtos;
using eventos_api.Services;
using Microsoft.AspNetCore.Mvc;

namespace eventos_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArtistaController(ArtistaService _service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var lista = await _service.FindAll();
            return Ok(lista);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var artista = await _service.FindById(id);
            if (artista is null)
                return NotFound(new { Mensagem = $"Artista {id} não encontrado" });
            return Ok(artista);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ArtistaDto data)
        {
            try
            {
                var artista = await _service.Create(data);
                return Created("", artista);
            }
            catch (Exception e)
            {
                return Problem(e.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] ArtistaDto data)
        {
            try
            {
                var artista = await _service.Update(id, data);
                if (artista is null)
                    return NotFound(new { Mensagem = $"Artista {id} não encontrado" });
                return Ok(artista);
            }
            catch (Exception e)
            {
                return Problem(e.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var removido = await _service.Delete(id);
                if (!removido)
                    return NotFound(new { Mensagem = $"Artista {id} não encontrado" });
                return NoContent();
            }
            catch (Exception e)
            {
                return Problem(e.Message);
            }
        }
    }
}