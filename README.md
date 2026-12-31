# postgres-migrator

A command line for migrating and seeding a Postgres database from embedded SQL scripts. Built on DbUp,
and compatible with Native AOT.

## Use it in a project

Create a console project that references `Admclamb.PostgresMigrator` and embeds its scripts:

```xml
<ItemGroup>
  <EmbeddedResource Include="Scripts/**/*.sql" />
</ItemGroup>
```

`Program.cs` is one statement:

```csharp
using PostgresMigrator;

return await Migrator.ForScriptsIn(typeof(Program).Assembly).RunAsync(args);
```

The root namespace must match the assembly name, which is the default.

## Commands

| Command | What it does |
| --- | --- |
| `migrate` | Apply the `schema` and `reference` scripts. What a deploy runs. |
| `status` | Show applied and pending scripts per group. |
| `seed --dev` / `--e2e` | Apply throwaway data. |
| `reset --force` | Drop every table and migrate from scratch. Development only. |
| `baseline` | Mark pending scripts as applied without running them. |
| `new-script <group> <name>` | Create an empty script with the next dated filename. |

Every command except `new-script` takes `--connection` and `--verbose`. Exit codes are 0 for success
and 1 for failure.

## Scripts

| Group | Directory | Applied by |
| --- | --- | --- |
| `schema` | `Scripts/Schema` | `migrate` |
| `reference` | `Scripts/Reference` | `migrate` |
| `dev` | `Scripts/Dev` | `seed --dev` |
| `e2e` | `Scripts/E2E` | `seed --e2e` |

Scripts run once, in filename order. Scripts in a `Repeatable` subdirectory run every time. Each group
records what it applied in its own `dbup_<group>_journal` table.

## Connection string

Resolved in this order:

1. `--connection`
2. `ConnectionStrings__DefaultConnection` in the environment
3. The user secrets of the project that owns the scripts

Without a password, a Microsoft Entra access token is used.

## Project commands

```csharp
return await Migrator
    .ForScriptsIn(typeof(Program).Assembly)
    .WithCommand(GrantAdminCommand.Create)
    .RunAsync(args);
```

`Create` takes a `MigratorContext`, which has the shared `--connection` option and resolves the
connection string.

## Migrating from tests

```csharp
DatabaseUpgrader upgrader = new(connectionString, log);

foreach (var group in ScriptGroups.In(typeof(MyMigrator).Assembly).Migrated)
    upgrader.Upgrade(group);
```

## Develop

```bash
dotnet tool restore
dotnet build
dotnet test --solution PostgresMigrator.slnx
```

The tests need Docker.

## Release

Push a tag such as `v1.0.0`. The release workflow publishes that version to nuget.org.

It signs in with [trusted publishing](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing), so
there is no API key to store. That needs a policy on nuget.org for this repository and `release.yml`, and
a `NUGET_USER` repository variable with the nuget.org username.
