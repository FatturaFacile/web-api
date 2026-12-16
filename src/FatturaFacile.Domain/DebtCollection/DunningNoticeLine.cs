// <copyright file="DunningNoticeLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>The share of a notice that concerns one open item, the Laravel table "dc_notice_lines".</summary>
public sealed class DunningNoticeLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the notice.</summary>
    public Guid NoticeId { get; set; }

    /// <summary>Gets or sets the open item.</summary>
    public Guid ReceivableItemId { get; set; }

    /// <summary>Gets or sets the number of the document of the item.</summary>
    public string? DocumentNumber { get; set; }

    /// <summary>Gets or sets the due date of the item.</summary>
    public DateOnly DueDate { get; set; }

    /// <summary>Gets or sets the overdue amount.</summary>
    public decimal Principal { get; set; }

    /// <summary>Gets or sets the interest charged.</summary>
    public decimal Interest { get; set; }

    /// <summary>Gets or sets the days of delay the interest covers.</summary>
    public int InterestDays { get; set; }

    /// <summary>Gets or sets the annual rate in percent.</summary>
    public decimal RatePercent { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
