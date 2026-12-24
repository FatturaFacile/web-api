// <copyright file="ListCustomsTariffHistoryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs;

/// <summary>Handles <see cref="ListCustomsTariffHistoryQuery"/>; cancelled and deleted declarations do not count.</summary>
/// <param name="declarations">The declarations.</param>
/// <param name="items">The lines.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCustomsTariffHistoryQueryHandler(
    IRepository<CustomsDeclaration> declarations,
    IRepository<CustomsDeclarationItem> items,
    IGridQuery gridQuery,
    IQueryExecutor executor,
    IMapper mapper)
    : IRequestHandler<ListCustomsTariffHistoryQuery, GridResult<CustomsTariffHistoryDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CustomsTariffHistoryDto>> Handle(ListCustomsTariffHistoryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CustomsTariffHistoryDto>> HandleCoreAsync(ListCustomsTariffHistoryQuery request, CancellationToken cancellationToken)
    {
        var scope = declarations.Query().Where(d => d.Status != CustomsDeclarationStatuses.Cancelled);
        if (request.ConsigneeContactId is { } consignee)
        {
            scope = scope.Where(d => d.ConsigneeContactId == consignee);
        }

        var lines = items.Query();
        var search = request.Search?.Trim();
        if (!string.IsNullOrEmpty(search))
        {
#pragma warning disable CA1304, CA1311, CA1862, MA0011, S1449 // Translated to SQL: the database folds the case.
            var needle = search.ToLower();
            lines = lines.Where(i => i.Description.ToLower().Contains(needle));
#pragma warning restore CA1304, CA1311, CA1862, MA0011, S1449
        }

        var code = request.CommodityCode?.Trim();
        if (!string.IsNullOrEmpty(code))
        {
            lines = lines.Where(i => i.CommodityCode.StartsWith(code));
        }

        var origin = request.OriginCountry?.Trim();
        if (!string.IsNullOrEmpty(origin))
        {
            lines = lines.Where(i => i.OriginCountry == origin);
        }

        var groups = lines
            .Join(scope, i => i.DeclarationId, d => d.Id, (i, d) => new { i.CommodityCode, i.StatisticalCode, i.OriginCountry, i.Description, i.PackagingType, d.CreatedAt })
            .GroupBy(x => new { x.CommodityCode, x.StatisticalCode, x.OriginCountry, x.Description, x.PackagingType })
            .Select(g => new CustomsTariffGroup
            {
                CommodityCode = g.Key.CommodityCode,
                StatisticalCode = g.Key.StatisticalCode,
                OriginCountry = g.Key.OriginCountry,
                Description = g.Key.Description,
                PackagingType = g.Key.PackagingType,
                TimesUsed = g.Count(),
                LastUsedAt = g.Max(x => x.CreatedAt),
            })
            .OrderByDescending(g => g.LastUsedAt)
            .ThenBy(g => g.CommodityCode)
            .ThenBy(g => g.Description);
        var page = await gridQuery.ExecuteAsync(groups, CustomsListings.TariffHistory, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var result = page.Map(mapper.Map<CustomsTariffHistoryDto>);
        if (result.Page is { } found)
        {
            await AttachLastItemsAsync(found.Items, lines, scope, cancellationToken).ConfigureAwait(false);
        }

        return result;
    }

    /// <summary>Databases have no portable "max" of a UUID: the newest line of each group of the page is picked here.</summary>
    /// <param name="page">The groups of the page.</param>
    /// <param name="lines">The lines that match.</param>
    /// <param name="scope">The declarations in scope.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    private async Task AttachLastItemsAsync(
        IReadOnlyList<CustomsTariffHistoryDto> page,
        IQueryable<CustomsDeclarationItem> lines,
        IQueryable<CustomsDeclaration> scope,
        CancellationToken cancellationToken)
    {
        var codes = page.Select(p => p.CommodityCode).Distinct(StringComparer.Ordinal).ToList();
        var candidates = await executor.ToListAsync(
            lines.Where(i => codes.Contains(i.CommodityCode) && scope.Any(d => d.Id == i.DeclarationId)),
            cancellationToken).ConfigureAwait(false);
        var newest = candidates
            .GroupBy(i => (i.CommodityCode, i.StatisticalCode, i.OriginCountry, i.Description, i.PackagingType))
            .ToDictionary(g => g.Key, g => g.Max(i => i.Id));
        foreach (var row in page)
        {
            row.LastItemId = newest.GetValueOrDefault((row.CommodityCode, row.StatisticalCode, row.OriginCountry, row.Description, row.PackagingType));
        }
    }
}
