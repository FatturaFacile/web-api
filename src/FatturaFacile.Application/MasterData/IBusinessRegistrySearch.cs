// <copyright file="IBusinessRegistrySearch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterData;

/// <summary>Searches the official business registries. A host with registry credentials registers its own implementation.</summary>
public interface IBusinessRegistrySearch
{
    /// <summary>Searches.</summary>
    /// <param name="request">The search.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<RegistrySearchOutcome> SearchAsync(RegistrySearchRequest request, CancellationToken cancellationToken);
}
