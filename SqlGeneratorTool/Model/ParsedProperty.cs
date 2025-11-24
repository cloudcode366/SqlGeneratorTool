namespace SqlGeneratorTool.Model;

public class ParsedProperty
{
    public string Name { get; set; } = "";
    public string TypeName { get; set; } = "";
    public SearchType? SearchType { get; set; }
}