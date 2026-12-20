// <copyright file="ArubaFinancialCommunicationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>A financial communication.</summary>
public sealed record ArubaFinancialCommunicationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the type; the spelling follows the Aruba contract.</summary>
    public string ComunicationType { get; init; } = string.Empty;

    /// <summary>Gets the request at Aruba.</summary>
    public string? RequestId { get; init; }

    /// <summary>Gets the name of the file.</summary>
    public string? FileName { get; init; }

    /// <summary>Gets the file at Aruba.</summary>
    public string? FileId { get; init; }

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the result of the processing.</summary>
    public string? Result { get; init; }

    /// <summary>Gets the result of the notification.</summary>
    public string? NotifyResult { get; init; }

    /// <summary>Gets the result of the elaboration at the Tax Agency.</summary>
    public string? ElaboratedResult { get; init; }

    /// <summary>Gets when the Tax Agency issued the receipt.</summary>
    public DateTime? ReceiptAt { get; init; }

    /// <summary>Gets a value indicating whether Aruba keeps the proof of preservation.</summary>
    public bool PddAvailable { get; init; }

    /// <summary>Gets a value indicating whether the proof of preservation is stored.</summary>
    public bool HasPdd { get; init; }

    /// <summary>Gets the error.</summary>
    public string? Error { get; init; }

    /// <summary>Gets when the file was sent.</summary>
    public DateTime? SubmittedAt { get; init; }

    /// <summary>Gets when the state was last read from Aruba.</summary>
    public DateTime? LastCheckedAt { get; init; }
}
