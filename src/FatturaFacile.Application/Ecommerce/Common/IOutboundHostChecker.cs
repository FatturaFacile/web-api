// <copyright file="IOutboundHostChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ecommerce.Common;

/// <summary>
/// Decides whether the server may call a host on behalf of a company (server-side request forgery defence): a host is
/// accepted only when every address it resolves to is public.
/// </summary>
public interface IOutboundHostChecker
{
    /// <summary>Tells whether a host is public.</summary>
    /// <param name="host">The host name or address.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the host resolves to public addresses only.</returns>
    public Task<bool> IsPublicHostAsync(string host, CancellationToken cancellationToken);
}
