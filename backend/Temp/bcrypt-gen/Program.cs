using BCrypt.Net;

var comptes = new (string Email, string Password)[]
{
    ("admin01@test.com",            "admin01Test!2026"),
    ("admin02@test.com",            "admin02Test!2026"),
    ("userCompta01@test.com",       "comptaTest!Compta"),
    ("userContentieux01@test.com",  "contentieuxTest!Contentieux")
};

foreach (var (email, pwd) in comptes)
{
    string hash = BCrypt.Net.BCrypt.HashPassword(pwd, workFactor: 11);
    Console.WriteLine($"{email} => {hash}");
}