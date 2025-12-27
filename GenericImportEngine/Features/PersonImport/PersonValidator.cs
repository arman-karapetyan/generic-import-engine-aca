using GenericImportEngine.Core.Abstractions;
using GenericImportEngine.Features.PersonImport.Models;

namespace GenericImportEngine.Features.PersonImport;

public sealed class PersonValidator : IRecordValidator<PersonRecord>
{
    public bool IsValid(PersonRecord record, out string? errorMessage)
    {
        if (string.IsNullOrWhiteSpace(record.Name))
        {
            errorMessage = "Name is required";
            return false;
        }

        if (record.Age < 0 || record.Age > 120)
        {
            errorMessage = "Age must be between 0 and 120";
            return false;
        }

        errorMessage = null;
        return true;
    }
}