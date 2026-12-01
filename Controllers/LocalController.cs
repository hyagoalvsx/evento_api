using eventos_api.Dtos;
using eventos_api.Services;
using Microsoft.AspNetCore.Mvc;

namespace eventos_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LocalController(LocalService _service) : ControllerBase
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
            var local = await _service.FindById(id);
            if (local is null)
                return NotFound(new { Mensagem = $"Local {id} não encontrado" });
            return Ok(local);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] LocalDto data)
        {
            try
            {
                var local = await _service.Create(data);
                return Created("", local);
            }
            catch (Exception e)
            {
                return Problem(e.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] LocalDto data)
        {
            try
            {
                var local = await _service.Update(id, data);
                if (local is null)
                    return NotFound(new { Mensagem = $"Local {id} não encontrado" });
                return Ok(local);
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
                    return NotFound(new { Mensagem = $"Local {id} não encontrado" });
                return NoContent();
            }
            catch (Exception e)
            {
                return Problem(e.Message);
            }
        }
    }
}