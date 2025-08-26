using Microsoft.Data.SqlClient;
using System.Data;

public class TableMapper : ITableMapper
{
    private const string _sourceConnectionString =
    "Data Source=DESKTOP-419JFLE;Initial Catalog=BDCustomer;Integrated Security=True;TrustServerCertificate=True;";

    private const string _destinationConnectionString =
    "Data Source=DESKTOP-419JFLE;Initial Catalog=BostonDynamics;Integrated Security=True;TrustServerCertificate=True;";

    //Holds the data.
    private DataTable dataTable
    { get; set; }


    //Use the Table class' set properties.
    private readonly Table _table;

    public TableMapper(Table table)
    {
        _table = table;
    }

    //For updating primary keys in case.
    private string setIdentityInsertOn => $"SET IDENTITY_INSERT {_table.tableName} ON";
    private string setIdentityInsertOff => $"SET IDENTITY_INSERT {_table.tableName} OFF";


    //Selects all data from a table.
    //Modify for only certain data if needed
    public DataTable Select()
    {
        try
        {
            using (SqlConnection sourceConnection = new SqlConnection(_sourceConnectionString))
            {
                //Column names to update are grouped into a string, separated by a comma.
                string setParametersList = string.Join(", ", _table.columnsToUpdate.Select(columnToChange => $"{columnToChange}"));

                sourceConnection.Open();

                string selectTableQuery =
                    $"SELECT {_table.primaryKeyColumnName}, {setParametersList}" +
                    $"\n" +
                    $"FROM {_table.tableName};";

                SqlCommand selectCommand = new SqlCommand(selectTableQuery, sourceConnection);

                Console.WriteLine(selectTableQuery);

                //Fill dataTable with data from the select query.
                SqlDataAdapter dataAdapter = new SqlDataAdapter(selectCommand);
                dataTable = new DataTable();
                dataAdapter.Fill(dataTable);

                return dataTable;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return dataTable;
        }
        finally
        {

        }

    }

    //Update data.
    public void Update()
    {
        try
        {
            using (SqlConnection destinationConnection = new SqlConnection(_destinationConnectionString))
            {
                destinationConnection.Open();

                //For overriding primary auto incrementing, if needed.
                string setIdentityInsertOn = "SET IDENTITY_INSERT Settings ON";
                string setIdentityInsertOff = "SET IDENTITY_INSERT Settings OFF";

                if (_table.primaryKeyColumnUpdate)
                {
                    SqlCommand setOnCmd = new SqlCommand(setIdentityInsertOn, destinationConnection);
                    setOnCmd.ExecuteNonQuery();
                }


                //Column names to update are grouped into a string, separated by a comma.
                string setParametersList = string.Join(", ", _table.columnsToUpdate.Select(columnToChange => $"[{columnToChange}] = @{columnToChange}"));

                //Loop through each row from data row.
                foreach (DataRow row in dataTable.Rows)
                {
                    //Update query using the provided column names and the same table name from the select query.
                    string UpdateQuery = "\n\n" +
                        $"UPDATE {_table.tableName}" +
                        "\n" +
                        $"SET {setParametersList}" +
                        "\n" +
                        $"WHERE [{_table.primaryKeyColumnName}] = @{_table.primaryKeyColumnName};";

                    Console.WriteLine(UpdateQuery);

                    using SqlCommand command = new SqlCommand(UpdateQuery, destinationConnection);
                    {
                        //Primary key column name for where.
                        command.Parameters.AddWithValue($"@{_table.primaryKeyColumnName}", row[$"{_table.primaryKeyColumnName}"]);

                        //Loop through the provided column names for setting/changing.
                        foreach (string columnToChange in _table.columnsToUpdate)
                        {
                            command.Parameters.AddWithValue($"@{columnToChange}", row[$"{columnToChange}"]);
                        }

                        command.ExecuteNonQuery();
                    }
                }

                //Setting auto incrementing off if it was turned on.
                if (_table.primaryKeyColumnUpdate)
                {
                    SqlCommand setOffCmd = new SqlCommand(setIdentityInsertOff, destinationConnection);
                    setOffCmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }

        Console.WriteLine("Data transfer complete.");
    }
}

