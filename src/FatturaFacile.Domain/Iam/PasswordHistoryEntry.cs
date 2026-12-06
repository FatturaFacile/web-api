// <copyright file="PasswordHistoryEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Iam;

/// <summary>
/// A previous password hash of an account (table "password_histories"), used to refuse password reuse.
/// </summary>
public sealed class PasswordHistoryEntry : BaseEnterpriseEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PasswordHistoryEntry"/> class.
    /// </summary>
    /// <param name="userId">The account.</param>
    /// <param name="passwordHash">The Identity password hash.</param>
    public PasswordHistoryEntry(Guid userId, string passwordHash)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("The user is required.", nameof(userId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);
        UserId = userId;
        PasswordHash = passwordHash;
    }

    /// <summary>
    /// Gets the account.
    /// </summary>
    public Guid UserId { get; }

    /// <summary>
    /// Gets the Identity password hash.
    /// </summary>
    public string PasswordHash { get; }
}
