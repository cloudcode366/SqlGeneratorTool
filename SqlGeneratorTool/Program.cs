using Spectre.Console;
using SqlGenTool.Service;


while (true)
{
    AnsiConsole.Clear();
    AnsiConsole.Write(new FigletText("SQL Generator Tool").LeftJustified()
        .Color(Color
            .Cyan1));

    var option = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("Choose an option:")
            .AddChoices("Generate SQL", "Generate SQL with where clause at core constant", "Set variables", "Exit"));
    switch (option)
    {
        case "Generate SQL":
            GenerateSqlCommand.GenerateSqlFile();
            break;
        case "Generate SQL with where clause at core constant":
            GenerateSqlCommand.GenerateSqlFileDicCondition(); 
            break;
        case "Set variables":
            GenerateSqlCommand.SetOutputPath();
            break;
        case "Exit":
            return;
    }
}


