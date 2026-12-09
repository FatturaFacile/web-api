// <copyright file="AgentInvoiceOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The choices of an invoice seeded for the commission ledger tests.
/// </summary>
public sealed record AgentInvoiceOptions
{
    /// <summary>Gets the gross total; the net total when empty.</summary>
    public decimal? Gross { get; init; }

    /// <summary>Gets the invoice type.</summary>
    public string Type { get; init; } = InvoiceTypes.Standard;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = AgentCommissionsLedgerSupport.Currency;

    /// <summary>Gets the invoice a credit note corrects.</summary>
    public Guid? Related { get; init; }

    /// <summary>Gets the sales order of the invoice.</summary>
    public Guid? Order { get; init; }

    /// <summary>Gets the product of every line.</summary>
    public Guid? Product { get; init; }

    /// <summary>Gets the number; a generated one when empty.</summary>
    public string? Number { get; init; }

    /// <summary>Gets a value indicating whether the invoice stays a draft.</summary>
    public bool Draft { get; init; }
}
