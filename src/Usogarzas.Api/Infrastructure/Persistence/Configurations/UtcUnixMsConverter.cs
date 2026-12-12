using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Usogarzas.Api.Infrastructure.Persistence.Configurations;

/// <summary>
/// Guarda DateTimeOffset como milisegundos Unix (UTC) en un INTEGER.
/// SQLite no compara ni ordena DateTimeOffset en SQL; un entero sí, y con índice.
/// </summary>
public sealed class UtcUnixMsConverter() : ValueConverter<DateTimeOffset, long>(
    valor => valor.ToUnixTimeMilliseconds(),
    valor => DateTimeOffset.FromUnixTimeMilliseconds(valor));
