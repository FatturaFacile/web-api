// <copyright file="SelfInvoiceRate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Esterometro;

/// <summary>The exchange rate to the euro that a self-invoice uses.</summary>
/// <param name="Rate">The rate.</param>
/// <param name="Date">The day of the rate.</param>
/// <param name="Source">Where it comes from: "EUR", "manual" or "ECB".</param>
public sealed record SelfInvoiceRate(decimal Rate, DateOnly Date, string Source);
