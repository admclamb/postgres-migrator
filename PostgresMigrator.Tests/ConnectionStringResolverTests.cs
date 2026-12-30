using PostgresMigrator.Infrastructure;

namespace PostgresMigrator.Tests;

public class ConnectionStringResolverTests
{
    private const string EnvironmentVariable = "ConnectionStrings__DefaultConnection";
    private const string FromEnvironment = "Host=from-environment;Database=stackduel;Username=postgres;Password=secret";
    private const string FromCommandLine = "Host=explicit;Database=stackduel;Username=postgres;Password=secret";

    [Fact]
    public void Resolve_PrefersTheCommandLineOverTheEnvironment()
    {
        using EnvironmentVariableScope environment = new(EnvironmentVariable, FromEnvironment);

        Assert.Equal(FromCommandLine, ConnectionStringResolver.Resolve(FromCommandLine, TestScripts.Context.Assembly));
    }

    [Fact]
    public void Resolve_FallsBackToTheEnvironmentWhenNoConnectionIsPassed()
    {
        using EnvironmentVariableScope environment = new(EnvironmentVariable, FromEnvironment);

        Assert.Equal(FromEnvironment, ConnectionStringResolver.Resolve(null, TestScripts.Context.Assembly));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Resolve_TreatsABlankCommandLineValueAsAbsent(string fromCommandLine)
    {
        using EnvironmentVariableScope environment = new(EnvironmentVariable, FromEnvironment);

        Assert.Equal(FromEnvironment, ConnectionStringResolver.Resolve(fromCommandLine, TestScripts.Context.Assembly));
    }
}
