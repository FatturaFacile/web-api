// <copyright file="OaiSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.OpenApiInvoice;

/// <summary>The OpenAPI.com Invoice connection of one company ("oai_settings"). The token and webhook secret are stored protected.</summary>
public sealed class OaiSetting : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets a value indicating whether the integration is enabled.</summary>
    public bool IsEnabled { get; set; }

    /// <summary>Gets or sets the environment, one of <see cref="OaiEnvironments"/>.</summary>
    public string Environment { get; set; } = OaiEnvironments.Sandbox;

    /// <summary>Gets or sets the protected bearer token.</summary>
    public string? ApiToken { get; set; }

    /// <summary>Gets or sets the unguessable slug of the webhook address.</summary>
    public string WebhookSlug { get; set; } = string.Empty;

    /// <summary>Gets or sets the protected webhook secret.</summary>
    public string WebhookSecret { get; set; } = string.Empty;

    /// <summary>Gets or sets the timeout of a call, in seconds.</summary>
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>Gets or sets a value indicating whether invoices are synchronised periodically.</summary>
    public bool AutoSyncInvoices { get; set; } = true;

    /// <summary>Gets or sets the enabled countries, comma separated.</summary>
    public string EnabledCountries { get; set; } = OaiCountries.Italy;

    /// <summary>Gets or sets the outcome of the last test, one of <see cref="OaiConnectionStatuses"/>.</summary>
    public string ConnectionStatus { get; set; } = OaiConnectionStatuses.Unknown;

    /// <summary>Gets or sets when the connection was last tested.</summary>
    public DateTime? LastConnectionTestedAt { get; set; }

    /// <summary>Gets or sets the latency of the last test, in milliseconds.</summary>
    public int? LastConnectionLatencyMs { get; set; }

    /// <summary>Gets or sets the message or code of the last test.</summary>
    public string? LastConnectionMessage { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
