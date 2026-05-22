using System.Text.RegularExpressions;
using MiApp.Domain.Exceptions;

namespace MiApp.Domain.Entities;

public class User
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Password { get; private set; } = string.Empty;

    private User()
    {
    }

    public User(string name, string email, string password)
    {
        Validate(name, email, password);
        Name = name;
        Email = email;
        Password = password;
    }

    public void Update(string name, string email, string password)
    {
        Validate(name, email, password);
        Name = name;
        Email = email;
        Password = password;
    }

    private static void Validate(string name, string email, string password)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("El nombre es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(email) || !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            throw new DomainException("El email no es valido.");
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            throw new DomainException("La contrasena es obligatoria.");
        }
    }
}
