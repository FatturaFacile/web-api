// <copyright file="PrivacyDataMapTableDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Compliance.DataMap;

/// <summary>
/// A registered table of the data map.
/// </summary>
/// <param name="Table">The table name.</param>
/// <param name="Label">The display name.</param>
/// <param name="Category">The category of the data.</param>
/// <param name="Models">The entity types stored in the table.</param>
/// <param name="PersonalColumns">The columns holding personal data.</param>
/// <param name="UndeclaredPersonalColumns">The personal-looking columns the register does not declare (none without a schema scan).</param>
/// <param name="SubjectTypes">The kinds of subject the rows belong to.</param>
/// <param name="Retention">The retention class.</param>
/// <param name="RetentionNote">The explanation of the retention.</param>
/// <param name="RetentionPolicyAvailable">Whether a retention policy can be defined.</param>
/// <param name="Rows">The rows the company holds.</param>
public sealed record PrivacyDataMapTableDto(
    string Table,
    string Label,
    string Category,
    IReadOnlyList<string> Models,
    IReadOnlyList<string> PersonalColumns,
    IReadOnlyList<string> UndeclaredPersonalColumns,
    IReadOnlyList<string> SubjectTypes,
    string Retention,
    string RetentionNote,
    bool RetentionPolicyAvailable,
    int Rows);
