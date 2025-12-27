namespace GenericImportEngine.Core.Abstractions;

public interface IRecordParser<TRecord>
{
    IEnumerable<TRecord> ParseBatch(string rawBatch);
}