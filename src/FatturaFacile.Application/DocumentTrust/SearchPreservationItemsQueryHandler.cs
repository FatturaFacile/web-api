// <copyright file="SearchPreservationItemsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Handles <see cref="SearchPreservationItemsQuery"/>: the preserved documents that match every filter that was sent, with the state of their package.</summary>
/// <param name="items">The items.</param>
/// <param name="packages">The packages.</param>
/// <param name="logger">The access log.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SearchPreservationItemsQueryHandler(
    IRepository<PreservationItem> items,
    IRepository<PreservationPackage> packages,
    PreservationAccessLogger logger,
    IGridQuery gridQuery,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SearchPreservationItemsQuery, GridResult<PreservationItemDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PreservationItemDto>> Handle(SearchPreservationItemsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<PreservationItem> Narrow(IQueryable<PreservationItem> query, SearchPreservationItemsQuery request)
    {
        if (request.DocumentClass is { } documentClass)
        {
            query = query.Where(i => i.DocumentClass == documentClass);
        }

        if (request.PackageId is { } packageId)
        {
            query = query.Where(i => i.PackageId == packageId);
        }

        if (request.Number is { } number)
        {
            var text = number.ToLowerInvariant();
            query = query.Where(i => (i.DocumentNumber ?? string.Empty).ToLowerInvariant().Contains(text));
        }

        if (request.Counterpart is { } counterpart)
        {
            var text = counterpart.ToLowerInvariant();
            query = query.Where(i => (i.CounterpartName ?? string.Empty).ToLowerInvariant().Contains(text));
        }

        if (request.VatNumber is { } vat)
        {
            var text = vat.ToLowerInvariant();
            query = query.Where(i => (i.CounterpartVatNumber ?? string.Empty).ToLowerInvariant().Contains(text) || (i.OwnVatNumber ?? string.Empty).ToLowerInvariant().Contains(text));
        }

        if (request.DateFrom is { } from)
        {
            query = query.Where(i => i.DocumentDate != null && i.DocumentDate >= from);
        }

        if (request.DateTo is { } to)
        {
            query = query.Where(i => i.DocumentDate != null && i.DocumentDate <= to);
        }

        if (request.Sha256 is { } sha256)
        {
            var hash = sha256.ToLowerInvariant();
            query = query.Where(i => i.Sha256 == hash);
        }

        return query;
    }

    private static Dictionary<string, object?> Describe(SearchPreservationItemsQuery request, GridResult<PreservationItem> result) => new(StringComparer.Ordinal)
    {
        ["document_class"] = request.DocumentClass,
        ["number"] = request.Number,
        ["counterpart"] = request.Counterpart,
        ["vat_number"] = request.VatNumber,
        ["date_from"] = request.DateFrom?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        ["date_to"] = request.DateTo?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        ["sha256"] = request.Sha256,
        ["total"] = result.Page?.Total,
    };

    private async Task<GridResult<PreservationItemDto>> HandleCoreAsync(SearchPreservationItemsQuery request, CancellationToken cancellationToken)
    {
        var ordered = Narrow(items.Query(), request).OrderByDescending(i => i.DocumentDate).ThenBy(i => i.PackageId).ThenBy(i => i.Sequence).ThenBy(i => i.Id);
        var result = await gridQuery.ExecuteAsync(ordered, PreservationListings.Items, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        await logger.RecordAsync(request.PackageId, PreservationAccessLogger.SearchAction, request.IpAddress, Describe(request, result), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result.Map(mapper.Map<PreservationItemDto>);
        }

        var ids = page.Items.Select(i => i.PackageId).Distinct().ToArray();
        var statuses = (await packages.ListAsync(p => ids.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id, p => p.Status);
        return result.Map(row => mapper.Map<PreservationItemDto>(row) with { PackageStatus = statuses.GetValueOrDefault(row.PackageId) });
    }
}
