namespace GenericImportEngine.Core.Abstractions;

public interface IRecordTransformer<TRecord, TModel>
{
    TModel Transform(TRecord record);
}