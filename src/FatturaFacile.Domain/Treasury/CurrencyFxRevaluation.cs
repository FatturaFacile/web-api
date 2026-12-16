// <copyright file="CurrencyFxRevaluation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The period-end revaluation of the open items and currency accounts of a company ("currency_fx_revaluations", Laravel
/// "CurrencyFxRevaluation"): draft, posted, reversed.
/// </summary>
public sealed class CurrencyFxRevaluation : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The shortest idempotency key.</summary>
    public const int KeyMinLength = 8;

    /// <summary>The longest idempotency key.</summary>
    public const int KeyMaxLength = 100;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the last day of the period.</summary>
    public DateOnly PeriodEnd { get; set; }

    /// <summary>Gets or sets the period type, one of <see cref="CurrencyRevaluationPeriodTypes"/>.</summary>
    public string PeriodType { get; set; } = CurrencyRevaluationPeriodTypes.Monthly;

    /// <summary>Gets or sets the status, one of <see cref="CurrencyRevaluationStatuses"/>.</summary>
    public string Status { get; set; } = CurrencyRevaluationStatuses.Draft;

    /// <summary>Gets or sets the functional currency of the company.</summary>
    public string FunctionalCurrency { get; set; } = string.Empty;

    /// <summary>Gets or sets the currencies the revaluation was limited to; empty for every one.</summary>
    public IReadOnlyList<string> Currencies { get; set; } = [];

    /// <summary>Gets or sets the sum of the gains.</summary>
    public decimal TotalGain { get; set; }

    /// <summary>Gets or sets the sum of the losses, as a positive amount.</summary>
    public decimal TotalLoss { get; set; }

    /// <summary>Gets or sets the gains minus the losses.</summary>
    public decimal NetResult { get; set; }

    /// <summary>Gets or sets the gains that stay out of the income statement.</summary>
    public decimal DeferredGain { get; set; }

    /// <summary>Gets or sets the non-distributable reserve of the recognised net gain.</summary>
    public decimal ReserveAmount { get; set; }

    /// <summary>Gets or sets the entry of the revaluation.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <summary>Gets or sets the entry that reversed it.</summary>
    public Guid? ReversalJournalEntryId { get; set; }

    /// <summary>Gets or sets the day the entry is reversed.</summary>
    public DateOnly? ReverseOn { get; set; }

    /// <summary>Gets or sets when it was posted.</summary>
    public DateTime? PostedAt { get; set; }

    /// <summary>Gets or sets who posted it.</summary>
    public Guid? PostedBy { get; set; }

    /// <summary>Gets or sets when it was reversed.</summary>
    public DateTime? ReversedAt { get; set; }

    /// <summary>Gets or sets the key the posting was made with.</summary>
    public string? IdempotencyKey { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
