// <copyright file="ListConsignmentAgreementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Handles <see cref="ListConsignmentAgreementsQuery"/>.
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="executor">The executor.</param>
/// <param name="views">The views.</param>
public sealed class ListConsignmentAgreementsQueryHandler(
    IRepository<ConsignmentAgreement> agreements,
    IQueryExecutor executor,
    ConsignmentViews views)
    : IRequestHandler<ListConsignmentAgreementsQuery, GridPagedResult<ConsignmentAgreementDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<ConsignmentAgreementDto>> Handle(ListConsignmentAgreementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<ConsignmentAgreementDto>> HandleCoreAsync(ListConsignmentAgreementsQuery request, CancellationToken cancellationToken)
    {
        var query = agreements.Query();
        if (!string.IsNullOrEmpty(request.Direction))
        {
            query = query.Where(a => a.Direction == request.Direction);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            query = query.Where(a => a.Status == request.Status);
        }

        if (request.PartnerId is { } partner)
        {
            query = query.Where(a => a.PartnerId == partner);
        }

        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(
            query.OrderByDescending(a => a.CreatedAt).ThenByDescending(a => a.Id).Skip((request.Page - 1) * request.PerPage).Take(request.PerPage),
            cancellationToken).ConfigureAwait(false);
        var items = await views.AgreementsAsync(rows, cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<ConsignmentAgreementDto>(items, total, request.Page, request.PerPage);
    }
}
