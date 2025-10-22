using DGFIT.Dominio.Interfaces;
using DGFIT.Infra.Repositorios;

namespace DGFIT.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services, string connectionString)
        {
            services.AddScoped<IAlunoRepositorio, AlunoRepositorio>(provider =>
                new AlunoRepositorio(connectionString));

            services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>(provider =>
                new UsuarioRepositorio(connectionString));

            services.AddScoped<ITreinoRepositorio, TreinoRepositorio>(provider =>
                new TreinoRepositorio(connectionString));

            services.AddScoped<IPagamentoRepositorio, PagamentoRepositorio>(provider =>
                new PagamentoRepositorio(connectionString));

            return services;
        }
    }
}
