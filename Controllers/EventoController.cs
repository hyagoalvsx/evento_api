using eventos_api.Dtos;
using eventos_api.Services;
using Microsoft.AspNetCore.Mvc;

namespace eventos_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventoController(EventoService _service) : ControllerBase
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
            var evento = await _service.FindById(id);
            if (evento is null)
                return NotFound(new { Mensagem = $"Evento {id} não encontrado" });
            return Ok(evento);
        }

        [HttpGet("{id}/ingressos")]
        public async Task<IActionResult> GetIngressos(int id)
        {
            var ingressos = await _service.GetAllIngressosByEventoId(id);
            return Ok(ingressos);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] EventoDto data)
        {
            try
            {
                var evento = await _service.Create(data);
                return Created("", evento);
            }
            catch (Exception e)
            {
                return Problem(e.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] EventoDto data)
        {
            try
            {
                var evento = await _service.Update(id, data);
                if (evento is null)
                    return NotFound(new { Mensagem = $"Evento {id} não encontrado" });
                return Ok(evento);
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
                    return NotFound(new { Mensagem = $"Evento {id} não encontrado" });
                return NoContent();
            }
            catch (Exception e)
            {
                return Problem(e.Message);
            }
        }
    }
}