using GenericImportEngine.Core.Abstractions;

namespace GenericImportEngine.Core.Engines;

public interface IImportEngine<TRecord, TModel>
{
    void RunImport(
        IDataSource source,
        IRecordParser<TRecord> parser,
        IRecordValidator<TRecord> validator,
        IRecordTransformer<TRecord, TModel> transformer
    );
}

public interface IImportEngineProgressEvent
{
    event ProgressCallback? OnProgress;
}

public interface IImportEngineResultEvent<TModel>
{
    event Action<TModel>? OnResult;
}

public interface IImportEngineErrorEvent
{
    event ErrorCallback? OnError;
}