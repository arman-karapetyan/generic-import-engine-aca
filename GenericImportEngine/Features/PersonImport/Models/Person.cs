namespace GenericImportEngine.Features.PersonImport.Models;

public sealed class Person
{
    public string FullName { get; set; } = string.Empty;
    public int Age { get; set; }

    public override string ToString() => $"{FullName} ({Age})";
}