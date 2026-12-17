// <copyright file="GetMrpPeggingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MrpPlanning.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.MrpPlanning;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MrpPlanning.Proposals;

/// <summary>Reads the proposals of the run and walks the graph.</summary>
/// <param name="proposals">The proposals.</param>
/// <param name="items">The items.</param>
public sealed class GetMrpPeggingQueryHandler(
    IRepository<MrpActionProposal> proposals,
    IRepository<ManufacturingItem> items)
    : IRequestHandler<GetMrpPeggingQuery, MrpPeggingTreeDto>
{
    /// <inheritdoc/>
    public Task<MrpPeggingTreeDto> Handle(GetMrpPeggingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MrpPeggingTreeDto> HandleCoreAsync(GetMrpPeggingQuery request, CancellationToken cancellationToken)
    {
        var target = await proposals.GetByIdAsync(request.ProposalId, cancellationToken).ConfigureAwait(false) ?? throw MrpErrors.ProposalNotFound();
        var runId = target.RunId;
        var rows = await proposals.ListAsync(p => p.RunId == runId, cancellationToken).ConfigureAwait(false);
        var ids = rows.Select(p => p.ItemId).Distinct().ToList();
        var byItem = (await items.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        return MrpPeggingBuilder.Build(target, rows.ToDictionary(p => p.Id.ToString(), StringComparer.Ordinal), byItem);
    }
}
