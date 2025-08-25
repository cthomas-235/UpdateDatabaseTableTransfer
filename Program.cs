class Program
{
    static void Main()
    {
        var table = new Table();

        //Same table name for both databases.
        table.tableName = "TableName";

        //Same column names for both databases.
        table.columnsToUpdate = ["ColumnName1", "ColumnName2"];

        //Update based on where the primary key column name matches.
        table.primaryKeyColumnName = "PrimaryId";

        //Enable/disable primary key column update change.
        table.primaryKeyColumnUpdate = false;

        var tableMapper = new TableMapper(table);

        //Select from source database table.
        tableMapper.Select();

        //Update destination database table.
        tableMapper.Update();
    }
}