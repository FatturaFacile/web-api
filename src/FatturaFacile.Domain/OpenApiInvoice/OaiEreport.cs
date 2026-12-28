// <copyright file="OaiEreport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.OpenApiInvoice;

/// <summary>A French e-report or payment notification ("oai_ereports").</summary>
public sealed class OaiEreport : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the kind, one of <see cref="OaiEreportKinds"/> or the one the service tells.</summary>
    public string Kind { get; set; } = OaiEreportKinds.Report;

    /// <summary>Gets or sets the identifier at OpenAPI.com.</summary>
    public string? RemoteId { get; set; }

    /// <summary>Gets or sets the fiscal identifier.</summary>
    public string? FiscalId { get; set; }

    /// <summary>Gets or sets the type code: IN or RE.</summary>
    public string? TypeCode { get; set; }

    /// <summary>Gets or sets the number or identifier of the reported document.</summary>
    public string? DocumentId { get; set; }

    /// <summary>Gets or sets the state at the service.</summary>
    public string? State { get; set; }

    /// <summary>Gets or sets the JSON that was submitted, without credentials and personal data.</summary>
    public string? RequestPayloadJson { get; set; }

    /// <summary>Gets or sets the JSON of the last answer.</summary>
    public string? PayloadJson { get; set; }

    /// <summary>Gets or sets the error code of the service.</summary>
    public string? ErrorCode { get; set; }

    /// <summary>Gets or sets the error message of the service.</summary>
    public string? ErrorMessage { get; set; }

    /// <summary>Gets or sets when the row was last answered by the service.</summary>
    public DateTime? LastSyncedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
