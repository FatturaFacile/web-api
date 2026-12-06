// <copyright file="PriceTolerance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Settings;

/// <summary>
/// The invoice price tolerance that applies to a supplier.
/// </summary>
/// <param name="Percent">The tolerance in percent (the supplier figure, else the tenant one).</param>
/// <param name="Amount">The tolerance as an amount (always the tenant figure).</param>
public sealed record PriceTolerance(decimal Percent, decimal Amount);
