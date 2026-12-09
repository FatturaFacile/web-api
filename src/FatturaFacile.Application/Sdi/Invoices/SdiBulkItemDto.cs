// <copyright file="SdiBulkItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sdi.Invoices;

/// <summary>
/// The outcome of one invoice of a bulk transmission.
/// </summary>
/// <param name="InvoiceId">The invoice, as requested.</param>
/// <param name="InvoiceNumber">The number of the invoice, when it exists.</param>
/// <param name="Status">"sent" or "failed".</param>
/// <param name="SdiStatus">The SDI status.</param>
/// <param name="Errors">Why the invoice was not sent.</param>
public sealed record SdiBulkItemDto(string InvoiceId, string? InvoiceNumber, string Status, string? SdiStatus, IReadOnlyList<string> Errors)
{
    /// <summary>
    /// The status of a transmitted invoice.
    /// </summary>
    public const string Sent = "sent";

    /// <summary>
    /// The status of an invoice that was not transmitted.
    /// </summary>
    public const string Failed = "failed";
}
