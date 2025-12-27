namespace GenericImportEngine.Core.Models;

public sealed class ImportProgress
{
    public int TotalBatchesRead { get; set; }
    public int TotalRecordsParsed { get; set; }
    public int TotalRecordsValid { get; set; }
    public int TotalRecordsInvalid { get; set; }
}