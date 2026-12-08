// <copyright file="IPublicHostChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sdi.Common;

/// <summary>
/// Tells whether the server may connect to a mail host named by a tenant.
/// </summary>
public interface IPublicHostChecker
{
    /// <summary>
    /// Resolves a host name or address.
    /// </summary>
    /// <param name="host">The host.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns><see langword="true"/> when every address of the host may be reached.</returns>
    public Task<bool> IsAllowedAsync(string host, CancellationToken cancellationToken);
}
