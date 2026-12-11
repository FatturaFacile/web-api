// <copyright file="ContractSigner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ContractAuthoring;

/// <summary>
/// A person asked to sign (table "contract_signers"). Only the hash of the personal signing token is stored.
/// </summary>
public sealed class ContractSigner : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The state of a signer who did not sign yet.</summary>
    public const string PendingStatus = "pending";

    /// <summary>
    /// Initializes a new instance of the <see cref="ContractSigner"/> class.
    /// </summary>
    /// <param name="requestId">The signature request.</param>
    /// <param name="name">The name.</param>
    /// <param name="email">The e-mail address.</param>
    /// <param name="position">The position in the order, from 1.</param>
    public ContractSigner(Guid requestId, string name, string email, int position)
    {
        RequestId = requestId;
        Name = CatalogText.Required(name, 255, nameof(name));
        Email = CatalogText.Required(email, 255, nameof(email));
        Position = position >= 1 ? position : throw new ArgumentOutOfRangeException(nameof(position), position, "The position starts at 1.");
        Status = PendingStatus;
    }

    private ContractSigner()
    {
        Name = string.Empty;
        Email = string.Empty;
        Status = PendingStatus;
    }

    /// <summary>Gets the company the signer belongs to.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the signature request.</summary>
    public Guid RequestId { get; }

    /// <summary>Gets the name.</summary>
    public string Name { get; }

    /// <summary>Gets the e-mail address.</summary>
    public string Email { get; }

    /// <summary>Gets the position in the order.</summary>
    public int Position { get; }

    /// <summary>Gets the state: pending, signed or declined.</summary>
    public string Status { get; }

    /// <summary>Gets the hash of the personal signing token, or null before the request is sent.</summary>
    public string? TokenHash { get; }

    /// <summary>Gets when the signer signed, or null.</summary>
    public DateTime? SignedAt { get; }

    /// <summary>Gets the hash that proves the signature, or null.</summary>
    public string? SignatureHash { get; }

    /// <summary>Gets why the signer declined, or null.</summary>
    public string? DeclineReason { get; }

    /// <summary>Sets the company of the signer.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
