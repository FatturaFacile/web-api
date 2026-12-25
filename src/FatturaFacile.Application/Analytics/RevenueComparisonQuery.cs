// <copyright file="RevenueComparisonQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics;

/// <summary>Monthly net revenue against the year before.</summary>
/// <param name="Year">The year; the current one by default.</param>
public sealed record RevenueComparisonQuery(string? Year) : IQuery<RevenueComparisonDto>;
