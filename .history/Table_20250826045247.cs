public class Table
{
    public string? TableName { get; init; }
    public string[]? columnsToUpdate { get; init; }
    public string? primaryKeyColumnName { get; init; }
    public bool primaryKeyColumnUpdate { get; init; }
}