// <copyright file="GetCrmOpportunityHistoryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Handles <see cref="GetCrmOpportunityHistoryQuery"/>.</summary>
/// <param name="opportunities">The opportunities.</param>
/// <param name="history">The history.</param>
/// <param name="stages">The stages.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetCrmOpportunityHistoryQueryHandler(
    IRepository<CrmOpportunity> opportunities,
    IRepository<CrmOpportunityStageHistory> history,
    IRepository<CrmPipelineStage> stages,
    IMapper mapper)
    : IRequestHandler<GetCrmOpportunityHistoryQuery, IReadOnlyList<CrmStageHistoryDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmStageHistoryDto>> Handle(GetCrmOpportunityHistoryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CrmStageHistoryDto>> HandleCoreAsync(GetCrmOpportunityHistoryQuery request, CancellationToken cancellationToken)
    {
        var id = request.Id;
        if (!await opportunities.AnyAsync(o => o.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw EntityNotFoundException.For(nameof(CrmOpportunity), id);
        }

        var rows = await history.ListAsync(h => h.OpportunityId == id, cancellationToken).ConfigureAwait(false);
        var all = await stages.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var labels = all.ToDictionary(s => s.Id, s => CrmText.Label(s.Translations, s.Name));
        var result = new List<CrmStageHistoryDto>();
        foreach (var row in rows.OrderByDescending(h => h.CreatedAt).ThenByDescending(h => h.Id))
        {
            var dto = mapper.Map<CrmStageHistoryDto>(row);
            dto.FromStage = row.FromStageId is { } from ? labels.GetValueOrDefault(from) : null;
            dto.ToStage = labels.GetValueOrDefault(row.ToStageId) ?? string.Empty;
            result.Add(dto);
        }

        return result;
    }
}
