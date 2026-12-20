// <copyright file="IntrastatInvoiceOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>What is not the usual of an invoice that the INTRASTAT tests store.</summary>
public sealed record IntrastatInvoiceOptions
{
    /// <summary>Gets a value indicating whether the document is a credit note.</summary>
    public bool CreditNote { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = "EUR";

    /// <summary>Gets the exchange rate to the euro, when the currency is not the euro.</summary>
    public decimal? Rate { get; init; }

    /// <summary>Gets the invoice a credit note corrects.</summary>
    public Guid? Related { get; init; }

    /// <summary>Gets the Incoterm of the invoice.</summary>
    public string? Incoterm { get; init; }

    /// <summary>Gets a value indicating whether the sales invoice is posted.</summary>
    public bool Post { get; init; } = true;
}
