// <copyright file="MigrationRowResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>A mapped row and its problems.</summary>
/// <param name="Values">The values by field, dates and numbers in invariant form.</param>
/// <param name="Issues">The problems.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "MA0016:Prefer using collection abstraction instead of implementation", Justification = "Both are filled while the row is checked.")]
public sealed record MigrationRowResult(Dictionary<string, string> Values, List<MigrationIssue> Issues);
