// <copyright file="EbillTransmissionFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// The raw filters of the transmission log and the dashboard, as received.
/// </summary>
public sealed record EbillTransmissionFilter
{
    /// <summary>Gets the status.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the first creation date.</summary>
    public string? From { get; init; }

    /// <summary>Gets the last creation date.</summary>
    public string? To { get; init; }

    /// <summary>Gets the customer.</summary>
    public string? CustomerId { get; init; }

    /// <summary>Gets the invoice.</summary>
    public string? InvoiceId { get; init; }

    /// <summary>Gets the channel.</summary>
    public string? ChannelType { get; init; }

    /// <summary>Gets the text searched in the transaction, recipient and invoice number.</summary>
    public string? Search { get; init; }

    /// <summary>Gets the page number.</summary>
    public string? Page { get; init; }

    /// <summary>Gets the page size.</summary>
    public string? PerPage { get; init; }
}
