// <copyright file="PersonalDataEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// A table of the personal data register: its personal columns, retention class and the subjects it belongs to.
/// </summary>
/// <param name="Table">The table name (also the key of the entry).</param>
/// <param name="Models">The entity types stored in the table.</param>
/// <param name="Label">The display name.</param>
/// <param name="Category">The category of the data.</param>
/// <param name="PersonalColumns">The columns holding personal data.</param>
/// <param name="Retention">The retention class.</param>
/// <param name="RetentionNote">The explanation of the retention.</param>
/// <param name="SubjectTypes">The kinds of subject the rows belong to.</param>
/// <param name="AgeColumn">The timestamp column used to age the rows out, or <see langword="null"/>.</param>
public sealed record PersonalDataEntry(
    string Table,
    IReadOnlyList<string> Models,
    string Label,
    string Category,
    IReadOnlyList<string> PersonalColumns,
    PersonalDataRetention Retention,
    string RetentionNote,
    IReadOnlyList<string> SubjectTypes,
    string? AgeColumn = null)
{
    /// <summary>
    /// Gets a value indicating whether a retention policy can be defined: erasable data with an age column and personal columns.
    /// </summary>
    public bool SupportsRetentionPolicy => Retention == PersonalDataRetention.Erasable && AgeColumn is not null && PersonalColumns.Count > 0;
}
