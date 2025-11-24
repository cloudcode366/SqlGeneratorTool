namespace SqlGeneratorTool.Model;

public class SelectionItem
{
    public string FullPath { get; set; }
    public string DisplayName { get; set; }
    public override string ToString() => DisplayName;
}