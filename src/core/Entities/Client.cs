namespace utmmarket.Core.Entities;

/// <summary>
/// Representa el nÃºcleo de negocio de un Cliente dentro del dominio utmmarket.
/// </summary>
public class Client(int clientID, string fullName, string email, bool isActive = true)
{
    private string _fullName = fullName;
    private string _email = email;

    public int ClientID { get; init; } = clientID;

    public string FullName
    {
        get => _fullName;
        set => _fullName = !string.IsNullOrWhiteSpace(value) 
            ? value.Trim() 
            : throw new ArgumentException("El nombre completo no puede estar vacÃ­o.");
    }

    public string Email
    {
        get => _email;
        set => _email = !string.IsNullOrWhiteSpace(value) && value.Contains('@')
            ? value.ToLowerInvariant().Trim()
            : throw new ArgumentException("El formato de correo electrÃ³nico es invÃ¡lido.");
    }

    public bool IsActive { get; set; } = isActive;

    public override string ToString() => $"[{ClientID}] {FullName} <{Email}> ({(IsActive ? "Activo" : "Inactivo")})";
}
