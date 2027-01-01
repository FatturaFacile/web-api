// <copyright file="CrmDealRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>A customer deal a partner registered to be protected on it.</summary>
public sealed class CrmDealRegistration : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the partner.</summary>
    public Guid PartnerId { get; set; }

    /// <summary>Gets or sets the opportunity.</summary>
    public Guid? OpportunityId { get; set; }

    /// <summary>Gets or sets the customer.</summary>
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>Gets or sets the normalized customer name.</summary>
    public string CustomerKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the expected amount.</summary>
    public decimal ExpectedAmount { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = CrmDealStatuses.Pending;

    /// <summary>Gets or sets the approved registration already protecting the customer.</summary>
    public Guid? ConflictsWithId { get; set; }

    /// <summary>Gets or sets the registration day.</summary>
    public DateOnly RegisteredOn { get; set; }

    /// <summary>Gets or sets the last protected day.</summary>
    public DateOnly ExpiresOn { get; set; }

    /// <summary>Gets or sets who approved or rejected.</summary>
    public Guid? DecidedByUserId { get; set; }

    /// <summary>Gets or sets when it was decided.</summary>
    public DateTime? DecidedAt { get; set; }

    /// <summary>Gets or sets the reason of a rejection.</summary>
    public string? DecisionReason { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
