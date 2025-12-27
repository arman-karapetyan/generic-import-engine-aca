namespace GenericImportEngine.Core.Abstractions;

public interface IRecordValidator<TRecord>
{
    bool IsValid(TRecord record, out string? errorMessage);
}