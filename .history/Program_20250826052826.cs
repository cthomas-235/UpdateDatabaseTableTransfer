class Program
{
    static void Main()
    {
        var table = new Table
        {
            //Same table name for both databases.
            tableName = "TableName",

            //Same column names for both databases, used here to not repeat.
            columnsToUpdate = ["ColumnName1", "ColumnName2"],

            //Update based on where the primary key column name matches.
            primaryKeyColumnName = "ColumnPrimaryKeyName",

            //Enable/disable primary key column update change.
            primaryKeyColumnUpdate = false
        };


        //Use the Table class' properties.
        var tableMapper = new TableMapper(table);

        //Select from source database table.
        tableMapper.Select();

        //Update destination database table.
        tableMapper.Update();
    }
}