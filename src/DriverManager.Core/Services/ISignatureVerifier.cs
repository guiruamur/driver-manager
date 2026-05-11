using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

/// <summary>
/// Verifica la firma digital de un archivo INF o catálogo usando WinTrust.
/// Devuelve el estado de firma para que el Store pueda clasificar paquetes sin firma válida.
/// </summary>
public interface ISignatureVerifier
{
    SignatureStatus Verify(string filePath);
}
