using DGFIT.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Adiciona repositórios
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddRepositories(connectionString);

// Adiciona suporte a Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
