namespace utmmarket.Infrastructure.Models.Data;

/// <summary>
/// Representa el mapeo exacto (1:1) de la tabla 'cliente' en la base de datos SQL Server.
/// </summary>
public partial class ClienteEntity(int customerID)
{
    private string _fullName = string.Empty;
    private string _email = string.Empty;

    public int CustomerID { get; init; } = customerID;

    public string FullName
    {
        get => _fullName;
        set => _fullName = !string.IsNullOrWhiteSpace(value) && value.Length <= 100
            ? value.Trim()
            : throw new ArgumentException("FullName no puede estar vacÃ­o ni exceder los 100 caracteres.");
    }

    public string Email
    {
        get => _email;
        set => _email = !string.IsNullOrWhiteSpace(value) && value.Length <= 100 && value.Contains('@')
            ? value.ToLowerInvariant().Trim()
            : throw new ArgumentException("Email debe ser una direcciÃ³n vÃ¡lida de hasta 100 caracteres.");
    }

    public bool IsActive { get; set; } = true;
}
