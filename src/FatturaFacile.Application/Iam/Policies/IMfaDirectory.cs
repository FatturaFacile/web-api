// <copyright file="IMfaDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// Reads the second factor state of accounts in bulk.
/// </summary>
public interface IMfaDirectory
{
    /// <summary>
    /// Lists the accounts with the given identifiers.
    /// </summary>
    /// <param name="userIds">The identifiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accounts found.</returns>
    public Task<IReadOnlyList<MfaAccount>> ListAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken);
}
