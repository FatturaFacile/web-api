// <copyright file="ListAvailableRepresentativesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Agents;

/// <summary>
/// Handles <see cref="ListAvailableRepresentativesQuery"/>.
/// </summary>
/// <param name="representatives">The sales representatives.</param>
/// <param name="profiles">The agent profiles.</param>
public sealed class ListAvailableRepresentativesQueryHandler(IRepository<SalesRepresentative> representatives, IRepository<AgentProfile> profiles)
    : IRequestHandler<ListAvailableRepresentativesQuery, IReadOnlyList<AgentRepresentativeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AgentRepresentativeDto>> Handle(ListAvailableRepresentativesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<AgentRepresentativeDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var taken = (await profiles.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).Select(p => p.SalesRepresentativeId).ToHashSet();
        var rows = await representatives.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.Where(r => !taken.Contains(r.Id))
                .OrderBy(r => r.Name, StringComparer.Ordinal)
                .ThenBy(r => r.Id)
                .Select(AgentRepresentativeDto.From),
        ];
    }
}
