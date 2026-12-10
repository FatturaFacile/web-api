// <copyright file="QuoteDiffChange.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// The old and the new value of a field of a modified line.
/// </summary>
/// <param name="From">The value in the first revision (a number, a boolean or the configuration selection).</param>
/// <param name="To">The value in the second revision.</param>
public sealed record QuoteDiffChange(object? From, object? To);
