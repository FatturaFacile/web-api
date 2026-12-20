// <copyright file="ArubaTransmissionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Domain.ArubaEInvoicing;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>An invoice sent or received through Aruba.</summary>
public sealed record ArubaTransmissionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the direction.</summary>
    public string Direction { get; init; } = string.Empty;

    /// <summary>Gets the identifier of the file at Aruba.</summary>
    public string? ArubaId { get; init; }

    /// <summary>Gets the name of the invoice file.</summary>
    public string Filename { get; init; } = string.Empty;

    /// <summary>Gets the identifier of the invoice at the SDI.</summary>
    public string? SdiId { get; init; }

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the numeric state code of Aruba.</summary>
    public int? StatusCode { get; init; }

    /// <summary>Gets the description of the state.</summary>
    public string? StatusDescription { get; init; }

    /// <summary>Gets a value indicating whether the state can not change any more.</summary>
    public bool IsFinal { get; init; }

    /// <summary>Gets the type of the document.</summary>
    public string? DocType { get; init; }

    /// <summary>Gets the type of the invoice.</summary>
    public string? InvoiceType { get; init; }

    /// <summary>Gets the sender.</summary>
    public ArubaPartyDto Sender { get; init; } = new(Description: null, VatCode: null, FiscalCode: null);

    /// <summary>Gets the receiver.</summary>
    public ArubaPartyDto Receiver { get; init; } = new(Description: null, VatCode: null, FiscalCode: null);

    /// <summary>Gets the number of the invoice.</summary>
    public string? InvoiceNumber { get; init; }

    /// <summary>Gets the date of the invoice.</summary>
    public DateOnly? InvoiceDate { get; init; }

    /// <summary>Gets the total of the invoice.</summary>
    public decimal? TotalDocument { get; init; }

    /// <summary>Gets a value indicating whether the file is signed.</summary>
    [JsonPropertyName("signed")]
    public bool IsSigned { get; init; }

    /// <summary>Gets a value indicating whether Aruba keeps the proof of preservation.</summary>
    public bool PddAvailable { get; init; }

    /// <summary>Gets a value indicating whether the XML file is stored.</summary>
    public bool HasXml { get; init; }

    /// <summary>Gets a value indicating whether the ZIP file is stored.</summary>
    public bool HasZip { get; init; }

    /// <summary>Gets a value indicating whether the proof of preservation is stored.</summary>
    public bool HasPdd { get; init; }

    /// <summary>Gets where the row came from.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets the code of the error found while reading the archive.</summary>
    public string? SyncErrorCode { get; init; }

    /// <summary>Gets the description of the error found while reading the archive.</summary>
    public string? SyncErrorDescription { get; init; }

    /// <summary>Gets the errors Aruba reported after it accepted the file.</summary>
    public IReadOnlyList<ArubaAsyncError> AsyncErrors { get; init; } = [];

    /// <summary>Gets why the import of the received invoice failed.</summary>
    public string? ImportError { get; init; }

    /// <summary>Gets the issued invoice that was sent.</summary>
    public Guid? InvoiceId { get; init; }

    /// <summary>Gets the received invoice that was imported.</summary>
    public Guid? PassiveInvoiceId { get; init; }

    /// <summary>Gets when the received invoice was imported.</summary>
    public DateTime? ImportedAt { get; init; }

    /// <summary>Gets when Aruba created the file.</summary>
    public DateTime? ArubaCreatedAt { get; init; }

    /// <summary>Gets when Aruba last changed the file.</summary>
    public DateTime? ArubaUpdatedAt { get; init; }

    /// <summary>Gets when the row was last aligned with Aruba.</summary>
    public DateTime? LastSyncedAt { get; init; }

    /// <summary>Gets the notifications; absent in lists.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<ArubaNotificationDto>? Notifications { get; init; }

    /// <summary>Gets the answers of the buyer; absent in lists.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<ArubaEsitoDto>? Esiti { get; init; }
}
