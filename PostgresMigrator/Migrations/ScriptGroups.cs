using System.Reflection;

namespace PostgresMigrator.Migrations;

public sealed class ScriptGroups
{
    private ScriptGroups(Assembly assembly)
    {
        ScriptGroup Create(string name, string folder, string description) =>
            ScriptGroup.InAssembly(name, description, $"{assembly.GetName().Name}.Scripts.{folder}.", assembly);

        Schema = Create("schema", "Schema", "Table, index, and constraint definitions.");
        Reference = Create("reference", "Reference", "Lookup data the application cannot start without.");
        Dev = Create("dev", "Dev", "Sample data for working locally. Never applied by a deploy.");
        E2E = Create("e2e", "E2E", "Fixtures for end-to-end tests.");
        Migrated = [Schema, Reference];
        All = [.. Migrated, Dev, E2E];
    }

    public ScriptGroup Schema { get; }

    public ScriptGroup Reference { get; }

    public ScriptGroup Dev { get; }

    public ScriptGroup E2E { get; }

    public IReadOnlyList<ScriptGroup> Migrated { get; }

    public IReadOnlyList<ScriptGroup> All { get; }

    public static ScriptGroups In(Assembly assembly) => new(assembly);
}
