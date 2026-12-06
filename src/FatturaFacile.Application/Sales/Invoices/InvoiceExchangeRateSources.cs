// <copyright file="InvoiceExchangeRateSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Where the exchange rate of an invoice comes from ("invoices.exchange_rate_source").
/// </summary>
public static class InvoiceExchangeRateSources
{
    /// <summary>
    /// The rate was stated on the document by the request.
    /// </summary>
    public const string Document = "document";

    /// <summary>
    /// The document is in the accounting currency of the company: its rate is one.
    /// </summary>
    public const string AccountingCurrency = "accounting_currency";

    /// <summary>
    /// The rate was taken from the exchange rates of the company (direct, inverted or crossed through the euro).
    /// </summary>
    public const string Service = "exchange_rate_service";
}
