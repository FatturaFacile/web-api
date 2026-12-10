// <copyright file="GetCountPolicyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.CountPolicy;

/// <summary>
/// Handles <see cref="GetCountPolicyQuery"/>.
/// </summary>
/// <param name="policies">The counting policies.</param>
public sealed class GetCountPolicyQueryHandler(IRepository<InventoryCountPolicy> policies) : IRequestHandler<GetCountPolicyQuery, CountPolicyDto>
{
    /// <inheritdoc/>
    public Task<CountPolicyDto> Handle(GetCountPolicyQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<CountPolicyDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var stored = (await policies.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return CountPolicyDto.From(stored);
    }
}
