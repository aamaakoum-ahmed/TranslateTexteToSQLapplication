using System;
using System.Collections.Generic;

namespace TranslateToSql.Api.Translate.Dtos;

public class ConfirmResponse
{
    public bool Executed { get; set; }
    public string[] Columns { get; set; } = Array.Empty<string>();
    public List<Dictionary<string, object?>> Rows { get; set; } = new();
    public int RowCount { get; set; }
    public string? Message { get; set; }
}