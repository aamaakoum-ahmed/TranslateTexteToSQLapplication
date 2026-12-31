using System.Collections.Generic;

namespace TranslateToSql.Api.Schema.Dtos;

public class ColumnSchemaDto
{
    public string Name { get; set; } = string.Empty;
    public string Type {  get; set; } = string.Empty;
    public bool Nullable { get; set; } 
}

public class TableSchemaDto
{
    public string Name { get; set; } = string.Empty;
    public int ApproxRows { get; set; }
    public List<ColumnSchemaDto> Columns { get; set; } = new();

}

public class TablesResponseDto
{
    public List<TableSchemaDto> Tables { get; set; } = new();
}