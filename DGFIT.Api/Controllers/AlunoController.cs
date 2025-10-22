using DGFIT.Dominio.Entidades;
using DGFIT.Dominio.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DGFIT.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlunoController : ControllerBase
    {
        private readonly IAlunoRepositorio _repo;

        public AlunoController(IAlunoRepositorio repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var alunos = await _repo.ObterTodosAsync();
            return Ok(alunos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var aluno = await _repo.ObterPorIdAsync(id);
            if (aluno == null) return NotFound();
            return Ok(aluno);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Aluno aluno)
        {
            await _repo.AdicionarAsync(aluno);
            return Ok(aluno);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Aluno aluno)
        {
            aluno.Id = id;
            await _repo.AtualizarAsync(aluno);
            return Ok(aluno);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repo.RemoverAsync(id);
            return NoContent();
        }
    }
}
