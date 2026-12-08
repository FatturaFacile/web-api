// <copyright file="ItalianVatDateRange.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// A period of days, both ends included.
/// </summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record ItalianVatDateRange(DateOnly From, DateOnly To);
