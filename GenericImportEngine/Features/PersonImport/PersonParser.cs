using GenericImportEngine.Core.Abstractions;
using GenericImportEngine.Features.PersonImport.Models;

namespace GenericImportEngine.Features.PersonImport;

public sealed class PersonParser : IRecordParser<PersonRecord>
{
    public IEnumerable<PersonRecord> ParseBatch(string rawBatch)
    {
        // Example format: "John,25;Mary,30;Bob,17"
        var entries = rawBatch.Split(';', StringSplitOptions.RemoveEmptyEntries);

        foreach (var entry in entries)
        {
            var parts = entry.Split(',');

            if (parts.Length < 2)
                continue;

            var name = parts[0].Trim();
            int.TryParse(parts[1].Trim(), out var age);

            yield return new PersonRecord
            {
                Name = name,
                Age = age
            };
        }
    }
}