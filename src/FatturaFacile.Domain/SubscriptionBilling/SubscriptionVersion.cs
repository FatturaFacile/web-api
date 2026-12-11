// <copyright file="SubscriptionVersion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// One version of a subscription (table "sub_subscription_versions"): the snapshot after a change, with the recurring revenue before
/// and after it.
/// </summary>
public sealed class SubscriptionVersion : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest change reason.</summary>
    public const int ReasonMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="SubscriptionVersion"/> class.
    /// </summary>
    /// <param name="subscriptionId">The subscription.</param>
    /// <param name="versionNumber">The number, from 1.</param>
    /// <param name="effectiveDate">The day the change takes effect.</param>
    /// <param name="changeType">The kind of change, see <see cref="SubscriptionChangeTypes"/>.</param>
    /// <param name="mrrBefore">The monthly recurring revenue before.</param>
    /// <param name="mrrAfter">The monthly recurring revenue after.</param>
    /// <param name="snapshotPayload">The subscription after the change, as JSON.</param>
    public SubscriptionVersion(Guid subscriptionId, int versionNumber, DateOnly effectiveDate, string changeType, decimal mrrBefore, decimal mrrAfter, string snapshotPayload)
    {
        SubscriptionId = subscriptionId;
        VersionNumber = versionNumber;
        EffectiveDate = effectiveDate;
        ChangeType = changeType;
        MrrBefore = SubscriptionMoney.Round2(mrrBefore);
        MrrAfter = SubscriptionMoney.Round2(mrrAfter);
        MrrDelta = SubscriptionMoney.Round2(mrrAfter - mrrBefore);
        SnapshotPayload = snapshotPayload;
    }

    /// <summary>Initializes a new instance of the <see cref="SubscriptionVersion"/> class for the persistence layer.</summary>
    private SubscriptionVersion()
    {
        ChangeType = SubscriptionChangeTypes.Initial;
        SnapshotPayload = "{}";
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the subscription.</summary>
    public Guid SubscriptionId { get; }

    /// <summary>Gets the number.</summary>
    public int VersionNumber { get; }

    /// <summary>Gets the day the change takes effect.</summary>
    public DateOnly EffectiveDate { get; }

    /// <summary>Gets the kind of change.</summary>
    public string ChangeType { get; }

    /// <summary>Gets the monthly recurring revenue before.</summary>
    public decimal MrrBefore { get; }

    /// <summary>Gets the monthly recurring revenue after.</summary>
    public decimal MrrAfter { get; }

    /// <summary>Gets the change of the monthly recurring revenue.</summary>
    public decimal MrrDelta { get; }

    /// <summary>Gets the proration amount of the change.</summary>
    public decimal ProrationAmount { get; private set; }

    /// <summary>Gets the subscription after the change, as JSON.</summary>
    public string SnapshotPayload { get; }

    /// <summary>Gets why the subscription changed.</summary>
    public string? ChangeReason { get; private set; }

    /// <summary>Gets the user who changed it.</summary>
    public Guid? ActorUserId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Records the proration of the change.</summary>
    /// <param name="amount">The proration amount: positive when invoiced, negative when credited.</param>
    public void RecordProration(decimal amount) => ProrationAmount = SubscriptionMoney.Round2(amount);

    /// <summary>Records why and by whom the subscription changed.</summary>
    /// <param name="reason">The reason, cut to 255 characters.</param>
    /// <param name="actorUserId">The user.</param>
    public void Annotate(string? reason, Guid? actorUserId)
    {
        ChangeReason = reason is { Length: > ReasonMaxLength } ? reason[..ReasonMaxLength] : reason;
        ActorUserId = actorUserId;
    }
}
