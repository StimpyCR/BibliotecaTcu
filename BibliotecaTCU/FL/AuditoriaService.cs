using System.Text.Json;
using AB;

namespace FL;

public sealed class AuditoriaService(IBibliotecaRepository repository) : IAuditoriaService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
    public void Registrar(int idUsuario, string tipo, string tabla, int idRegistro, object? valoresAnteriores = null, object? valoresNuevos = null) =>
        repository.RegistrarAuditoria(idUsuario, tipo, tabla, idRegistro,
            valoresAnteriores is null ? null : JsonSerializer.Serialize(valoresAnteriores, JsonOptions),
            valoresNuevos is null ? null : JsonSerializer.Serialize(valoresNuevos, JsonOptions));
}
