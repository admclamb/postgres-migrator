using DbUp.Postgresql;

namespace PostgresMigrator.Migrations;

internal sealed class StandardConformingConnectionManager : PostgresqlConnectionManager
{
    public StandardConformingConnectionManager(string connectionString)
        : base(connectionString)
    {
        StandardConformingStrings = true;
    }
}
