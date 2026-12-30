using System.CommandLine;

namespace PostgresMigrator.Tests.Commands;

[Collection(ConsoleTestCollection.Name)]
public sealed class MigratorTests(MigratorFixture postgres) : IDisposable
{
    private readonly ConsoleScope _console = new();

    [Fact]
    public async Task Run_MigratesWithTheScriptsOfTheGivenAssembly()
    {
        string database = await postgres.CreateDatabaseAsync();

        int exitCode = await RunAsync("migrate", "--connection", database);

        Assert.Equal(ExitCodes.Success, exitCode);
        Assert.True(await MigratorFixture.TableExistsAsync(database, "items"));
    }

    [Fact]
    public async Task Run_OffersCommandsAddedByTheProject()
    {
        string database = postgres.MissingDatabase();
        string? resolved = null;

        int exitCode = await Migrator
            .ForScriptsIn(typeof(MigratorTests).Assembly)
            .WithCommand(context =>
            {
                Command command = new("custom") { Options = { context.ConnectionOption } };
                command.SetAction(parseResult =>
                {
                    resolved = context.ResolveConnectionString(parseResult);
                    return 7;
                });
                return command;
            })
            .RunAsync(["custom", "--connection", database], TestContext.Current.CancellationToken);

        Assert.Equal(7, exitCode);
        Assert.Equal(database, resolved);
    }

    [Fact]
    public async Task Run_ExplainsAMissingConnectionString()
    {
        using EnvironmentVariableScope environment = new("ConnectionStrings__DefaultConnection", null);

        int exitCode = await RunAsync("status");

        Assert.Equal(ExitCodes.Failure, exitCode);
        Assert.Contains("No connection string.", _console.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Run_ReportsAnUnexpectedFailure()
    {
        int exitCode = await RunAsync("status", "--connection", "not a connection string");

        Assert.Equal(ExitCodes.Failure, exitCode);
        Assert.Contains("Unexpected failure", _console.Output, StringComparison.Ordinal);
    }

    public void Dispose() => _console.Dispose();

    private static Task<int> RunAsync(params string[] args) =>
        Migrator.ForScriptsIn(typeof(MigratorTests).Assembly).RunAsync(args, TestContext.Current.CancellationToken);
}
