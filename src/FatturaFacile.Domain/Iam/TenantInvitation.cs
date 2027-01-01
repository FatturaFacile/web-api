// <copyright file="TenantInvitation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Iam;

/// <summary>
/// An invitation to join a tenant (table "tenant_invitations"). Only the hash of the invitation token is stored.
/// </summary>
public sealed class TenantInvitation : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The pending status.
    /// </summary>
    public const string Pending = "pending";

    /// <summary>
    /// The accepted status.
    /// </summary>
    public const string Accepted = "accepted";

    /// <summary>
    /// The revoked status.
    /// </summary>
    public const string Revoked = "revoked";

    private readonly List<string> _modules = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="TenantInvitation"/> class.
    /// </summary>
    /// <param name="email">The invited e-mail address.</param>
    /// <param name="role">The role granted on acceptance.</param>
    /// <param name="tokenHash">The hash of the opaque token.</param>
    /// <param name="expiresAt">The expiry instant (UTC).</param>
    public TenantInvitation(string email, string role, string tokenHash, DateTime? expiresAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(role);
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);
        Email = email.Trim().ToLowerInvariant();
        Role = role.Trim();
        TokenHash = tokenHash;
        ExpiresAt = expiresAt;
    }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the invited e-mail address (lower case).
    /// </summary>
    public string Email { get; }

    /// <summary>
    /// Gets the role granted on acceptance.
    /// </summary>
    public string Role { get; private set; }

    /// <summary>
    /// Gets the extra permissions granted on acceptance.
    /// </summary>
    public IReadOnlyList<string> Modules => _modules.AsReadOnly();

    /// <summary>
    /// Gets the hash of the opaque token.
    /// </summary>
    public string TokenHash { get; private set; }

    /// <summary>
    /// Gets the status: pending, accepted or revoked.
    /// </summary>
    public string Status { get; private set; } = Pending;

    /// <summary>
    /// Gets the user that sent the invitation.
    /// </summary>
    public Guid? InvitedBy { get; private set; }

    /// <summary>
    /// Gets the expiry instant (UTC), or <see langword="null"/> when the invitation does not expire.
    /// </summary>
    public DateTime? ExpiresAt { get; private set; }

    /// <summary>
    /// Gets the instant the invitation was accepted.
    /// </summary>
    public DateTime? AcceptedAt { get; private set; }

    /// <summary>
    /// Gets the instant the invitation was last sent.
    /// </summary>
    public DateTime? LastSentAt { get; private set; }

    /// <summary>
    /// Gets the instant the invitation was revoked.
    /// </summary>
    public DateTime? RevokedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records who invited and the permissions granted.
    /// </summary>
    /// <param name="invitedBy">The inviting user.</param>
    /// <param name="modules">The extra permissions.</param>
    public void Describe(Guid? invitedBy, IEnumerable<string> modules)
    {
        ArgumentNullException.ThrowIfNull(modules);
        InvitedBy = invitedBy;
        _modules.Clear();
        _modules.AddRange(modules.Where(m => !string.IsNullOrWhiteSpace(m)).Select(m => m.Trim()).Distinct(StringComparer.Ordinal));
    }

    /// <summary>
    /// Gives a pending invitation the role, the link and the expiry of a new sending; the previous link stops working.
    /// </summary>
    /// <param name="role">The role given on acceptance.</param>
    /// <param name="tokenHash">The hash of the new token.</param>
    /// <param name="expiresAt">The new expiry.</param>
    public void Renew(string role, string tokenHash, DateTime expiresAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(role);
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);
        Role = role.Trim();
        TokenHash = tokenHash;
        ExpiresAt = expiresAt;
    }

    /// <summary>
    /// Records that the invitation was sent.
    /// </summary>
    /// <param name="now">The instant (UTC).</param>
    public void MarkSent(DateTime now) => LastSentAt = now;

    /// <summary>
    /// Determines whether the invitation can still be accepted.
    /// </summary>
    /// <param name="now">The reference instant (UTC).</param>
    /// <returns><see langword="true"/> when pending and not expired.</returns>
    public bool CanBeAccepted(DateTime now) =>
        string.Equals(Status, Pending, StringComparison.Ordinal) && (ExpiresAt is null || ExpiresAt > now);

    /// <summary>
    /// Accepts the invitation.
    /// </summary>
    /// <param name="now">The instant (UTC).</param>
    public void Accept(DateTime now)
    {
        Status = Accepted;
        AcceptedAt = now;
    }

    /// <summary>
    /// Revokes the invitation.
    /// </summary>
    /// <param name="now">The instant (UTC).</param>
    public void Revoke(DateTime now)
    {
        Status = Revoked;
        RevokedAt = now;
    }
}
