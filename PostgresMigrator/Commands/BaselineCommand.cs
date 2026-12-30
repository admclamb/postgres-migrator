using System.CommandLine;
using PostgresMigrator.Infrastructure;
using PostgresMigrator.Migrations;
using Spectre.Console;

namespace PostgresMigrator.Commands;

internal static class BaselineCommand
{
    public static Command Create(MigratorContext context)
    {
        Option<bool> yes = new("--yes") { Description = "Skip the confirmation prompt." };

        Command command = new(
            "baseline",
            """
            Journal the pending scripts as already applied, without running them.
            Run this once against a database that predates DbUp.
            """
        );
        SharedOptions.AddTo(command);
        command.Options.Add(SharedOptions.Groups);
        command.Options.Add(yes);

        command.SetAction(parseResult =>
        {
            if (
                !GroupSelection.TryResolve(
                    parseResult.GetValue(SharedOptions.Groups) ?? [],
                    context.Groups.All,
                    out var groups
                )
            )
                return ExitCodes.Failure;

            var upgrader = context.CreateUpgrader(parseResult);

            if (!upgrader.TryConnect(out string connectionError))
            {
                AnsiConsole.MarkupLine($"[red]Cannot reach the database:[/] {Markup.Escape(connectionError)}");
                return ExitCodes.Failure;
            }

            if (!parseResult.GetValue(yes) && !Confirm(groups))
                return ExitCodes.Failure;

            foreach (var group in groups)
            {
                var marked = upgrader.MarkAsExecuted(group);

                AnsiConsole.MarkupLine(
                    marked.Count == 0
                        ? $"[grey]{group.Name}: nothing pending.[/]"
                        : $"[green]{group.Name}: journaled {marked.Count} script(s) as applied.[/]"
                );
            }

            return ExitCodes.Success;
        });

        return command;
    }

    private static bool Confirm(IReadOnlyList<ScriptGroup> groups)
    {
        string names = Markup.Escape(string.Join(", ", groups.Select(group => group.Name)));

        AnsiConsole.MarkupLine(
            $"""
            [yellow]Baselining marks every pending script in {names} as applied without executing it.[/]
            Only do this when the database already has that state.
            """
        );

        return AnsiConsole.Confirm("Continue?", defaultValue: false);
    }
}
