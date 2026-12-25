// <copyright file="CustomsCertificateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>A preferential origin certificate.</summary>
public sealed record CustomsCertificateDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the type.</summary>
    public string CertificateType { get; init; } = string.Empty;

    /// <summary>Gets the number.</summary>
    public string CertificateNumber { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether a valid certificate is past its validity.</summary>
    public bool IsExpired { get; init; }

    /// <summary>Gets the invoice.</summary>
    public Guid InvoiceId { get; init; }

    /// <summary>Gets the declaration.</summary>
    public Guid? DeclarationId { get; init; }

    /// <summary>Gets the free trade agreement.</summary>
    public Guid? FreeTradeAgreementId { get; init; }

    /// <summary>Gets the code of the agreement.</summary>
    public string? AgreementCode { get; init; }

    /// <summary>Gets the name of the exporter.</summary>
    public string ExporterName { get; init; } = string.Empty;

    /// <summary>Gets the address of the exporter.</summary>
    public string? ExporterAddress { get; init; }

    /// <summary>Gets the country of the exporter.</summary>
    public string ExporterCountry { get; init; } = string.Empty;

    /// <summary>Gets the identifier of the exporter.</summary>
    public string? ExporterIdentifier { get; init; }

    /// <summary>Gets the name of the consignee.</summary>
    public string ConsigneeName { get; init; } = string.Empty;

    /// <summary>Gets the address of the consignee.</summary>
    public string? ConsigneeAddress { get; init; }

    /// <summary>Gets the country of the consignee.</summary>
    public string ConsigneeCountry { get; init; } = string.Empty;

    /// <summary>Gets the country of origin.</summary>
    public string OriginCountry { get; init; } = string.Empty;

    /// <summary>Gets the country of destination.</summary>
    public string DestinationCountry { get; init; } = string.Empty;

    /// <summary>Gets the transport details.</summary>
    public string? TransportDetails { get; init; }

    /// <summary>Gets the remarks.</summary>
    public string? Remarks { get; init; }

    /// <summary>Gets the number of the invoice.</summary>
    public string? InvoiceNumber { get; init; }

    /// <summary>Gets the date of the invoice.</summary>
    public DateOnly? InvoiceDate { get; init; }

    /// <summary>Gets the currency.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the issuing authority.</summary>
    public string IssuingAuthority { get; init; } = string.Empty;

    /// <summary>Gets the place of issue.</summary>
    public string? IssuingPlace { get; init; }

    /// <summary>Gets the day of issue.</summary>
    public DateOnly IssuedOn { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public DateOnly ValidFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public DateOnly ValidUntil { get; init; }

    /// <summary>Gets the origin evaluation at the time of issue.</summary>
    public CustomsCertificateEvaluationDto? Evaluation { get; init; }

    /// <summary>Gets when the certificate stopped being valid.</summary>
    public DateTime? CancelledAt { get; init; }

    /// <summary>Gets why.</summary>
    public string? CancellationReason { get; init; }

    /// <summary>Gets the certificate this one replaces.</summary>
    public Guid? ReplacesId { get; init; }

    /// <summary>Gets the certificate that replaced this one.</summary>
    public Guid? ReplacedById { get; init; }

    /// <summary>Gets when the certificate was made.</summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>Gets when the certificate changed.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets the goods lines, of one certificate.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<CustomsCertificateLineDto>? Lines { get; init; }

    /// <summary>Gets the number of goods lines, in the list.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? LinesCount { get; init; }
}
