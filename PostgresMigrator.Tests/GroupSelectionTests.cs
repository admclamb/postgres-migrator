using PostgresMigrator.Commands;
using PostgresMigrator.Migrations;

namespace PostgresMigrator.Tests;

public class GroupSelectionTests
{
    [Fact]
    public void TryResolve_WithNoNamesSelectsEveryAllowedGroup()
    {
        bool resolved = GroupSelection.TryResolve([], TestScripts.Context.Groups.Migrated, out var selected);

        Assert.True(resolved);
        Assert.Equal(TestScripts.Context.Groups.Migrated, selected);
    }

    [Fact]
    public void TryResolve_MatchesNamesCaseInsensitively()
    {
        bool resolved = GroupSelection.TryResolve(["SCHEMA"], TestScripts.Context.Groups.Migrated, out var selected);

        Assert.True(resolved);
        Assert.Equal([TestScripts.Context.Groups.Schema], selected);
    }

    [Fact]
    public void TryResolve_KeepsTheAllowedOrderRatherThanTheRequestedOrder()
    {
        bool resolved = GroupSelection.TryResolve(
            ["reference", "schema"],
            TestScripts.Context.Groups.Migrated,
            out var selected
        );

        Assert.True(resolved);
        Assert.Equal(["schema", "reference"], selected.Select(group => group.Name));
    }

    [Fact]
    public void TryResolve_FailsOnAnUnknownName()
    {
        bool resolved = GroupSelection.TryResolve(["nonsense"], TestScripts.Context.Groups.Migrated, out var selected);

        Assert.False(resolved);
        Assert.Empty(selected);
    }

    [Fact]
    public void TryResolve_FailsWhenTheGroupIsRealButNotAllowedHere()
    {
        bool resolved = GroupSelection.TryResolve(["dev"], TestScripts.Context.Groups.Migrated, out var selected);

        Assert.False(resolved);
        Assert.Empty(selected);
    }

    [Fact]
    public void TryResolve_DeduplicatesARepeatedName()
    {
        bool resolved = GroupSelection.TryResolve(
            ["schema", "schema"],
            TestScripts.Context.Groups.Migrated,
            out var selected
        );

        Assert.True(resolved);
        Assert.Equal([TestScripts.Context.Groups.Schema], selected);
    }
}
