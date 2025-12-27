namespace GenericImportEngine.Core.Models;

public sealed class ImportError
{
    public int RecordIndex { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
    public object? RawRecord { get; set; }
}