using System.CommandLine;
using System.Reflection;
using PostgresMigrator.Commands;
using PostgresMigrator.Infrastructure;
using Spectre.Console;

namespace PostgresMigrator;

public sealed class Migrator
{
    private readonly MigratorContext _context;
    private readonly List<Command> _commands;

    private Migrator(MigratorContext context)
    {
        _context = context;
        _commands =
        [
            MigrateCommand.Create(context),
            SeedCommand.Create(context),
            StatusCommand.Create(context),
            BaselineCommand.Create(context),
            ResetCommand.Create(context),
            NewScriptCommand.Create(context),
        ];
    }

    public static Migrator ForScriptsIn(Assembly assembly) => new(new MigratorContext(assembly));

    public Migrator WithCommand(Func<MigratorContext, Command> create)
    {
        _commands.Add(create(_context));
        return this;
    }

    public async Task<int> RunAsync(string[] args, CancellationToken cancellationToken = default)
    {
        RootCommand root = new("Database migration and seeding tool.");
        _commands.ForEach(root.Subcommands.Add);

        try
        {
            return await root.Parse(args)
                .InvokeAsync(new InvocationConfiguration { EnableDefaultExceptionHandler = false }, cancellationToken);
        }
        catch (ConnectionConfigurationException exception)
        {
            AnsiConsole.MarkupLine($"[red]{Markup.Escape(exception.Message)}[/]");
            return ExitCodes.Failure;
        }
        catch (Exception exception)
        {
            ExceptionReport.Render(exception, "Unexpected failure");
            return ExitCodes.Failure;
        }
    }
}
