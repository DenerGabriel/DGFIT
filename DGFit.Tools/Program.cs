using BCrypt.Net;

var senha = "teste123";
var hash = BCrypt.Net.BCrypt.HashPassword(senha);
Console.WriteLine($"Hash gerado para a senha '{senha}':");
Console.WriteLine(hash);
