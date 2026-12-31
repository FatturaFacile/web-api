// <copyright file="QueryPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>The outcome of a plan request.</summary>
/// <param name="Status">The status, one of the plan statuses.</param>
/// <param name="Json">The sanitized plan.</param>
public sealed record QueryPlan(string Status, string? Json);
