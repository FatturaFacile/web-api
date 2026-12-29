// <copyright file="AssociationFeeCampaign.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>The yearly membership fee run.</summary>
public sealed class AssociationFeeCampaign : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Prepared, not run.</summary>
    public const string DraftStatus = "draft";

    /// <summary>Running, or interrupted with fees still to charge.</summary>
    public const string ProcessingStatus = "processing";

    /// <summary>Every fee is charged or waived.</summary>
    public const string CompletedStatus = "completed";

    /// <summary>Some fees failed.</summary>
    public const string PartiallyFailedStatus = "partially_failed";

    /// <summary>Gets the company that owns the row.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the year.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string CampaignName { get; set; } = string.Empty;

    /// <summary>Gets or sets the billing day.</summary>
    public DateOnly BillingDate { get; set; }

    /// <summary>Gets or sets the due day.</summary>
    public DateOnly DueDate { get; set; }

    /// <summary>Gets or sets the jurisdiction (CH or IT).</summary>
    public string Jurisdiction { get; set; } = "IT";

    /// <summary>Gets or sets the payment channel.</summary>
    public string PaymentChannel { get; set; } = "manual";

    /// <summary>Gets or sets a value indicating whether the notices carry a donation slip without amount.</summary>
    public bool IncludeOpenAmountDonationSlip { get; set; }

    /// <summary>Gets or sets the membership types charged, as JSON.</summary>
    public string? MembershipTypeIdsJson { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = "draft";

    /// <summary>Gets or sets the number of members.</summary>
    public int MembersCount { get; set; }

    /// <summary>Gets or sets the number of members processed.</summary>
    public int ProcessedCount { get; set; }

    /// <summary>Gets or sets the number of fees charged.</summary>
    public int GeneratedInvoicesCount { get; set; }

    /// <summary>Gets or sets the billed total.</summary>
    public decimal TotalBilledAmount { get; set; }

    /// <summary>Gets or sets the collected total.</summary>
    public decimal TotalCollectedAmount { get; set; }

    /// <summary>Gets or sets the start of the run.</summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>Gets or sets the end of the run.</summary>
    public DateTime? FinishedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
