namespace GenericImportEngine.Core.Abstractions;

public interface IDataSource
{
    IEnumerable<string> ReadBatches();
}