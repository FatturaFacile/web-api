// <copyright file="ListMrpProposalsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.MrpPlanning.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.MrpPlanning;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MrpPlanning.Proposals;

/// <summary>Lists the proposals by need date.</summary>
/// <param name="runs">The runs.</param>
/// <param name="proposals">The proposals.</param>
/// <param name="items">The items.</param>
/// <param name="gridQuery">The gridQuery.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListMrpProposalsQueryHandler(
    IRepository<MrpRunExecution> runs,
    IRepository<MrpActionProposal> proposals,
    IRepository<ManufacturingItem> items,
    IGridQuery gridQuery,
    IMapper mapper)
    : IRequestHandler<ListMrpProposalsQuery, GridResult<MrpProposalDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<MrpProposalDto>> Handle(ListMrpProposalsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Guid? QueryGuid(string? value) => string.IsNullOrEmpty(value) ? null : Guid.Parse(value);

    private static DateOnly? QueryDate(string? value) => string.IsNullOrEmpty(value) ? null : DateOnly.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    private async Task<GridResult<MrpProposalDto>> HandleCoreAsync(ListMrpProposalsQuery request, CancellationToken cancellationToken)
    {
        var runId = QueryGuid(request.RunId) ?? (await runs.ListAsync(r => r.Status == MrpVocabulary.Completed, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(r => r.CompletedAt).FirstOrDefault()?.Id ?? throw MrpErrors.NoCompletedRun();
        var selection = proposals.Query().Where(p => p.RunId == runId);
        if (!string.IsNullOrEmpty(request.ProposalType))
        {
            selection = selection.Where(p => p.ProposalType == request.ProposalType);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            selection = selection.Where(p => p.Status == request.Status);
        }

        if (!string.IsNullOrEmpty(request.ExceptionCode))
        {
            var flag = "|" + request.ExceptionCode + "|";
            selection = selection.Where(p => p.ExceptionFlags.Contains(flag));
        }

        if (QueryGuid(request.ItemId) is { } itemId)
        {
            selection = selection.Where(p => p.ItemId == itemId);
        }

        if (QueryGuid(request.WorkCenterId) is { } centerId)
        {
            selection = selection.Where(p => p.WorkCenterId == centerId);
        }

        if (QueryDate(request.NeedByFrom) is { } from)
        {
            selection = selection.Where(p => p.NeedByDate >= from);
        }

        if (QueryDate(request.NeedByTo) is { } to)
        {
            selection = selection.Where(p => p.NeedByDate <= to);
        }

        var result = await gridQuery.ExecuteAsync(selection.OrderBy(p => p.NeedByDate).ThenBy(p => p.Id), MrpProposalListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var ids = result.Page?.Items.Select(p => p.ItemId).Distinct().ToList() ?? [];
        var byItem = (await items.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        return result.Map(p =>
        {
            var item = byItem.GetValueOrDefault(p.ItemId);
            return mapper.Map<MrpProposalDto>(p) with { ItemCode = item?.ItemCode, ItemName = item?.Name };
        });
    }
}
