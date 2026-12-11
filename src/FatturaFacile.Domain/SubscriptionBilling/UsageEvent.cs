// <copyright file="UsageEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// A metered usage record of a subscription line (table "sub_usage_events", Laravel "UsageEvent"): how much of a metric was consumed
/// at a moment. The idempotency key makes a retry return the record already stored.
/// </summary>
public sealed class UsageEvent : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest metric code.</summary>
    public const int MetricCodeMaxLength = 50;

    /// <summary>The longest idempotency key.</summary>
    public const int IdempotencyKeyMaxLength = 120;

    /// <summary>
    /// Initializes a new instance of the <see cref="UsageEvent"/> class.
    /// </summary>
    /// <param name="subscriptionId">The subscription.</param>
    /// <param name="subscriptionItemId">The metered line.</param>
    /// <param name="metricCode">The metric consumed.</param>
    /// <param name="idempotencyKey">The key that makes a retry safe.</param>
    /// <param name="quantity">The quantity consumed.</param>
    /// <param name="eventTimestamp">When it was consumed.</param>
    /// <param name="metadata">Free JSON data, or <see langword="null"/>.</param>
    public UsageEvent(Guid subscriptionId, Guid subscriptionItemId, string metricCode, string idempotencyKey, decimal quantity, DateTime eventTimestamp, string? metadata)
    {
        ArgumentNullException.ThrowIfNull(metricCode);
        ArgumentNullException.ThrowIfNull(idempotencyKey);
        SubscriptionId = subscriptionId;
        SubscriptionItemId = subscriptionItemId;
        MetricCode = metricCode;
        IdempotencyKey = idempotencyKey;
        Quantity = SubscriptionMoney.Round4(quantity);
        EventTimestamp = eventTimestamp;
        Metadata = metadata;
    }

    /// <summary>Initializes a new instance of the <see cref="UsageEvent"/> class for the persistence layer.</summary>
    private UsageEvent()
    {
        MetricCode = string.Empty;
        IdempotencyKey = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the subscription.</summary>
    public Guid SubscriptionId { get; }

    /// <summary>Gets the metered line.</summary>
    public Guid SubscriptionItemId { get; }

    /// <summary>Gets the metric consumed.</summary>
    public string MetricCode { get; }

    /// <summary>Gets the key that makes a retry safe.</summary>
    public string IdempotencyKey { get; }

    /// <summary>Gets the quantity consumed.</summary>
    public decimal Quantity { get; }

    /// <summary>Gets when it was consumed.</summary>
    public DateTime EventTimestamp { get; }

    /// <summary>Gets a value indicating whether an aggregation counted it.</summary>
    public bool IsProcessed { get; private set; }

    /// <summary>Gets when an aggregation counted it.</summary>
    public DateTime? ProcessedAt { get; private set; }

    /// <summary>Gets the free data, as JSON.</summary>
    public string? Metadata { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Marks the record as counted by an aggregation.</summary>
    /// <param name="now">The moment.</param>
    public void MarkProcessed(DateTime now)
    {
        IsProcessed = true;
        ProcessedAt = now;
    }
}
