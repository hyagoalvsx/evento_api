using eventos_api.Dtos;
using eventos_api.Services;
using Microsoft.AspNetCore.Mvc;

namespace eventos_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController(ClienteService _service) : ControllerBase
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
            var cliente = await _service.FindById(id);
            if (cliente is null)
                return NotFound(new { Mensagem = $"Cliente {id} não encontrado" });
            return Ok(cliente);
        }

        [HttpGet("{id}/ingressos")]
        public async Task<IActionResult> GetIngressos(int id)
        {
            var ingressos = await _service.GetAllIngressosByClienteId(id);
            return Ok(ingressos);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ClienteDto data)
        {
            try
            {
                var cliente = await _service.Create(data);
                return Created("", cliente);
            }
            catch (Exception e)
            {
                return Problem(e.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] ClienteDto data)
        {
            try
            {
                var cliente = await _service.Update(id, data);
                if (cliente is null)
                    return NotFound(new { Mensagem = $"Cliente {id} não encontrado" });
                return Ok(cliente);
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
                    return NotFound(new { Mensagem = $"Cliente {id} não encontrado" });
                return NoContent();
            }
            catch (Exception e)
            {
                return Problem(e.Message);
            }
        }
    }
}