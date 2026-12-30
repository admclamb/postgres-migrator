namespace PostgresMigrator.Tests;

internal static class TestScripts
{
    public static MigratorContext Context { get; } = new(typeof(TestScripts).Assembly);
}
