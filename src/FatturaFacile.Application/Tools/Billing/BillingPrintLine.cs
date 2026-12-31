// <copyright file="BillingPrintLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>A line as printed.</summary>
/// <param name="Description">The lines of the description.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The price of one unit.</param>
/// <param name="VatRate">The VAT rate.</param>
/// <param name="Amount">The amount; none for a line of text.</param>
public sealed record BillingPrintLine(IReadOnlyList<string> Description, decimal? Quantity, decimal? UnitPrice, decimal VatRate, decimal? Amount);
