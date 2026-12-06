// <copyright file="PrivacyDataMapLinkedRecordDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Compliance.DataMap;

/// <summary>
/// A table that references a subject without personal columns of its own.
/// </summary>
/// <param name="Table">The table name.</param>
/// <param name="SubjectTypes">The kinds of subject it references.</param>
/// <param name="Retention">The retention class.</param>
/// <param name="RetentionNote">The explanation of the retention.</param>
public sealed record PrivacyDataMapLinkedRecordDto(string Table, IReadOnlyList<string> SubjectTypes, string Retention, string RetentionNote);
