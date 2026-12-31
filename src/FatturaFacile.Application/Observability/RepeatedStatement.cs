// <copyright file="RepeatedStatement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>A read and how often the current request ran it.</summary>
/// <param name="Fingerprint">The fingerprint.</param>
/// <param name="Sql">The normalized statement.</param>
/// <param name="Count">The executions.</param>
/// <param name="TotalMs">The total duration.</param>
public sealed record RepeatedStatement(string Fingerprint, string Sql, int Count, double TotalMs);
