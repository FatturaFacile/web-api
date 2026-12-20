// <copyright file="ArubaEsitoDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The answer of the buyer to a received invoice.</summary>
public sealed record ArubaEsitoDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the invoice the answer is about.</summary>
    public Guid? TransmissionId { get; init; }

    /// <summary>Gets the name of the invoice file.</summary>
    public string Filename { get; init; } = string.Empty;

    /// <summary>Gets the identifier of the invoice at the SDI.</summary>
    public string SdiId { get; init; } = string.Empty;

    /// <summary>Gets the answer (EC01 or EC02).</summary>
    public string Esito { get; init; } = string.Empty;

    /// <summary>Gets the reason of a refusal.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the name of the file of the answer.</summary>
    public string? EsitoFilename { get; init; }

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the code of the error.</summary>
    public string? ErrorCode { get; init; }

    /// <summary>Gets the description of the error.</summary>
    public string? ErrorDescription { get; init; }

    /// <summary>Gets when the answer was sent.</summary>
    public DateTime? SubmittedAt { get; init; }

    /// <summary>Gets when the state was last read from Aruba.</summary>
    public DateTime? LastCheckedAt { get; init; }

    /// <summary>Gets when the row was created.</summary>
    public DateTime? CreatedAt { get; init; }
}
