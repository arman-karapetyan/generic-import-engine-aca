using GenericImportEngine.Core.Abstractions;
using GenericImportEngine.Features.PersonImport.Models;

namespace GenericImportEngine.Features.PersonImport;

//Model transformer aka mapper
public sealed class PersonTransformer : IRecordTransformer<PersonRecord, Person>
{
    public Person Transform(PersonRecord record)
    {
        return new Person
        {
            FullName = record.Name,
            Age = record.Age
        };
    }
}