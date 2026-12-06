// <copyright file="FrozenRate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// The exchange rate resolved for a document at issue.
/// </summary>
/// <param name="Rate">The units of the accounting currency for one unit of the document currency.</param>
/// <param name="Source">Where the rate comes from (see <see cref="InvoiceExchangeRateSources"/>).</param>
/// <param name="Date">The date of the rate: the document date, or the day of the latest earlier rate.</param>
public readonly record struct FrozenRate(decimal Rate, string Source, DateOnly Date);
