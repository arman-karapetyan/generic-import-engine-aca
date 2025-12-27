namespace GenericImportEngine.Features.PersonImport.Models;

public sealed class PersonRecord
{
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    
    public override string ToString() => $"{Name} ({Age})";
}