using PostgresMigrator.Migrations;

namespace PostgresMigrator.Tests;

public class ScriptGroupTests
{
    [Fact]
    public void JournalTable_IsNamedAfterTheGroup()
    {
        Assert.Equal("dbup_schema_journal", TestScripts.Context.Groups.Schema.JournalTable);
        Assert.Equal("dbup_reference_journal", TestScripts.Context.Groups.Reference.JournalTable);
    }

    [Fact]
    public void EveryGroup_JournalsIntoItsOwnTable()
    {
        string[] tables = [.. TestScripts.Context.Groups.All.Select(group => group.JournalTable)];

        Assert.Equal(tables.Length, tables.Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void Everything_IsTheMigrateGroupsFollowedByTheSeedGroups()
    {
        Assert.Equal(["schema", "reference", "dev", "e2e"], TestScripts.Context.Groups.All.Select(group => group.Name));
    }

    [Fact]
    public void Owns_MatchesOnlyItsOwnResourcePrefix()
    {
        Assert.True(
            TestScripts.Context.Groups.Schema.Owns("PostgresMigrator.Tests.Scripts.Schema.202601010000_init.sql")
        );
        Assert.False(
            TestScripts.Context.Groups.Schema.Owns("PostgresMigrator.Tests.Scripts.Reference.202601010000_init.sql")
        );
    }

    [Fact]
    public void ToScriptName_StripsTheResourcePrefix()
    {
        string scriptName = TestScripts.Context.Groups.Schema.ToScriptName(
            "PostgresMigrator.Tests.Scripts.Schema.202601010000_init.sql"
        );

        Assert.Equal("202601010000_init.sql", scriptName);
    }

    [Theory]
    [InlineData("Repeatable.views.sql", true)]
    [InlineData("202601010000_init.sql", false)]
    [InlineData("repeatable.views.sql", false)]
    public void IsRepeatable_RecognisesTheRepeatableFolder(string scriptName, bool expected)
    {
        Assert.Equal(expected, ScriptGroup.IsRepeatable(scriptName));
    }

    [Fact]
    public void Load_ReadsTheEmbeddedSchemaScripts()
    {
        var scripts = EmbeddedScriptSource.Load(TestScripts.Context.Groups.Schema);

        Assert.NotEmpty(scripts);
        Assert.All(scripts, script => Assert.False(string.IsNullOrWhiteSpace(script.Contents)));
    }

    [Fact]
    public void Load_OrdersScriptsByName()
    {
        string[] names =
        [
            .. EmbeddedScriptSource.Load(TestScripts.Context.Groups.Schema).Select(script => script.Name),
        ];

        Assert.Equal([.. names.OrderBy(name => name, StringComparer.Ordinal)], names);
    }
}
