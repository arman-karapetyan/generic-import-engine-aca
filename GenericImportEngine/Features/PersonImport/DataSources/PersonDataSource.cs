using GenericImportEngine.Core.Abstractions;

namespace GenericImportEngine.Features.PersonImport.DataSources;

public sealed class PersonDataSource : IDataSource
{
    private readonly string[] _data;

    public PersonDataSource(params string[] data)
    {
        _data = data;
    }

    public IEnumerable<string> ReadBatches()
    {
        foreach (string batch in _data)
        {
            yield return batch;
        }
        
        // yield return _data;
    }
}