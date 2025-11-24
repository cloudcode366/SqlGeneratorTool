namespace SqlGeneratorTool.Model;

public class ParsedClass
{
    public string Name { get; set; } = "";
    public List<ParsedProperty> Properties { get; set; } = new();
}