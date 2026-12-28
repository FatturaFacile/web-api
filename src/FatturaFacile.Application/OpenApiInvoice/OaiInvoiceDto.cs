// <copyright file="OaiInvoiceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>An electronic invoice.</summary>
public sealed record OaiInvoiceDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the country.</summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>Gets the identifier at the service.</summary>
    public string? RemoteId { get; init; }

    /// <summary>Gets the direction.</summary>
    public string Direction { get; init; } = string.Empty;

    /// <summary>Gets the state.</summary>
    public string State { get; init; } = string.Empty;

    /// <summary>Gets the status of the exchange.</summary>
    public string? ExternalStatus { get; init; }

    /// <summary>Gets the fiscal identifier.</summary>
    public string? FiscalId { get; init; }

    /// <summary>Gets the document type.</summary>
    public string? DocumentType { get; init; }

    /// <summary>Gets the document number.</summary>
    public string? DocumentNumber { get; init; }

    /// <summary>Gets the issue date.</summary>
    public DateOnly? IssueDate { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the total without tax.</summary>
    [FixedScaleDecimal(2)]
    public decimal? TotalAmountExcludingTax { get; init; }

    /// <summary>Gets the tax.</summary>
    [FixedScaleDecimal(2)]
    public decimal? TotalTaxAmount { get; init; }

    /// <summary>Gets the total with tax.</summary>
    [FixedScaleDecimal(2)]
    public decimal? TotalAmountIncludingTax { get; init; }

    /// <summary>Gets the transmission identifier.</summary>
    public string? TransmissionId { get; init; }

    /// <summary>Gets the sender.</summary>
    public JsonElement? Sender { get; init; }

    /// <summary>Gets the recipient.</summary>
    public JsonElement? Recipient { get; init; }

    /// <summary>Gets the details of the exchange.</summary>
    public JsonElement? Details { get; init; }

    /// <summary>Gets the attachments, without their download addresses.</summary>
    public JsonElement? Attachments { get; init; }

    /// <summary>Gets a value indicating whether the XML can be downloaded.</summary>
    public bool HasXml { get; init; }

    /// <summary>Gets a value indicating whether the courtesy PDF can be downloaded.</summary>
    public bool HasPdf { get; init; }

    /// <summary>Gets the reference to a document of this application.</summary>
    public string? LocalInvoiceId { get; init; }

    /// <summary>Gets a value indicating whether it is a sandbox simulation.</summary>
    public bool Simulated { get; init; }

    /// <summary>Gets the transmission attempts.</summary>
    public int Attempts { get; init; }

    /// <summary>Gets the error code.</summary>
    public string? ErrorCode { get; init; }

    /// <summary>Gets the error message.</summary>
    public string? ErrorMessage { get; init; }

    /// <summary>Gets when the service accepted the transmission.</summary>
    public DateTime? TransmittedAt { get; init; }

    /// <summary>Gets when the service last answered.</summary>
    public DateTime? LastSyncedAt { get; init; }

    /// <summary>Gets when the row was created.</summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>Gets the timeline; only on a single invoice.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<OaiInvoiceEventDto>? Events { get; init; }
}
