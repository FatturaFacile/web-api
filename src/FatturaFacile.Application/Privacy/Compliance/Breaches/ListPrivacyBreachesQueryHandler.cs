// <copyright file="ListPrivacyBreachesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Breaches;

/// <summary>
/// Handles <see cref="ListPrivacyBreachesQuery"/>.
/// </summary>
/// <param name="breaches">The breach repository.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class ListPrivacyBreachesQueryHandler(IRepository<PrivacyDataBreach> breaches, PrivacyBreachAssembler assembler)
    : IRequestHandler<ListPrivacyBreachesQuery, IReadOnlyList<PrivacyDataBreachDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PrivacyDataBreachDto>> Handle(ListPrivacyBreachesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<PrivacyDataBreachDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await breaches.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(b => b.DiscoveredAt).ThenByDescending(b => b.Id).Select(assembler.ToDto)];
    }
}
