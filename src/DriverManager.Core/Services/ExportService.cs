using System.Globalization;
using System.Text;
using System.Text.Json;
using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

public sealed class ExportService : IExportService
{
    public async Task<Result<string>> ExportPnpToCsvAsync(
        IReadOnlyList<PnPDriver> drivers, string destinationPath, CancellationToken ct = default)
    {
        try
        {
            var sb = new StringBuilder();
            sb.AppendLine("Name,Provider,ClassName,Version,Date,Status,ProblemCode,Signature,DeviceInstanceId");
            foreach (var d in drivers)
            {
                ct.ThrowIfCancellationRequested();
                sb.Append(Csv(d.Name)).Append(',')
                  .Append(Csv(d.Provider)).Append(',')
                  .Append(Csv(d.ClassName)).Append(',')
                  .Append(Csv(d.Version)).Append(',')
                  .Append(Csv(d.Date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))).Append(',')
                  .Append(Csv(d.Status.ToString())).Append(',')
                  .Append(Csv(d.ProblemCode.ToString())).Append(',')
                  .Append(Csv(d.Signature.ToString())).Append(',')
                  .AppendLine(Csv(d.DeviceInstanceId));
            }
            await File.WriteAllTextAsync(destinationPath, sb.ToString(), Encoding.UTF8, ct);
            return Result<string>.Success(destinationPath);
        }
        catch (Exception ex)
        {
            return Result<string>.Failure(ex.Message);
        }
    }

    public async Task<Result<string>> ExportStoreToCsvAsync(
        IReadOnlyList<StoreDriverPackage> packages, string destinationPath, CancellationToken ct = default)
    {
        try
        {
            var sb = new StringBuilder();
            sb.AppendLine("OemInfName,OriginalInfName,Provider,ClassName,Version,Date,Signature,IsDuplicate,IsCandidateForCleanup");
            foreach (var p in packages)
            {
                ct.ThrowIfCancellationRequested();
                sb.Append(Csv(p.OemInfName)).Append(',')
                  .Append(Csv(p.OriginalInfName)).Append(',')
                  .Append(Csv(p.Provider)).Append(',')
                  .Append(Csv(p.ClassName)).Append(',')
                  .Append(Csv(p.Version)).Append(',')
                  .Append(Csv(p.Date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))).Append(',')
                  .Append(Csv(p.Signature.ToString())).Append(',')
                  .Append(p.IsDuplicate).Append(',')
                  .AppendLine(p.IsCandidateForCleanup.ToString());
            }
            await File.WriteAllTextAsync(destinationPath, sb.ToString(), Encoding.UTF8, ct);
            return Result<string>.Success(destinationPath);
        }
        catch (Exception ex)
        {
            return Result<string>.Failure(ex.Message);
        }
    }

    public async Task<Result<string>> ExportToJsonAsync(object payload, string destinationPath, CancellationToken ct = default)
    {
        try
        {
            var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = false });
            await File.WriteAllTextAsync(destinationPath, json, Encoding.UTF8, ct);
            return Result<string>.Success(destinationPath);
        }
        catch (Exception ex)
        {
            return Result<string>.Failure(ex.Message);
        }
    }

    private static string Csv(string? value)
    {
        if (string.IsNullOrEmpty(value)) return "";
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        return value;
    }
}
