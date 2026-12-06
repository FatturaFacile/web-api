// <copyright file="PersonalDataLinkedRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// A table that references a subject without holding personal columns of its own (quotes, returns...): it belongs to the
/// data map and is kept when the subject is erased.
/// </summary>
/// <param name="Table">The table name.</param>
/// <param name="SubjectTypes">The kinds of subject it references.</param>
/// <param name="Retention">The retention class.</param>
/// <param name="Note">The explanation of the retention.</param>
public sealed record PersonalDataLinkedRecord(string Table, IReadOnlyList<string> SubjectTypes, PersonalDataRetention Retention, string Note);
