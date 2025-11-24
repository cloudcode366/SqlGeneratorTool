using Spectre.Console;
using Spectre.Console.Cli;
using SqlGeneratorTool.Service;
using System.ComponentModel;
using SqlGeneratorTool.Model;

namespace SqlGenTool.Service;

public class GenerateSqlCommand
{
    public static void GenerateSqlFile()
    {
        var path = AnsiConsole.Ask<string>("Enter [green]directory path[/]:");
        var envPath = Path.Combine(AppContext.BaseDirectory, ".env");
        if (!File.Exists(envPath))
        {
            File.Create(envPath);
        }

        var outputPath = File.ReadLines(envPath).FirstOrDefault();
        if (string.IsNullOrEmpty(path) || !Directory.Exists(path) || outputPath == null)
        {
            AnsiConsole.MarkupLine("[red]Invalid path![/]");
            return;
        }

        var csFiles = new List<string>();
        AnsiConsole.Status().Start("Scanning .cs files...", ctx =>
        {
            ctx.Spinner(Spinner.Known.Dots);
            ctx.SpinnerStyle(Style.Parse("green"));
            csFiles = Directory.GetFiles(path, "*.cs", SearchOption.AllDirectories).OrderBy(f => f).ToList();
        });
        if (csFiles.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No .cs files found![/]");
            return;
        }

        AnsiConsole.MarkupLine(
            $"[green]Found {csFiles.Count} .cs file(s)[/]\n");
        var
            items = csFiles.Select(f => new SelectionItem { FullPath = f, DisplayName = GetDisplayPath(f, path) })
                .ToList();
        List<SelectionItem> selected = null;
        AnsiConsole.MarkupLine("[green]Output SQL Path:" + outputPath + "[/]");
        while (selected == null || selected.Count > 2)
        {
            selected = AnsiConsole.Prompt(
                new MultiSelectionPrompt<SelectionItem>()
                    .Title("[yellow]Select files to process (max 2 files):[/]")
                    .NotRequired()
                    .PageSize(20)
                    .MoreChoicesText("[grey](Move up and down to reveal more files)[/]")
                    .InstructionsText(
                        "[grey](Press [blue]<space>[/] to toggle, " +
                        "[green]<enter>[/] to confirm)[/]")
                    .AddChoices(items)
                    .UseConverter(item => item.DisplayName));

            if (selected.Count > 2)
            {
                AnsiConsole.MarkupLine("[red]You can only select up to 2 files! Please try again.[/]\n");
            }
        } // Display results

        AnsiConsole.Clear();
        var panel = new Panel(new FigletText("Generate Success").Centered().Color(Color.Green))
            { Border = BoxBorder.Rounded, BorderStyle = new Style(Color.Cyan1) };
        AnsiConsole.Write(panel);

        var modelPath = selected.FirstOrDefault(x => x.FullPath.Contains("Model"))?.FullPath;
        var filterPath = selected.FirstOrDefault(x => x.FullPath.Contains("Filter"))?.FullPath;

        if (modelPath == null)
        {
            AnsiConsole.MarkupLine("[red]Please choose a file have name contain keyword <Model>[/]");
            return;
        }

        if (filterPath == null)
        {
            AnsiConsole.MarkupLine("[red]Please choose a file have name contain keyword <Filter>[/]");
            return;
        }

        var model = CsParser.ParseClass(modelPath);
        var filter = CsParser.ParseClass(filterPath);

        var entity = GetCommonPrefix(model.Name, filter.Name);
        
        var sqlFilter = SqlBuilder.BuildQuery(model, filter, entity+"_data", "request");
        var sqlCount = SqlBuilder.BuildQueryCount(model, filter, entity + "_data", "request");
        File.WriteAllText(
            Path.Exists(Path.Combine(outputPath, $"FilterPaging{entity}.sql"))
                ? Path.Combine(outputPath, $"FilterPaging{entity}1.sql")
                : Path.Combine(outputPath, $"FilterPaging{entity}.sql"), sqlFilter);
        File.WriteAllText(
            Path.Exists(Path.Combine(outputPath, $"CountPaging{entity}.sql"))
                ? Path.Combine(outputPath, $"CountPaging{entity}1.sql")
                : Path.Combine(outputPath, $"CountPaging{entity}.sql"), sqlCount);
        AnsiConsole.WriteLine("\nPress any key to return menu...");
        Console.ReadKey();
    }

    public static void GenerateSqlFileDicCondition()
    {
        var path = AnsiConsole.Ask<string>("Enter [green]directory path[/]:");
        var envPath = Path.Combine(AppContext.BaseDirectory, ".env");
        if (!File.Exists(envPath))
        {
            File.Create(envPath);
        }

        var outputPath = File.ReadLines(envPath).FirstOrDefault();
        if (string.IsNullOrEmpty(path) || !Directory.Exists(path) || outputPath == null)
        {
            AnsiConsole.MarkupLine("[red]Invalid path![/]");
            return;
        }

        var csFiles = new List<string>();
        AnsiConsole.Status().Start("Scanning .cs files...", ctx =>
        {
            ctx.Spinner(Spinner.Known.Dots);
            ctx.SpinnerStyle(Style.Parse("green"));
            csFiles = Directory.GetFiles(path, "*.cs", SearchOption.AllDirectories).OrderBy(f => f).ToList();
        });
        if (csFiles.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No .cs files found![/]");
            return;
        }

        AnsiConsole.MarkupLine(
            $"[green]Found {csFiles.Count} .cs file(s)[/]\n");
        var
            items = csFiles.Select(f => new SelectionItem { FullPath = f, DisplayName = GetDisplayPath(f, path) })
                .ToList();
        List<SelectionItem> selected = null;
        AnsiConsole.MarkupLine("[green]Output SQL Path:" + outputPath + "[/]");
        while (selected == null || selected.Count > 2)
        {
            selected = AnsiConsole.Prompt(
                new MultiSelectionPrompt<SelectionItem>()
                    .Title("[yellow]Select files to process (max 2 files):[/]")
                    .NotRequired()
                    .PageSize(20)
                    .MoreChoicesText("[grey](Move up and down to reveal more files)[/]")
                    .InstructionsText(
                        "[grey](Press [blue]<space>[/] to toggle, " +
                        "[green]<enter>[/] to confirm)[/]")
                    .AddChoices(items)
                    .UseConverter(item => item.DisplayName));

            if (selected.Count > 2)
            {
                AnsiConsole.MarkupLine("[red]You can only select up to 2 files! Please try again.[/]\n");
            }
        } // Display results

        AnsiConsole.Clear();
        var panel = new Panel(new FigletText("Generate Success").Centered().Color(Color.Green))
        { Border = BoxBorder.Rounded, BorderStyle = new Style(Color.Cyan1) };
        AnsiConsole.Write(panel);

        var modelPath = selected.FirstOrDefault(x => x.FullPath.Contains("Model"))?.FullPath;
        var filterPath = selected.FirstOrDefault(x => x.FullPath.Contains("Filter"))?.FullPath;

        if (modelPath == null)
        {
            AnsiConsole.MarkupLine("[red]Please choose a file have name contain keyword <Model>[/]");
            return;
        }

        if (filterPath == null)
        {
            AnsiConsole.MarkupLine("[red]Please choose a file have name contain keyword <Filter>[/]");
            return;
        }

        var model = CsParser.ParseClass(modelPath);
        var filter = CsParser.ParseClass(filterPath);
        var fileName = Path.GetFileNameWithoutExtension(filterPath);

        const string suffix = "Model";
        var entity = "";
        if (fileName.EndsWith(suffix))
        {
            entity = fileName.Substring(0, fileName.Length - suffix.Length);
        }
        else
        {
            entity = fileName;
        }

        var sqlFilter = SqlBuilder.BuildQueryDicCondition(model, filter, entity + "_data", "request");
        var sqlCount = SqlBuilder.BuildQueryCountDicCondition(model, filter, entity + "_data", "request");
        File.WriteAllText(Path.Combine(outputPath, $"FilterPaging{entity}.sql"), sqlFilter);
        File.WriteAllText(Path.Combine(outputPath, $"CountPaging{entity}.sql"), sqlCount);
        AnsiConsole.WriteLine("\nPress any key to return menu...");
        Console.ReadKey();
    }

    public static void SetOutputPath()
    {
        var path = AnsiConsole.Ask<string>("Enter [green]directory output path[/]:");
        if (string.IsNullOrEmpty(path) || !Directory.Exists(path))
        {
            AnsiConsole.MarkupLine("[red]Invalid path![/]");
            return;
        }

        var baseDir = AppContext.BaseDirectory;
        File.WriteAllText(Path.Combine(baseDir, ".env"), path);
        AnsiConsole.MarkupLine($"\n[green]Set Output path Success[/]");
        AnsiConsole.WriteLine("\nPress any key to return menu...");
        Console.ReadKey();
    }

    private static string GetDisplayPath(string fullPath, string rootPath)
    {
        var relativePath = Path.GetRelativePath(rootPath, fullPath);
        var parts = relativePath.Split(Path.DirectorySeparatorChar,
            Path.AltDirectorySeparatorChar); // Create indented structure
        var indent = string.Join("", parts.Take(parts.Length - 1).Select(_ => " "));
        var fileName = parts.Last();
        var folderPath = parts.Length > 1 ? string.Join(" > ", parts.Take(parts.Length - 1)) + " > " : "";
        return $"{folderPath}{fileName}";
    }

    private static string GetCommonPrefix(string a, string b)
    {
        int minLength = Math.Min(a.Length, b.Length);
        int i = 0;
        for (; i < minLength; i++)
        {
            if (a[i] != b[i])
                break;
        }
        return a.Substring(0, i);
    }
}