using SqlGeneratorTool.Model;
using System.Text;
using TextCopy;

namespace SqlGeneratorTool.Service;

public class SqlBuilder
{
    public static string BuildQuery(ParsedClass model, ParsedClass filter, string tableName, string alias)
    {
        var sb = new StringBuilder();

        sb.AppendLine($"SELECT");
        sb.AppendLine("    org.Name AS OrganizationName,");
        sb.AppendLine("    createdActor.UserName As CreatedByUsername,");
        sb.AppendLine("    updateActor.UserName  As UpdatedByUsername,");
        foreach (var p in model.Properties)
            sb.AppendLine($"    {alias}.{p.Name} AS {p.Name},");
        sb.Length -= 3; 
        sb.AppendLine();
        sb.AppendLine($"FROM {tableName} {alias} FINAL");
        sb.AppendLine($"LEFT JOIN Organization_data org FINAL");
        sb.AppendLine($"on {alias}.OrganizationId = org.Id");
        sb.AppendLine($"LEFT JOIN (select Id, UserName from Account_data final) createdActor on createdActor.Id = {alias}.CreatedBy");
        sb.AppendLine($"LEFT JOIN (select Id, UserName from Account_data final) updateActor on updateActor.Id = {alias}.UpdatedBy");

        sb.AppendLine($"WHERE {alias}.IsActive = TRUE");
        sb.AppendLine($"    AND {alias}.OrganizationId = {{OrganizationId}}");
        foreach (var prop in filter.Properties)
        {
            var st = prop.SearchType ?? SearchType.Like;
            string clause = st switch
            {
                SearchType.Equal => $"    AND ({{{prop.Name}}} IS NULL OR {alias}.{prop.Name} = {{{prop.Name}}})",
                SearchType.Like => $"    AND ({{{prop.Name}}} IS NULL OR {alias}.{prop.Name} ILIKE concat('%', {{{prop.Name}}}, '%'))",
                _ => ""
            };
            sb.AppendLine(clause);
        }
        sb.AppendLine("{0}");

        sb.AppendLine($"ORDER BY {{2}} {{1}} {alias}.CreatedAt DESC, {alias}.UpdatedAt DESC");
        sb.AppendLine("LIMIT @PageSize OFFSET @PageIndex;");
        return sb.ToString();
    }

    public static string BuildQueryCount(ParsedClass model, ParsedClass filter, string tableName, string alias)
    {
        var sb = new StringBuilder();

        sb.AppendLine($"SELECT");
        sb.AppendLine($"count({alias}.Id) as TotalItems");
        sb.AppendLine();
        sb.AppendLine($"FROM {tableName} {alias} FINAL");
        sb.AppendLine($"LEFT JOIN Organization_data org FINAL");
        sb.AppendLine($"on {alias}.OrganizationId = org.Id");
        sb.AppendLine($"LEFT JOIN (select Id, UserName from Account_data final) createdActor on createdActor.Id = {alias}.CreatedBy");
        sb.AppendLine($"LEFT JOIN (select Id, UserName from Account_data final) updateActor on updateActor.Id = {alias}.UpdatedBy");

        sb.AppendLine($"WHERE {alias}.IsActive = TRUE");

        foreach (var prop in filter.Properties)
        {
            var st = prop.SearchType ?? SearchType.Like;
            string clause = st switch
            {
                SearchType.Equal => $"AND ({{{prop.Name}}} IS NULL OR {alias}.{prop.Name} = {{{prop.Name}}})",
                SearchType.Like => $"AND ({{{prop.Name}}} IS NULL OR {alias}.{prop.Name} ILIKE concat('%', {{{prop.Name}}}, '%'))",
                _ => ""
            };
            sb.AppendLine(clause);
        }
        sb.AppendLine("{0}");
        return sb.ToString();
    }

    public static string BuildQueryDicCondition(ParsedClass model, ParsedClass filter, string tableName, string alias)
    {
        var sb = new StringBuilder();
        var dic = new StringBuilder();
        var entityName = tableName.Replace("_data","");
        dic.AppendLine(
            $"public static readonly Dictionary<string,string> CONDITION_FILTER_{entityName.ToUpperInvariant()} = new()");
        dic.AppendLine("    {\r\n");
        sb.AppendLine($"SELECT");
        sb.AppendLine("    org.Name AS OrganizationName,");
        sb.AppendLine("    createdActor.UserName As CreatedByUsername,");
        sb.AppendLine("    updateActor.UserName  As UpdatedByUsername,");
        foreach (var p in model.Properties)
            sb.AppendLine($"    {alias}.{p.Name} AS {p.Name},");
        sb.Length -= 3;
        sb.AppendLine();
        sb.AppendLine($"FROM {tableName} {alias} FINAL");
        sb.AppendLine($"LEFT JOIN Organization_data org FINAL");
        sb.AppendLine($"on {alias}.OrganizationId = org.Id");
        sb.AppendLine($"LEFT JOIN (select Id, UserName from Account_data final) createdActor on createdActor.Id = {alias}.CreatedBy");
        sb.AppendLine($"LEFT JOIN (select Id, UserName from Account_data final) updateActor on updateActor.Id = {alias}.UpdatedBy");

        sb.AppendLine($"WHERE {alias}.IsActive = TRUE");
        sb.AppendLine($"    AND {alias}.OrganizationId = {{OrganizationId}}");
        foreach (var prop in filter.Properties)
        {
            var st = prop.SearchType ?? SearchType.Like;
            string clause = st switch
            {
                SearchType.Equal => $"        {{ \"{prop.Name}\",\" AND {alias}.{prop.Name} = {{{prop.Name}}} \" }},",
                SearchType.Like => $"        {{ \"{prop.Name}\",\" AND  {alias}.{prop.Name} ILIKE concat('%', {{{prop.Name}}}, '%') \" }},",
                _ => ""
            };
            dic.AppendLine(clause);
        }

        dic.AppendLine("    };");
        sb.AppendLine("{0}");

        sb.AppendLine($"ORDER BY {{2}} {{1}} {alias}.CreatedAt DESC, {alias}.UpdatedAt DESC");
        sb.AppendLine("LIMIT @PageSize OFFSET @PageIndex;");
        ClipboardService.SetText(dic.ToString());
        return sb.ToString();
    }

    public static string BuildQueryCountDicCondition(ParsedClass model, ParsedClass filter, string tableName, string alias)
    {
        var sb = new StringBuilder();

        sb.AppendLine($"SELECT");
        sb.AppendLine($"count({alias}.Id) as TotalItems");
        sb.AppendLine();
        sb.AppendLine($"FROM {tableName} {alias} FINAL");
        sb.AppendLine($"LEFT JOIN Organization_data org FINAL");
        sb.AppendLine($"on {alias}.OrganizationId = org.Id");
        sb.AppendLine($"LEFT JOIN (select Id, UserName from Account_data final) createdActor on createdActor.Id = {alias}.CreatedBy");
        sb.AppendLine($"LEFT JOIN (select Id, UserName from Account_data final) updateActor on updateActor.Id = {alias}.UpdatedBy");

        sb.AppendLine($"WHERE {alias}.IsActive = TRUE");
        sb.AppendLine("{0}");
        return sb.ToString();
    }
}