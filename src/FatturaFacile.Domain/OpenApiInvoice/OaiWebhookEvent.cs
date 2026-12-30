// <copyright file="OaiWebhookEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.OpenApiInvoice;

/// <summary>The inbox of the callbacks of OpenAPI.com ("oai_webhook_events"): one row per distinct delivery.</summary>
public sealed class OaiWebhookEvent : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the fingerprint of the delivery; unique, so a replay is stored once.</summary>
    public string DedupKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the event name.</summary>
    public string Event { get; set; } = string.Empty;

    /// <summary>Gets or sets the kind of record: invoice, receipt, configuration or other.</summary>
    public string Resource { get; set; } = string.Empty;

    /// <summary>Gets or sets the identifier of the record at OpenAPI.com.</summary>
    public string? RemoteId { get; set; }

    /// <summary>Gets or sets the status, one of <see cref="OaiWebhookStatuses"/>.</summary>
    public string Status { get; set; } = OaiWebhookStatuses.Received;

    /// <summary>Gets or sets the number of processing attempts.</summary>
    public int Attempts { get; set; }

    /// <summary>Gets or sets the JSON body, without credentials.</summary>
    public string? PayloadJson { get; set; }

    /// <summary>Gets or sets the error of the last attempt.</summary>
    public string? ErrorMessage { get; set; }

    /// <summary>Gets or sets when the delivery arrived.</summary>
    public DateTime ReceivedAt { get; set; }

    /// <summary>Gets or sets when the delivery was applied.</summary>
    public DateTime? ProcessedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
