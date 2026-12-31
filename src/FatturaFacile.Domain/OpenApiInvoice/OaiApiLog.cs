// <copyright file="OaiApiLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.OpenApiInvoice;

/// <summary>One call to the OpenAPI.com Invoice API with its redacted request and response summaries.</summary>
public sealed class OaiApiLog : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the HTTP method.</summary>
    public string Method { get; set; } = string.Empty;

    /// <summary>Gets or sets the path, with the identifiers masked.</summary>
    public string Path { get; set; } = string.Empty;

    /// <summary>Gets or sets the environment.</summary>
    public string Environment { get; set; } = OaiEnvironments.Sandbox;

    /// <summary>Gets or sets the HTTP status, or <see langword="null"/> when the service was not reached.</summary>
    public int? StatusCode { get; set; }

    /// <summary>Gets or sets a value indicating whether the call succeeded.</summary>
    public bool Success { get; set; }

    /// <summary>Gets or sets the number of attempts.</summary>
    public int Attempts { get; set; } = 1;

    /// <summary>Gets or sets the duration in milliseconds.</summary>
    public int DurationMs { get; set; }

    /// <summary>Gets or sets the redacted JSON of the request.</summary>
    public string? RequestSummaryJson { get; set; }

    /// <summary>Gets or sets the redacted JSON of the response.</summary>
    public string? ResponseSummaryJson { get; set; }

    /// <summary>Gets or sets the error message.</summary>
    public string? ErrorMessage { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
