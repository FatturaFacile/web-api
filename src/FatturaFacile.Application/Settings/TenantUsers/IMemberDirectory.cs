// <copyright file="IMemberDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Settings.TenantUsers;

/// <summary>
/// Reads the account data of the users a tenant lists as members.
/// </summary>
public interface IMemberDirectory
{
    /// <summary>
    /// Gets the accounts with the given identifiers; deleted accounts are skipped.
    /// </summary>
    /// <param name="userIds">The user identifiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accounts, in no particular order.</returns>
    public Task<IReadOnlyList<MemberAccount>> ListAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken);
}
