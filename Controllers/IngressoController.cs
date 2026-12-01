using eventos_api.Dtos;
using eventos_api.Services;
using Microsoft.AspNetCore.Mvc;

namespace eventos_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IngressoController(IngressoService _service) : ControllerBase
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
            var ingresso = await _service.FindById(id);
            if (ingresso is null)
                return NotFound(new { Mensagem = $"Ingresso {id} não encontrado" });
            return Ok(ingresso);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] IngressoDto data)
        {
            try
            {
                var ingresso = await _service.Create(data);
                return Created("", ingresso);
            }
            catch (Exception e)
            {
                return Problem(e.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] IngressoDto data)
        {
            try
            {
                var ingresso = await _service.Update(id, data);
                if (ingresso is null)
                    return NotFound(new { Mensagem = $"Ingresso {id} não encontrado" });
                return Ok(ingresso);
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
                    return NotFound(new { Mensagem = $"Ingresso {id} não encontrado" });
                return NoContent();
            }
            catch (Exception e)
            {
                return Problem(e.Message);
            }
        }
    }
}