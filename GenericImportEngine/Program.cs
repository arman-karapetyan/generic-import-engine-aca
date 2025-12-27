using GenericImportEngine.Core.Abstractions;
using GenericImportEngine.Core.Engines;
using GenericImportEngine.Features.PersonImport;
using GenericImportEngine.Features.PersonImport.DataSources;
using GenericImportEngine.Features.PersonImport.Models;

namespace GenericImportEngine;

public static class Program
{
    public static void Main()
    {
        var persons = new List<Person>();

        var source = new PersonDataSource(
            "John,25;Mary,30;Bob,17;Alice,200;   ;Chris,40;     ,50", // FORMAT: "Name,Age;Name,Age;..."    `,` - separator for props `;` separator for records
            "Name,50"
        );

        IRecordParser<PersonRecord> parser = new PersonParser();
        IRecordValidator<PersonRecord> validator = new PersonValidator();
        IRecordTransformer<PersonRecord, Person> transformer = new PersonTransformer();

        ImportEngine<PersonRecord, Person> engine = new ImportEngine<PersonRecord, Person>();

        Handlers.HandleImportEngineResult(engine, persons);
        Handlers.HandleImportEngineError(engine);
        Handlers.HandleImportEngineProgress(engine);

        engine.RunImport(source, parser, validator, transformer);

        Console.WriteLine();
        Console.WriteLine($"Import finished: {persons.Count} persons imported!");
        Console.WriteLine();

        foreach (var person in persons)
        {
            Console.WriteLine(person);
        }
    }
}