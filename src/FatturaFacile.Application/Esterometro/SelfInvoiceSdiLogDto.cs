// <copyright file="SelfInvoiceSdiLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Esterometro;

/// <summary>An event of the history of a self-invoice.</summary>
public sealed record SelfInvoiceSdiLogDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the kind of event.</summary>
    public string EventType { get; init; } = string.Empty;

    /// <summary>Gets the status before the event.</summary>
    public string? FromStatus { get; init; }

    /// <summary>Gets the status after the event.</summary>
    public string? ToStatus { get; init; }

    /// <summary>Gets the identifier SDI gave to the transmission.</summary>
    public string? SdiIdentificativo { get; init; }

    /// <summary>Gets the name of the file.</summary>
    public string? SdiFilename { get; init; }

    /// <summary>Gets the error code.</summary>
    public string? ErrorCode { get; init; }

    /// <summary>Gets the error description.</summary>
    public string? ErrorDescription { get; init; }

    /// <summary>Gets when the event happened.</summary>
    public DateTime? CreatedAt { get; init; }
}
