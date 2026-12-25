// <copyright file="BreakdownQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics;

/// <summary>A year against the year before by customer type, product or supplier.</summary>
/// <param name="Dimension">The dimension.</param>
/// <param name="Year">The year.</param>
public sealed record BreakdownQuery(string Dimension, string? Year) : IQuery<BreakdownDto>;
