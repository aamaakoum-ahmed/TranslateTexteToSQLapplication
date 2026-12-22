using BCrypt.Net;

string[] passwords = { "Admin123!", "MonMotDePasse" };

foreach (var pwd in passwords)
{
    string hash = BCrypt.Net.BCrypt.HashPassword(pwd, workFactor: 11);
    Console.WriteLine($"{pwd} => {hash}");
}
