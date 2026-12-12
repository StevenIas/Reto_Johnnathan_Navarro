namespace Usogarzas.Api.Common.Errors;

/// <summary>Error de validación de un campo de entrada: { "campo": "...", "mensaje": "..." }.</summary>
public sealed record ErrorCampo(string Campo, string Mensaje);
