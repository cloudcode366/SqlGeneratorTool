using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SqlGeneratorTool.Model;

namespace SqlGeneratorTool.Service;

public class CsParser
{
    public static ParsedClass ParseClass(string filePath)
    {
        var code = File.ReadAllText(filePath);
        var tree = CSharpSyntaxTree.ParseText(code);
        var root = tree.GetRoot();

        var classNode = root.DescendantNodes().OfType<ClassDeclarationSyntax>().FirstOrDefault();
        if (classNode == null)
            throw new Exception($"Class not found in file: {filePath}");

        // Lấy SearchMode mặc định từ class (nếu có)
        var classDefaultSearchType = ExtractSearchType(classNode);

        var parsed = new ParsedClass
        {
            Name = classNode.Identifier.Text
        };

        foreach (var prop in classNode.DescendantNodes().OfType<PropertyDeclarationSyntax>())
        {
            var name = prop.Identifier.Text;
            var typeName = prop.Type.ToString();

            // Nếu property có attribute thì dùng của property, không thì dùng mặc định của class
            var searchType = ExtractSearchType(prop) ?? classDefaultSearchType;

            parsed.Properties.Add(new ParsedProperty
            {
                Name = name,
                TypeName = typeName,
                SearchType = searchType
            });
        }

        return parsed;
    }

    private static SearchType? ExtractSearchType(SyntaxNode node)
    {
        SyntaxList<AttributeListSyntax> attrLists;

        if (node is ClassDeclarationSyntax classNode)
        {
            attrLists = classNode.AttributeLists;
        }
        else if (node is PropertyDeclarationSyntax propNode)
        {
            attrLists = propNode.AttributeLists;
        }
        else
        {
            return null;
        }

        var attr = attrLists
            .SelectMany(a => a.Attributes)
            .FirstOrDefault(a => a.Name.ToString().Contains("SearchMode"));

        if (attr == null) return null;

        var arg = attr.ArgumentList?.Arguments.FirstOrDefault()?.ToString();
        if (arg == null) return null;

        if (arg.Contains("Equal", StringComparison.OrdinalIgnoreCase))
            return SearchType.Equal;

        return SearchType.Like;
    }
}
