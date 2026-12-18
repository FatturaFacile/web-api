// <copyright file="AnomalyFinding.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>What a rule found, before it is bound to an employee.</summary>
/// <param name="Code">The code (see <see cref="ReconciliationAnomalyCodes"/>).</param>
/// <param name="Date">The day, as yyyy-MM-dd.</param>
/// <param name="Details">The facts of the anomaly.</param>
public sealed record AnomalyFinding(string Code, string? Date, IReadOnlyDictionary<string, object?> Details);
