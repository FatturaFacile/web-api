// <copyright file="AttTimeBankTransaction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Attendance;

/// <summary>An immutable posting of the time bank, linked to the timesheet it comes from or to the monthly closure that paid it out.</summary>
public sealed class AttTimeBankTransaction : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the ledger.</summary>
    public Guid LedgerId { get; set; }

    /// <summary>Gets or sets the person.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the timesheet the posting comes from.</summary>
    public Guid? TimesheetId { get; set; }

    /// <summary>Gets or sets the monthly closure the posting comes from.</summary>
    public Guid? MonthlyClosureId { get; set; }

    /// <summary>Gets or sets the balance, one of <see cref="AttBuckets"/>.</summary>
    public string Bucket { get; set; } = AttBuckets.Gleitzeit;

    /// <summary>Gets or sets the kind, one of <see cref="AttTransactionTypes"/>.</summary>
    public string Type { get; set; } = AttTransactionTypes.ManualAdjustment;

    /// <summary>Gets or sets the minutes posted, negative to take time out.</summary>
    public int Minutes { get; set; }

    /// <summary>Gets or sets the balance after the posting.</summary>
    public int BalanceAfterMinutes { get; set; }

    /// <summary>Gets or sets the day the posting counts for.</summary>
    public DateOnly EffectiveDate { get; set; }

    /// <summary>Gets or sets the reason.</summary>
    public string? ReasonCode { get; set; }

    /// <summary>Gets or sets the kind of the record the posting refers to.</summary>
    public string? ReferenceType { get; set; }

    /// <summary>Gets or sets the record the posting refers to.</summary>
    public Guid? ReferenceId { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets who posted.</summary>
    public Guid? CreatedByUserId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
