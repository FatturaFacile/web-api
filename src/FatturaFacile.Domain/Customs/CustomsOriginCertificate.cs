// <copyright file="CustomsOriginCertificate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Customs;

/// <summary>
/// A preferential origin certificate (EUR.1, EUR-MED or A.TR) issued from an invoice ("customs_origin_certificates"). It is a legal
/// document: it is never edited or deleted, only cancelled or replaced.
/// </summary>
public sealed class CustomsOriginCertificate : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the type, see <see cref="CustomsOriginCertificateTypes"/>.</summary>
    public string CertificateType { get; set; } = CustomsOriginCertificateTypes.Eur1;

    /// <summary>Gets or sets the number, unique in the company.</summary>
    public string CertificateNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the status, see <see cref="CustomsOriginCertificateStatuses"/>.</summary>
    public string Status { get; set; } = CustomsOriginCertificateStatuses.Issued;

    /// <summary>Gets or sets the invoice.</summary>
    public Guid InvoiceId { get; set; }

    /// <summary>Gets or sets the customs declaration.</summary>
    public Guid? DeclarationId { get; set; }

    /// <summary>Gets or sets the free trade agreement.</summary>
    public Guid? FreeTradeAgreementId { get; set; }

    /// <summary>Gets or sets the code of the agreement.</summary>
    public string? AgreementCode { get; set; }

    /// <summary>Gets or sets the name of the exporter.</summary>
    public string ExporterName { get; set; } = string.Empty;

    /// <summary>Gets or sets the address of the exporter.</summary>
    public string? ExporterAddress { get; set; }

    /// <summary>Gets or sets the country of the exporter.</summary>
    public string ExporterCountry { get; set; } = string.Empty;

    /// <summary>Gets or sets the identifier of the exporter.</summary>
    public string? ExporterIdentifier { get; set; }

    /// <summary>Gets or sets the name of the consignee.</summary>
    public string ConsigneeName { get; set; } = string.Empty;

    /// <summary>Gets or sets the address of the consignee.</summary>
    public string? ConsigneeAddress { get; set; }

    /// <summary>Gets or sets the country of the consignee.</summary>
    public string ConsigneeCountry { get; set; } = string.Empty;

    /// <summary>Gets or sets the country of origin.</summary>
    public string OriginCountry { get; set; } = string.Empty;

    /// <summary>Gets or sets the country of destination.</summary>
    public string DestinationCountry { get; set; } = string.Empty;

    /// <summary>Gets or sets the transport details.</summary>
    public string? TransportDetails { get; set; }

    /// <summary>Gets or sets the remarks.</summary>
    public string? Remarks { get; set; }

    /// <summary>Gets or sets the number of the invoice.</summary>
    public string? InvoiceNumber { get; set; }

    /// <summary>Gets or sets the date of the invoice.</summary>
    public DateOnly? InvoiceDate { get; set; }

    /// <summary>Gets or sets the currency of the invoice.</summary>
    public string? Currency { get; set; }

    /// <summary>Gets or sets the issuing authority.</summary>
    public string IssuingAuthority { get; set; } = string.Empty;

    /// <summary>Gets or sets the place of issue.</summary>
    public string? IssuingPlace { get; set; }

    /// <summary>Gets or sets the day of issue.</summary>
    public DateOnly IssuedOn { get; set; }

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly ValidFrom { get; set; }

    /// <summary>Gets or sets the last day of validity.</summary>
    public DateOnly ValidUntil { get; set; }

    /// <summary>Gets or sets the origin evaluation at the time of issue, as JSON.</summary>
    public string? Evaluation { get; set; }

    /// <summary>Gets or sets when the certificate stopped being valid.</summary>
    public DateTime? CancelledAt { get; set; }

    /// <summary>Gets or sets why.</summary>
    public string? CancellationReason { get; set; }

    /// <summary>Gets or sets the certificate this one replaces.</summary>
    public Guid? ReplacesId { get; set; }

    /// <summary>Gets or sets the certificate that replaced this one.</summary>
    public Guid? ReplacedById { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
