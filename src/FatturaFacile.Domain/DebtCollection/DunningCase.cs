// <copyright file="DunningCase.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>Where an open item stands in the dunning process, the Laravel table "dc_cases" (one per open item).</summary>
public sealed class DunningCase : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the open item.</summary>
    public Guid ReceivableItemId { get; set; }

    /// <summary>Gets or sets the jurisdiction.</summary>
    public string Jurisdiction { get; set; } = DebtJurisdictions.Italy;

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the highest level notified, or <see langword="null"/> when none was sent.</summary>
    public int? CurrentLevel { get; set; }

    /// <summary>Gets or sets the date of the last notice.</summary>
    public DateOnly? LastNoticeOn { get; set; }

    /// <summary>Gets or sets the deadline the last notice granted.</summary>
    public DateOnly? DeadlineOn { get; set; }

    /// <summary>Gets or sets the status, one of <see cref="DunningCaseStatuses"/>.</summary>
    public string Status { get; set; } = DunningCaseStatuses.Open;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
