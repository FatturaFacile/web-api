// <copyright file="ArubaDownloadDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>A request to download documents of invoices.</summary>
public sealed record ArubaDownloadDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the direction of the invoices.</summary>
    public string Direction { get; init; } = string.Empty;

    /// <summary>Gets the invoices.</summary>
    public IReadOnlyList<Guid> InvoiceIds { get; init; } = [];

    /// <summary>Gets the documents requested.</summary>
    public IReadOnlyList<string> Types { get; init; } = [];

    /// <summary>Gets the job at Aruba.</summary>
    public string? JobId { get; init; }

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the archive can be downloaded.</summary>
    public bool Ready { get; init; }

    /// <summary>Gets why the archive could not be prepared.</summary>
    public string? Error { get; init; }

    /// <summary>Gets when the archive was requested.</summary>
    public DateTime? RequestedAt { get; init; }

    /// <summary>Gets when the archive was stored.</summary>
    public DateTime? CompletedAt { get; init; }
}
