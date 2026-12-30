// <copyright file="ListMrnLotsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Handles <see cref="ListMrnLotsQuery"/>.
/// </summary>
/// <param name="lots">The lots.</param>
/// <param name="authorizations">The authorizations.</param>
/// <param name="executor">The query executor.</param>
/// <param name="views">The lot views.</param>
public sealed class ListMrnLotsQueryHandler(
    IRepository<BondedMrnLot> lots,
    IRepository<CustomsWarehouseAuthorization> authorizations,
    IQueryExecutor executor,
    BondedViews views)
    : IRequestHandler<ListMrnLotsQuery, GridPagedResult<MrnLotDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<MrnLotDto>> Handle(ListMrnLotsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<MrnLotDto>> HandleCoreAsync(ListMrnLotsQuery request, CancellationToken cancellationToken)
    {
        var query = lots.Query();
        if (!string.IsNullOrEmpty(request.Mrn))
        {
            var mrn = request.Mrn.ToUpperInvariant();
            query = query.Where(l => l.MrnNumber.Contains(mrn));
        }

        if (!string.IsNullOrEmpty(request.Taric))
        {
            string taric = new([.. request.Taric.Where(char.IsAsciiDigit)]);
            query = query.Where(l => l.TaricHsCode.StartsWith(taric));
        }

        if (!string.IsNullOrEmpty(request.Origin))
        {
            var origin = request.Origin.ToUpperInvariant();
            query = query.Where(l => l.CountryOfOrigin == origin);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            query = query.Where(l => l.CustomsStatus == request.Status);
        }

        if (request.AuthorizationId is { } authorizationId)
        {
            query = query.Where(l => l.AuthorizationId == authorizationId);
        }

        if (request.ProductId is { } productId)
        {
            query = query.Where(l => l.ProductId == productId);
        }

        if (!string.IsNullOrEmpty(request.DeclarationType))
        {
            query = query.Where(l => l.DeclarationType == request.DeclarationType);
        }

        if (!string.IsNullOrEmpty(request.RegimeType))
        {
            var ids = (await authorizations.ListAsync(a => a.RegimeType == request.RegimeType, cancellationToken).ConfigureAwait(false))
                .Select(a => a.Id)
                .ToList();
            query = query.Where(l => ids.Contains(l.AuthorizationId));
        }

        if (request.HasBalance)
        {
            // A lot has no quantity left exactly when it is fully discharged; comparing the status stays provider agnostic.
            query = query.Where(l => l.CustomsStatus != BondedWarehouseVocabulary.StatusFullyDischarged);
        }

        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(
            query.OrderByDescending(l => l.EntryDate).ThenBy(l => l.MrnNumber).Skip((request.Page - 1) * request.PerPage).Take(request.PerPage),
            cancellationToken).ConfigureAwait(false);
        var items = await views.LotsAsync(rows, cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<MrnLotDto>(items, total, request.Page, request.PerPage);
    }
}
