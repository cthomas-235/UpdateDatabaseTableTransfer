public class Table
{
    public string? tableName
    { get; set; }

    public string[]? columnsToUpdate
    { get; set; }

    public string? primaryKeyColumnName
    { get; set; }

    public bool primaryKeyColumnUpdate
    { get; set; }
}