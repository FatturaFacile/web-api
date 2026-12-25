// <copyright file="KpiFigure.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics;

/// <summary>What an indicator says about a period.</summary>
/// <param name="Value">The value; <see langword="null"/> when there is nothing to report.</param>
/// <param name="Details">The details, keyed as sent.</param>
public sealed record KpiFigure(string? Value, IReadOnlyDictionary<string, object?> Details);
