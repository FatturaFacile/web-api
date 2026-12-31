// <copyright file="BulkRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>One processed row of a file.</summary>
/// <param name="number">The row number in the file.</param>
[SuppressMessage("Design", "MA0016:Prefer using collection abstraction instead of implementation", Justification = "A mutable working buffer of the row processor.")]
public sealed class BulkRow(int number)
{
    /// <summary>Gets the row number.</summary>
    public int Number { get; } = number;

    /// <summary>Gets the cells by header.</summary>
    public Dictionary<string, string?> Raw { get; } = [with(StringComparer.Ordinal)];

    /// <summary>Gets the normalized texts by field.</summary>
    public Dictionary<string, string?> Display { get; } = [with(StringComparer.Ordinal)];

    /// <summary>Gets the parsed values by column, of the mapped fields.</summary>
    public Dictionary<string, string?> Values { get; } = [with(StringComparer.Ordinal)];

    /// <summary>Gets the defaults of a new record by column.</summary>
    public Dictionary<string, string> Defaults { get; } = [with(StringComparer.Ordinal)];

    /// <summary>Gets the issues.</summary>
    public List<BulkIssue> Issues { get; } = [];

    /// <summary>Gets or sets the record the row duplicates; an empty id means an earlier row of the file.</summary>
    public Guid? DuplicateOf { get; set; }

    /// <summary>Gets or sets the record the row created.</summary>
    public Guid CreatedId { get; set; }

    /// <summary>Gets a value indicating whether the row is rejected.</summary>
    public bool HasErrors => Issues.Exists(i => string.Equals(i.Severity, BulkQualityCatalog.Error, StringComparison.Ordinal));

    /// <summary>Gets a value indicating whether the row has warnings.</summary>
    public bool HasWarnings => Issues.Exists(i => string.Equals(i.Severity, BulkQualityCatalog.Warning, StringComparison.Ordinal));

    /// <summary>Gets the status: error, duplicate, warning or valid.</summary>
    public string Status
    {
        get
        {
            if (HasErrors)
            {
                return "error";
            }

            var accepted = HasWarnings ? "warning" : "valid";
            return DuplicateOf is null ? accepted : "duplicate";
        }
    }

    /// <summary>Gets the values of a new record: the defaults overlaid with the filled cells.</summary>
    /// <returns>The values by column.</returns>
    public Dictionary<string, string?> Effective()
    {
        var values = Defaults.ToDictionary(p => p.Key, p => (string?)p.Value, StringComparer.Ordinal);
        foreach (var (column, value) in Values)
        {
            if (value is not null)
            {
                values[column] = value;
            }
        }

        return values;
    }
}
