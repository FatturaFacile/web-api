// <copyright file="CrmCampaign.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>A marketing campaign of the CRM.</summary>
public sealed class CrmCampaign : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = CrmCampaignStatuses.Planned;

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly? StartDate { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly? EndDate { get; set; }

    /// <summary>Gets or sets the budgeted cost.</summary>
    public decimal BudgetedCost { get; set; }

    /// <summary>Gets or sets the actual cost.</summary>
    public decimal ActualCost { get; set; }

    /// <summary>Gets or sets the expected revenue.</summary>
    public decimal ExpectedRevenue { get; set; }

    /// <summary>Gets or sets the actual revenue.</summary>
    public decimal ActualRevenue { get; set; }

    /// <summary>Gets or sets the UTM source.</summary>
    public string? UtmSource { get; set; }

    /// <summary>Gets or sets the UTM medium.</summary>
    public string? UtmMedium { get; set; }

    /// <summary>Gets or sets the UTM campaign.</summary>
    public string? UtmCampaign { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
