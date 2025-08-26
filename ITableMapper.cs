using System.Data;

public interface ITableMapper
 {
    DataTable Select();
    void Update();
 }