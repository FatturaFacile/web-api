// <copyright file="SwissBox.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// A box of the Swiss VAT return (ESTV).
/// </summary>
/// <param name="Code">The box number, such as "399".</param>
/// <param name="Label">The description of the box.</param>
/// <param name="Amount">The amount.</param>
public sealed record SwissBox(string Code, string Label, decimal Amount);
