// <copyright file="PeriodWindow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>An inclusive range of days.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record PeriodWindow(DateOnly From, DateOnly To);
