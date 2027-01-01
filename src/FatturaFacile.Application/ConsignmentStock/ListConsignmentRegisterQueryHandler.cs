// <copyright file="ListConsignmentRegisterQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Handles <see cref="ListConsignmentRegisterQuery"/>.
/// </summary>
/// <param name="entries">The entries.</param>
/// <param name="executor">The executor.</param>
/// <param name="views">The views.</param>
public sealed class ListConsignmentRegisterQueryHandler(
    IRepository<ConsignmentRegisterEntry> entries,
    IQueryExecutor executor,
    ConsignmentViews views)
    : IRequestHandler<ListConsignmentRegisterQuery, GridPagedResult<ConsignmentRegisterEntryDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<ConsignmentRegisterEntryDto>> Handle(ListConsignmentRegisterQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<ConsignmentRegisterEntry> Filter(IQueryable<ConsignmentRegisterEntry> query, ListConsignmentRegisterQuery request)
    {
        if (request.AgreementId is { } agreement)
        {
            query = query.Where(e => e.AgreementId == agreement);
        }

        if (request.PartnerId is { } partner)
        {
            query = query.Where(e => e.PartnerId == partner);
        }

        if (!string.IsNullOrEmpty(request.MovementType))
        {
            query = query.Where(e => e.MovementType == request.MovementType);
        }

        if (!string.IsNullOrEmpty(request.IntrastatSection))
        {
            query = query.Where(e => e.IntrastatSection == request.IntrastatSection);
        }

        if (request.From is { } from)
        {
            query = query.Where(e => e.EntryDate >= from);
        }

        return request.To is { } to ? query.Where(e => e.EntryDate <= to) : query;
    }

    private async Task<GridPagedResult<ConsignmentRegisterEntryDto>> HandleCoreAsync(ListConsignmentRegisterQuery request, CancellationToken cancellationToken)
    {
        var query = Filter(entries.Query(), request);
        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(
            query.OrderBy(e => e.EntryNumber).Skip((request.Page - 1) * request.PerPage).Take(request.PerPage),
            cancellationToken).ConfigureAwait(false);
        var items = await views.EntriesAsync(rows, cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<ConsignmentRegisterEntryDto>(items, total, request.Page, request.PerPage);
    }
}
