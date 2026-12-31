// <copyright file="OaiStoreEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.OpenApiInvoice;

/// <summary>The journal of the actions on the Italian stores ("oai_store_events").</summary>
public sealed class OaiStoreEvent : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the identifier of the event at OpenAPI.com, when it told one.</summary>
    public string? RemoteId { get; set; }

    /// <summary>Gets or sets the fiscal identifier.</summary>
    public string? FiscalId { get; set; }

    /// <summary>Gets or sets the store at OpenAPI.com.</summary>
    public string StoreId { get; set; } = string.Empty;

    /// <summary>Gets or sets the serial number of the PEM.</summary>
    public string? PemSerial { get; set; }

    /// <summary>Gets or sets the action.</summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>Gets or sets the JSON that was sent.</summary>
    public string? RequestDataJson { get; set; }

    /// <summary>Gets or sets the JSON that was answered.</summary>
    public string? ResponseJson { get; set; }

    /// <summary>Gets or sets when the action happened.</summary>
    public DateTime OccurredAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
