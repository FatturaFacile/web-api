// <copyright file="CapturedStatement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>A slow statement of the current request.</summary>
/// <param name="Fingerprint">The fingerprint.</param>
/// <param name="Sql">The normalized statement.</param>
/// <param name="RawSql">The statement as executed.</param>
/// <param name="Parameters">The parameters.</param>
/// <param name="DurationMs">The duration.</param>
/// <param name="Provider">The database provider.</param>
public sealed record CapturedStatement(string Fingerprint, string Sql, string RawSql, IReadOnlyList<SqlParameterValue> Parameters, double DurationMs, string? Provider);
