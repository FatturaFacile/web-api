// <copyright file="AccessDelegation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Iam;

/// <summary>
/// A temporary delegation of access (table "access_delegations"): during its period the delegate acts with the
/// permissions of the delegator, optionally restricted to a list of modules.
/// </summary>
public sealed class AccessDelegation : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The error code of a delegation with an invalid period.
    /// </summary>
    public const string InvalidPeriodCode = "delegation_invalid_period";

    /// <summary>
    /// The error code of a delegation to oneself.
    /// </summary>
    public const string SelfDelegationCode = "delegation_to_self";

    private readonly List<string> _modules = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="AccessDelegation"/> class.
    /// </summary>
    /// <param name="delegatorId">The user whose permissions are lent.</param>
    /// <param name="delegateId">The user that receives them.</param>
    /// <param name="role">The role of the delegator in the tenant at creation time.</param>
    /// <param name="startsAt">The start of the period (UTC).</param>
    /// <param name="endsAt">The end of the period (UTC).</param>
    public AccessDelegation(Guid delegatorId, Guid delegateId, string role, DateTime startsAt, DateTime endsAt)
    {
        if (delegatorId == delegateId)
        {
            throw new BusinessRuleViolationException(SelfDelegationCode, "A user cannot delegate access to themselves.");
        }

        if (endsAt <= startsAt)
        {
            throw new BusinessRuleViolationException(InvalidPeriodCode, "The end of a delegation must follow its start.");
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(role);
        DelegatorId = delegatorId;
        DelegateId = delegateId;
        Role = role.Trim();
        StartsAt = startsAt;
        EndsAt = endsAt;
    }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the user whose permissions are lent.
    /// </summary>
    public Guid DelegatorId { get; }

    /// <summary>
    /// Gets the user that receives the permissions.
    /// </summary>
    public Guid DelegateId { get; }

    /// <summary>
    /// Gets the role of the delegator at creation time.
    /// </summary>
    public string Role { get; }

    /// <summary>
    /// Gets the modules the delegation is limited to; empty means every module.
    /// </summary>
    public IReadOnlyList<string> Modules => _modules.AsReadOnly();

    /// <summary>
    /// Gets the reason of the delegation.
    /// </summary>
    public string? Reason { get; private set; }

    /// <summary>
    /// Gets the start of the period (UTC).
    /// </summary>
    public DateTime StartsAt { get; }

    /// <summary>
    /// Gets the end of the period (UTC).
    /// </summary>
    public DateTime EndsAt { get; }

    /// <summary>
    /// Gets the instant the delegation was revoked.
    /// </summary>
    public DateTime? RevokedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Restricts the delegation to modules.
    /// </summary>
    /// <param name="modules">The module keys.</param>
    public void LimitTo(IEnumerable<string> modules)
    {
        ArgumentNullException.ThrowIfNull(modules);
        _modules.Clear();
        _modules.AddRange(modules.Where(m => !string.IsNullOrWhiteSpace(m)).Select(m => m.Trim().ToLowerInvariant()).Distinct(StringComparer.Ordinal));
    }

    /// <summary>
    /// Sets the reason.
    /// </summary>
    /// <param name="reason">The reason; blank clears it.</param>
    public void Justify(string? reason) => Reason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();

    /// <summary>
    /// Revokes the delegation; revoking twice keeps the first instant.
    /// </summary>
    /// <param name="now">The instant (UTC).</param>
    public void Revoke(DateTime now) => RevokedAt ??= now;

    /// <summary>
    /// Determines whether the delegation is in force.
    /// </summary>
    /// <param name="now">The reference instant (UTC).</param>
    /// <returns><see langword="true"/> when active.</returns>
    public bool IsActiveAt(DateTime now) => RevokedAt is null && StartsAt <= now && now < EndsAt;

    /// <summary>
    /// Determines whether the delegation covers a module.
    /// </summary>
    /// <param name="module">The module key.</param>
    /// <returns><see langword="true"/> when unrestricted or listing the module.</returns>
    public bool Covers(string module) => _modules.Count == 0 || _modules.Contains(module, StringComparer.Ordinal);

    /// <summary>
    /// Gets the lifecycle status at an instant.
    /// </summary>
    /// <param name="now">The reference instant (UTC).</param>
    /// <returns>"revoked", "scheduled", "expired" or "active".</returns>
    public string StatusAt(DateTime now) => RevokedAt switch
    {
        not null => "revoked",
        _ when now < StartsAt => "scheduled",
        _ when now >= EndsAt => "expired",
        _ => "active",
    };
}
