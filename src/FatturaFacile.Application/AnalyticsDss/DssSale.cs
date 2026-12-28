// <copyright file="DssSale.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>One posted sales invoice in the reporting currency; credit notes carry negative amounts.</summary>
public sealed record DssSale
{
    /// <summary>Gets the invoice.</summary>
    public Guid InvoiceId { get; init; }

    /// <summary>Gets the legal entity.</summary>
    public Guid LegalEntityId { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid CounterpartyId { get; init; }

    /// <summary>Gets the sales channel.</summary>
    public string Channel { get; init; } = string.Empty;

    /// <summary>Gets the invoice date.</summary>
    public DateOnly Date { get; init; }

    /// <summary>Gets the due date.</summary>
    public DateOnly? DueDate { get; init; }

    /// <summary>Gets the day the invoice was settled.</summary>
    public DateOnly? PaidDate { get; init; }

    /// <summary>Gets a value indicating whether an amount is still open.</summary>
    public bool IsOpen { get; init; }

    /// <summary>Gets the net amount.</summary>
    public decimal Net { get; init; }

    /// <summary>Gets the discount.</summary>
    public decimal Discount { get; init; }
}
