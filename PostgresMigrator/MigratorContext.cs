using System.CommandLine;
using System.Reflection;
using PostgresMigrator.Commands;
using PostgresMigrator.Infrastructure;
using PostgresMigrator.Migrations;

namespace PostgresMigrator;

public sealed class MigratorContext
{
    internal MigratorContext(Assembly assembly)
    {
        Assembly = assembly;
        Groups = ScriptGroups.In(assembly);
    }

    public ScriptGroups Groups { get; }

    public Option<string?> ConnectionOption { get; } = SharedOptions.Connection;

    internal Assembly Assembly { get; }

    public string ResolveConnectionString(ParseResult parseResult) =>
        ConnectionStringResolver.Resolve(parseResult.GetValue(ConnectionOption), Assembly);

    internal DatabaseUpgrader CreateUpgrader(ParseResult parseResult) =>
        new(ResolveConnectionString(parseResult), new SpectreUpgradeLog(parseResult.GetValue(SharedOptions.Verbose)));
}
