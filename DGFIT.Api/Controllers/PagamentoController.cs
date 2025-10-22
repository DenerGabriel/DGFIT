using DGFIT.Dominio.Entidades;
using DGFIT.Dominio.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DGFIT.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PagamentoController : ControllerBase
    {
        private readonly IPagamentoRepositorio _repo;

        public PagamentoController(IPagamentoRepositorio repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var pagamentos = await _repo.ObterTodosAsync();
            return Ok(pagamentos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var pagamento = await _repo.ObterPorIdAsync(id);
            if (pagamento == null) return NotFound();
            return Ok(pagamento);
        }

        [HttpGet("aluno/{alunoId}")]
        public async Task<IActionResult> GetPorAluno(int alunoId)
        {
            var pagamentos = await _repo.ObterPorAlunoAsync(alunoId);
            return Ok(pagamentos);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Pagamento pagamento)
        {
            await _repo.AdicionarAsync(pagamento);
            return Ok(pagamento);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Pagamento pagamento)
        {
            pagamento.Id = id;
            await _repo.AtualizarAsync(pagamento);
            return Ok(pagamento);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repo.RemoverAsync(id);
            return NoContent();
        }
    }
}