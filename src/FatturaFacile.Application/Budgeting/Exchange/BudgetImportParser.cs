// <copyright file="BudgetImportParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Budgeting.Lines;

namespace FatturaFacile.Application.Budgeting.Exchange;

/// <summary>Checks the rows of an import; a file with any problem yields no cells.</summary>
public static partial class BudgetImportParser
{
    private const decimal MaxAmount = 9_999_999_999_999m;

    private const decimal MaxQuantity = 999_999_999_999m;

    [GeneratedRegex(@"^-?\d+,\d+\z", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 100)]
    private static partial Regex CommaDecimal { get; }

    /// <summary>Parses the data rows under the header.</summary>
    /// <param name="header">The header row.</param>
    /// <param name="rows">The data rows.</param>
    /// <param name="codes">The known codes.</param>
    /// <param name="slots">The columns of the version, 12 or 4.</param>
    /// <returns>The cells and the problems.</returns>
    public static (IReadOnlyList<BudgetImportCell> Cells, IReadOnlyList<BudgetImportIssue> Issues) Parse(
        BudgetSheetRow header,
        IReadOnlyList<BudgetSheetRow> rows,
        BudgetImportCodes codes,
        int slots)
    {
        ArgumentNullException.ThrowIfNull(header);
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(codes);
        var issues = new List<BudgetImportIssue>();
        var columns = Columns(header);
        string[] required = [BudgetImportFile.AccountCode, BudgetImportFile.Period, BudgetImportFile.Amount];
        issues.AddRange(required.Where(c => !columns.ContainsKey(c)).Select(c => new BudgetImportIssue(1, c, "missing_column", "The column :value is missing.", c)));
        if (issues.Count > 0)
        {
            return ([], issues);
        }

        var cells = new List<BudgetImportCell>();
        var seen = new Dictionary<(BudgetLineKey Key, int Slot), int>();
        foreach (var row in rows)
        {
            var cell = Cell(row, columns, codes, slots, issues);
            if (cell is null)
            {
                continue;
            }

            if (seen.TryGetValue((cell.Key, cell.Slot), out var earlier))
            {
                issues.Add(new BudgetImportIssue(row.Number, BudgetImportFile.Period, "duplicate", "This row repeats row :value.", earlier.ToString(CultureInfo.InvariantCulture)));
                continue;
            }

            seen.Add((cell.Key, cell.Slot), row.Number);
            cells.Add(cell);
        }

        return issues.Count == 0 ? (cells, issues) : ([], issues);
    }

    /// <summary>The value of a column of a row; empty when the file does not have it.</summary>
    /// <param name="row">The row.</param>
    /// <param name="columns">The columns of the header.</param>
    /// <param name="column">The column.</param>
    /// <returns>The text.</returns>
    public static string Value(BudgetSheetRow row, IReadOnlyDictionary<string, int> columns, string column)
    {
        ArgumentNullException.ThrowIfNull(row);
        ArgumentNullException.ThrowIfNull(columns);
        return columns.TryGetValue(column, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : string.Empty;
    }

    /// <summary>The positions of the columns named by the header.</summary>
    /// <param name="header">The header.</param>
    /// <returns>The positions by lower case name.</returns>
    public static IReadOnlyDictionary<string, int> Columns(BudgetSheetRow header)
    {
        ArgumentNullException.ThrowIfNull(header);
        var columns = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        for (var index = 0; index < header.Cells.Count; index++)
        {
            columns[header.Cells[index].Trim()] = index;
        }

        return columns;
    }

    private static BudgetImportCell? Cell(BudgetSheetRow row, IReadOnlyDictionary<string, int> columns, BudgetImportCodes codes, int slots, List<BudgetImportIssue> issues)
    {
        var before = issues.Count;
        var accountCode = Value(row, columns, BudgetImportFile.AccountCode);
        if (!codes.Accounts.TryGetValue(accountCode, out var account))
        {
            issues.Add(new BudgetImportIssue(row.Number, BudgetImportFile.AccountCode, "account_unknown", "The account :value does not exist.", accountCode));
        }

        var center = Lookup(row, columns, codes.CostCenters, BudgetImportFile.CostCenterCode, "cost_center_unknown", "The cost center :value does not exist.", issues);
        var project = Lookup(row, columns, codes.Projects, BudgetImportFile.ProjectNumber, "project_unknown", "The project :value does not exist.", issues);
        if (!int.TryParse(Value(row, columns, BudgetImportFile.Period), NumberStyles.None, CultureInfo.InvariantCulture, out var slot) || slot < 1 || slot > slots)
        {
            issues.Add(new BudgetImportIssue(row.Number, BudgetImportFile.Period, "period_invalid", "The period must be between 1 and :value.", slots.ToString(CultureInfo.InvariantCulture)));
        }

        var amount = Number(Value(row, columns, BudgetImportFile.Amount), MaxAmount);
        if (amount is null)
        {
            issues.Add(new BudgetImportIssue(row.Number, BudgetImportFile.Amount, "amount_invalid", "The amount is not a valid positive number."));
        }

        var quantity = Optional(row, columns, BudgetImportFile.Quantity, issues);
        var price = Optional(row, columns, BudgetImportFile.UnitPrice, issues);
        if (issues.Count > before)
        {
            return null;
        }

        var notes = Value(row, columns, BudgetImportFile.Notes);
        return new BudgetImportCell(
            new BudgetLineKey(account, center, project),
            slot,
            Math.Round(amount!.Value, 2, MidpointRounding.ToZero),
            quantity,
            price,
            notes.Length == 0 ? null : notes[..Math.Min(notes.Length, 500)]);
    }

    private static Guid? Lookup(
        BudgetSheetRow row,
        IReadOnlyDictionary<string, int> columns,
        IReadOnlyDictionary<string, Guid> ids,
        string column,
        string key,
        string fallback,
        List<BudgetImportIssue> issues)
    {
        var code = Value(row, columns, column);
        if (code.Length == 0)
        {
            return null;
        }

        if (ids.TryGetValue(code, out var id))
        {
            return id;
        }

        issues.Add(new BudgetImportIssue(row.Number, column, key, fallback, code));
        return null;
    }

    private static decimal? Optional(BudgetSheetRow row, IReadOnlyDictionary<string, int> columns, string column, List<BudgetImportIssue> issues)
    {
        var text = Value(row, columns, column);
        if (text.Length == 0)
        {
            return null;
        }

        var number = Number(text, MaxQuantity);
        if (number is null)
        {
            issues.Add(new BudgetImportIssue(row.Number, column, "number_invalid", "The value is not a valid positive number."));
        }

        return number;
    }

    private static decimal? Number(string value, decimal max)
    {
        var text = value.Replace(" ", string.Empty, StringComparison.Ordinal);
        if (CommaDecimal.IsMatch(text))
        {
            text = text.Replace(',', '.');
        }

        return decimal.TryParse(text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var number) && number >= 0m && number <= max
            ? number
            : null;
    }
}
