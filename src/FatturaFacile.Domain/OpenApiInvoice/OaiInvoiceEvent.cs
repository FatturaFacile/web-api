// <copyright file="OaiInvoiceEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.OpenApiInvoice;

/// <summary>One entry of the status timeline of an invoice ("oai_invoice_events").</summary>
public sealed class OaiInvoiceEvent : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the invoice.</summary>
    public Guid InvoiceId { get; set; }

    /// <summary>Gets or sets the source, one of <see cref="OaiInvoiceEventSources"/>.</summary>
    public string Source { get; set; } = OaiInvoiceEventSources.Local;

    /// <summary>Gets or sets the state.</summary>
    public string? State { get; set; }

    /// <summary>Gets or sets the status of the exchange.</summary>
    public string? ExternalStatus { get; set; }

    /// <summary>Gets or sets the message.</summary>
    public string? Message { get; set; }

    /// <summary>Gets or sets the JSON of the answer, redacted.</summary>
    public string? PayloadJson { get; set; }

    /// <summary>Gets or sets when it happened.</summary>
    public DateTime OccurredAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
