// <copyright file="EffectLifecycleEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// One step of the audit trail of an effect, table "effect_lifecycle_events" (Laravel "EffectLifecycleEvent"). Written once.
/// </summary>
/// <param name="portfolioEffectId">The effect.</param>
/// <param name="eventType">The event.</param>
/// <param name="toStatus">The status after the event.</param>
/// <param name="occurredAt">When.</param>
public sealed class EffectLifecycleEvent(Guid portfolioEffectId, string eventType, string toStatus, DateTime occurredAt) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The event of a registration.</summary>
    public const string Registered = "REGISTERED";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the effect.</summary>
    public Guid PortfolioEffectId { get; } = portfolioEffectId;

    /// <summary>Gets the event.</summary>
    public string EventType { get; } = eventType;

    /// <summary>Gets the status before the event.</summary>
    public string? FromStatus { get; }

    /// <summary>Gets the status after the event.</summary>
    public string ToStatus { get; } = toStatus;

    /// <summary>Gets when the event happened.</summary>
    public DateTime OccurredAt { get; } = occurredAt;

    /// <summary>Gets the amount.</summary>
    public decimal? Amount { get; private set; }

    /// <summary>Gets the figures of the event, as JSON.</summary>
    public string? Financials { get; private set; }

    /// <summary>Gets the ledger entry.</summary>
    public Guid? PrimaNotaId { get; private set; }

    /// <summary>Gets the user.</summary>
    public Guid? UserId { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Adds the figures of the event.</summary>
    /// <param name="amount">The amount.</param>
    /// <param name="financials">The figures, as JSON.</param>
    /// <param name="journalEntryId">The ledger entry.</param>
    /// <param name="userId">The user.</param>
    public void Record(decimal? amount, string? financials, Guid? journalEntryId, Guid? userId)
    {
        Amount = amount;
        Financials = financials;
        PrimaNotaId = journalEntryId;
        UserId = userId;
    }
}
