// <copyright file="DraftLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Executors;

/// <summary>
/// A line of a draft quote or purchase order that passed the checks of <see cref="DraftReader"/>.
/// </summary>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity, at least 0.0001.</param>
/// <param name="UnitPrice">The unit price, not negative.</param>
/// <param name="TaxRate">The tax rate, from 0 to 100.</param>
/// <param name="Uom">The unit of measure.</param>
public sealed record DraftLine(string Description, decimal Quantity, decimal UnitPrice, decimal TaxRate, string? Uom);
