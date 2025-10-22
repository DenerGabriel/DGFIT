using DGFIT.Aplicacao.Dtos;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace DGFIT.Web.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly HttpClient _http;

        public UsuarioController(IHttpClientFactory httpFactory)
        {
            // Usa o HttpClient nomeado "API" que você registrou no Program.cs
            _http = httpFactory.CreateClient("API");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginDto());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto login)
        {
            if (!ModelState.IsValid)
                return View(login);

            try
            {
                // Chama a API de login
                var response = await _http.PostAsJsonAsync("api/auth/login", login);

                if (response.IsSuccessStatusCode)
                {
                    var usuario = await response.Content.ReadFromJsonAsync<UsuarioRetorno>();
                    TempData["UsuarioNome"] = usuario?.Nome ?? "Usuário";

                    // Redireciona para Dashboard
                    return RedirectToAction("Index", "Dashboard");
                }

                // Se deu erro, mostra mensagem
                ViewBag.Mensagem = "Usuário ou senha incorretos.";
                return View(login);
            }
            catch
            {
                ViewBag.Mensagem = "Não foi possível conectar à API. Verifique se a API está rodando.";
                return View(login);
            }
        }

        // Classe interna para ler retorno da API
        private class UsuarioRetorno
        {
            public int Id { get; set; }
            public string Nome { get; set; }
            public string Email { get; set; }
        }
    }
}
