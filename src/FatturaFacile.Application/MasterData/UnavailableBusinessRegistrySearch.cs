// <copyright file="UnavailableBusinessRegistrySearch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterData;

/// <summary>The default when no registry driver is configured: no results and a warning.</summary>
public sealed class UnavailableBusinessRegistrySearch : IBusinessRegistrySearch
{
    /// <inheritdoc/>
    public Task<RegistrySearchOutcome> SearchAsync(RegistrySearchRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(new RegistrySearchOutcome([], [new RegistryWarningDto(request.Scope, "unavailable")]));
    }
}
