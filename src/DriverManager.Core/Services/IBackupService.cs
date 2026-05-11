using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

/// <summary>
/// Gestiona copias de seguridad de paquetes del Driver Store: exportar, listar,
/// restaurar y eliminar backups almacenados en el directorio de datos de la aplicación.
/// </summary>
public interface IBackupService
{
    Task<Result<BackupManifest>> BackupPackageAsync(
        string oemInfName, StoreDriverPackage package, string reason, CancellationToken ct = default);

    Task<Result<IReadOnlyList<BackupManifest>>> ListBackupsAsync(CancellationToken ct = default);

    Task<Result<int>> RestoreFromBackupAsync(BackupManifest manifest, CancellationToken ct = default);

    Task<Result<bool>> DeleteBackupAsync(BackupManifest manifest, CancellationToken ct = default);
}
