using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

namespace utmmarket.Infrastructure.Models.Data;

/// <summary>
/// Opciones de configuraciÃ³n para la base de datos SQL Server.
/// </summary>
public sealed class DatabaseOptions
{
    public const string SectionName = "ConnectionStrings";

    [Required(ErrorMessage = "La cadena de conexiÃ³n 'DefaultConnection' es obligatoria.")]
    public string DefaultConnection { get; set; } = default!;
}

/// <summary>
/// Validador generado por cÃ³digo para DatabaseOptions. 
/// Reemplaza ValidateDataAnnotations() para ser compatible con Native AOT.
/// </summary>
[OptionsValidator]
public partial class DatabaseOptionsValidator : IValidateOptions<DatabaseOptions> { }
