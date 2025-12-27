using GenericImportEngine.Core.Abstractions;
using GenericImportEngine.Core.Models;

namespace GenericImportEngine.Core.Engines;

public delegate void ProgressCallback(ImportProgress progress);

public delegate void ErrorCallback(ImportError error);

public sealed class ImportEngine<TRecord, TModel> : IImportEngine<TRecord, TModel>,
    IImportEngineProgressEvent,
    IImportEngineErrorEvent,
    IImportEngineResultEvent<TModel>
{
    public event Action<TModel>? OnResult;
    public event ProgressCallback? OnProgress;
    public event ErrorCallback? OnError;

    public void RunImport(
        IDataSource source,
        IRecordParser<TRecord> parser,
        IRecordValidator<TRecord> validator,
        IRecordTransformer<TRecord, TModel> transformer)
    {
        ImportProgress progress = new ImportProgress();
        int recordIndex = 0;

        foreach (string batch in source.ReadBatches())
        {
            progress.TotalBatchesRead++;

            foreach (TRecord record in parser.ParseBatch(batch))
            {
                recordIndex++;

                progress.TotalRecordsParsed++;
                if (!validator.IsValid(record, out var errorMessage))
                {
                    progress.TotalRecordsInvalid++;

                    OnError?.Invoke(new ImportError
                    {
                        RecordIndex = recordIndex,
                        ErrorMessage = errorMessage ?? "Unknown validation error",
                        RawRecord = record
                    });

                    continue;
                }

                progress.TotalRecordsValid++;

                TModel model = transformer.Transform(record);

                OnResult?.Invoke(model);
                OnProgress?.Invoke(progress);
            }
        }
    }
}