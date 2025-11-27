using Microsoft.AspNetCore.Mvc;
using AgendaApi.Models;
using AgendaApi.Repositories;

namespace AgendaApi.Controllers
{
    public class AgendaController : ControllerBase
    {
        private readonly IAgendaRepository _agendaRepository;
        public AgendaController(IAgendaRepository agendaRepository)
        {
            _agendaRepository = agendaRepository;
        }

        [Route("api/contato")]
        public IActionResult GetAllContatos()
        {
            return Ok(_agendaRepository.GetAll());
        }

        [Route("api/contato{id}")]
        public IActionResult GetContatoById(int id)
        {
            var contato = _agendaRepository.GetById(id);
            if (contato == null)
            {
                return NotFound();
            }
            return Ok(contato);
        }
        [HttpPost]
        [Route("api/contato")]
        public IActionResult CreateContato([FromBody] Contato contato)
        {
            var existingContato = _agendaRepository.GetById(contato.Id);
            if (existingContato != null)
            {
                return Conflict("Contato with the same ID already exists.");
            }
            contato = _agendaRepository.Create(contato);
            return Created();
        }

        [HttpPut]
        [Route("api/contato{id}")]
        public IActionResult CreateContato([FromBody]Contato contato, int id)
        {
            if (id != contato.Id)
            {
                return BadRequest();
            }
        
            var existingContato = _agendaRepository.GetById(id);
            if (existingContato == null)
            {
                return NotFound();
            }
            existingContato.Nome = contato.Nome;
            existingContato.Email = contato.Email;
            existingContato.Telefone = contato.Telefone;
            var retorno = _agendaRepository.Update(existingContato);
            return Ok(retorno);
        }

        [HttpDelete]
        [Route("api/contato{id}")]
        public IActionResult Delete(int id)
        {
            var existingContato = _agendaRepository.GetById(id);
            if (existingContato == null)
            {
                return NotFound();                  
            }
            _agendaRepository.Delete(id);
            return NoContent();
        }
    }
}