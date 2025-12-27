using GenericImportEngine.Core.Engines;

namespace GenericImportEngine;

public static class Handlers
{
    public static void HandleImportEngineResult<TModel>(IImportEngineResultEvent<TModel> resultEvent,
        List<TModel> models)
    {
        resultEvent.OnResult += p =>
        {
            models.Add(p);
            Console.WriteLine($"Imported: {p}");
        };
    }

    public static void HandleImportEngineError(IImportEngineErrorEvent errorEvent)
    {
        errorEvent.OnError += err =>
        {
            Console.WriteLine($"ERROR at #{err.RecordIndex}: {err.ErrorMessage} | Raw Record: {err.RawRecord}");
        };
    }

    public static void HandleImportEngineProgress(IImportEngineProgressEvent progressEvent)
    {
        progressEvent.OnProgress += pr =>
            Console.WriteLine(
                $"Progress => Parsed: {pr.TotalRecordsParsed}, Valid: {pr.TotalRecordsValid}, Invalid: {pr.TotalRecordsInvalid}");
    }
}