using DriverManager.Core.Conflicts;
using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

public sealed class DriverStoreService : IDriverStoreService
{
    private readonly Func<CancellationToken, Task<string>> _enumOutputProvider;
    private readonly Func<string, IEnumerable<RawStoreEntry>> _parser;
    private readonly Func<string, string?> _resolveInfPath;
    private readonly ISignatureVerifier? _verifier;

    public DriverStoreService(
        Func<CancellationToken, Task<string>> enumOutputProvider,
        Func<string, IEnumerable<RawStoreEntry>> parser,
        Func<string, string?> resolveInfPath,
        ISignatureVerifier? verifier = null)
    {
        _enumOutputProvider = enumOutputProvider;
        _parser = parser;
        _resolveInfPath = resolveInfPath;
        _verifier = verifier;
    }

    public async Task<Result<IReadOnlyList<StoreDriverPackage>>> GetPackagesAsync(CancellationToken ct = default)
    {
        try
        {
            var raw = await _enumOutputProvider(ct);
            var packages = _parser(raw)
                .Select(e =>
                {
                    var infPath = _resolveInfPath(e.OemInfName);
                    var signature = (_verifier is not null && infPath is not null)
                        ? _verifier.Verify(infPath)
                        : (string.IsNullOrWhiteSpace(e.Signer)
                            ? SignatureStatus.Unsigned
                            : SignatureStatus.Signed);

                    return new StoreDriverPackage
                    {
                        Name = !string.IsNullOrWhiteSpace(e.Provider)
                            ? $"{e.Provider} - {e.OriginalName}"
                            : e.OriginalName,
                        Provider = e.Provider,
                        Version = e.Version,
                        Date = e.Date,
                        Signer = e.Signer,
                        Signature = signature,
                        Status = DriverStatus.Unknown,
                        OemInfName = e.OemInfName,
                        OriginalInfName = e.OriginalName,
                        ClassGuid = e.ClassGuid,
                        ClassName = e.ClassName
                    };
                })
                .ToList();

            var enriched = DuplicateDetector.Detect(packages);
            return Result<IReadOnlyList<StoreDriverPackage>>.Success(enriched);
        }
        catch (OperationCanceledException)
        {
            return Result<IReadOnlyList<StoreDriverPackage>>.Failure("Operación cancelada por el usuario.");
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<StoreDriverPackage>>.Failure(ex.Message);
        }
    }
}

public sealed record RawStoreEntry(
    string OemInfName,
    string OriginalName,
    string? Provider,
    string? ClassName,
    string? ClassGuid,
    string? Version,
    DateTime? Date,
    string? Signer);
