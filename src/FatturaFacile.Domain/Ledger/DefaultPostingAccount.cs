// <copyright file="DefaultPostingAccount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The account a tenant chose for a posting role (table "gl_default_posting_accounts", Laravel "DefaultPostingAccount").
/// </summary>
public sealed class DefaultPostingAccount : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the role.
    /// </summary>
    public const int RoleMaxLength = 50;

    /// <summary>
    /// Initializes a new instance of the <see cref="DefaultPostingAccount"/> class.
    /// </summary>
    /// <param name="role">The posting role.</param>
    /// <param name="accountId">The account that serves the role.</param>
    /// <exception cref="ArgumentException">The role does not exist or the account is empty.</exception>
    public DefaultPostingAccount(string role, Guid accountId)
    {
        Role = PostingAccountRoles.IsValid(role)
            ? CatalogText.Required(role, RoleMaxLength, nameof(role))
            : throw new ArgumentException("The posting account role does not exist.", nameof(role));
        Replace(accountId);
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the posting role.
    /// </summary>
    public string Role { get; }

    /// <summary>
    /// Gets the account that serves the role.
    /// </summary>
    public Guid AccountId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Points the role to another account.
    /// </summary>
    /// <param name="accountId">The account that serves the role.</param>
    /// <exception cref="ArgumentException">The account is empty.</exception>
    public void Replace(Guid accountId) =>
        AccountId = accountId == Guid.Empty ? throw new ArgumentException("An account is required.", nameof(accountId)) : accountId;
}
