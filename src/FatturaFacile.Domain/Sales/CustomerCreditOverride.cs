// <copyright file="CustomerCreditOverride.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Receivables;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// An authorization to go on selling to a customer in spite of a credit breach (table "customer_credit_overrides"): it covers
/// all documents, the orders or the delivery notes, expires and can be revoked.
/// </summary>
/// <param name="customerId">The customer (a contact).</param>
/// <param name="scope">The covered documents, a wire value of <see cref="CreditScope"/>.</param>
/// <param name="reason">Why the override is granted.</param>
/// <param name="authorizedBy">The user who granted it.</param>
public sealed class CustomerCreditOverride(Guid customerId, string scope, string reason, Guid authorizedBy) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the customer.
    /// </summary>
    public Guid CustomerId { get; } = customerId;

    /// <summary>
    /// Gets the covered documents ("all", "order" or "delivery_note").
    /// </summary>
    public string Scope { get; } = scope;

    /// <summary>
    /// Gets why the override was granted.
    /// </summary>
    public string Reason { get; } = reason;

    /// <summary>
    /// Gets the user who granted the override.
    /// </summary>
    public Guid AuthorizedBy { get; } = authorizedBy;

    /// <summary>
    /// Gets when the override expires, or <see langword="null"/> when it does not.
    /// </summary>
    public DateTime? ExpiresAt { get; private set; }

    /// <summary>
    /// Gets when the override was revoked.
    /// </summary>
    public DateTime? RevokedAt { get; private set; }

    /// <summary>
    /// Gets the user who revoked the override.
    /// </summary>
    public Guid? RevokedBy { get; private set; }

    /// <summary>
    /// Gets why the override was revoked.
    /// </summary>
    public string? RevokeReason { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the expiry.
    /// </summary>
    /// <param name="expiresAt">When the override expires, or <see langword="null"/>.</param>
    public void ExpireAt(DateTime? expiresAt) => ExpiresAt = expiresAt;

    /// <summary>
    /// Determines whether the override is in force.
    /// </summary>
    /// <param name="utcNow">The current time.</param>
    /// <returns><see langword="true"/> when not revoked and not expired.</returns>
    public bool IsActiveAt(DateTime utcNow) => RevokedAt is null && (ExpiresAt is null || ExpiresAt > utcNow);

    /// <summary>
    /// Determines whether the override covers a kind of document.
    /// </summary>
    /// <param name="kind">The kind.</param>
    /// <returns><see langword="true"/> when the scope is "all" or the kind.</returns>
    public bool Covers(CreditScope kind) => ReceivablesWire.ParseScope(Scope) is CreditScope.All || ReceivablesWire.ParseScope(Scope) == kind;

    /// <summary>
    /// Converts the override into the immutable record the credit calculators work on.
    /// </summary>
    /// <returns>The record.</returns>
    public CreditOverride ToCalculatorOverride() => new(
        Id,
        CustomerId,
        ReceivablesWire.ParseScope(Scope),
        Reason,
        AuthorizedBy.ToString(),
        ExpiresAt,
        RevokedAt,
        RevokeReason,
        CreatedAt);

    /// <summary>
    /// Revokes the override.
    /// </summary>
    /// <param name="at">When.</param>
    /// <param name="by">Who.</param>
    /// <param name="reason">Why.</param>
    public void Revoke(DateTime at, Guid? by, string? reason)
    {
        RevokedAt = at;
        RevokedBy = by;
        RevokeReason = reason;
    }
}
