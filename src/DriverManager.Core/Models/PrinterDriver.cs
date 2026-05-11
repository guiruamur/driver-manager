namespace DriverManager.Core.Models;

public sealed class PrinterDriver : DriverInfo
{
    public string? Environment { get; init; }
    public IReadOnlyList<string> AssociatedPrinters { get; init; } = [];
}
