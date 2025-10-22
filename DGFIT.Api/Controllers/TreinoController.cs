using DGFIT.Dominio.Entities;
using DGFIT.Dominio.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DGFIT.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TreinoController : ControllerBase
    {
        private readonly ITreinoRepositorio _repo;

        public TreinoController(ITreinoRepositorio repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var treinos = await _repo.ObterTodosAsync();
            return Ok(treinos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var treino = await _repo.ObterPorIdAsync(id);
            if (treino == null) return NotFound();
            return Ok(treino);
        }

        [HttpGet("aluno/{alunoId}")]
        public async Task<IActionResult> GetPorAluno(int alunoId)
        {
            var treinos = await _repo.ObterPorAlunoAsync(alunoId);
            return Ok(treinos);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Treino treino)
        {
            treino.DataCriacao = DateTime.Now;
            await _repo.AdicionarAsync(treino);
            return Ok(treino);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Treino treino)
        {
            treino.Id = id;
            await _repo.AtualizarAsync(treino);
            return Ok(treino);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repo.RemoverAsync(id);
            return NoContent();
        }
    }
}
