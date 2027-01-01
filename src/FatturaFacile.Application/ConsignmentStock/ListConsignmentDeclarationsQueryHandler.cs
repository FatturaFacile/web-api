// <copyright file="ListConsignmentDeclarationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Handles <see cref="ListConsignmentDeclarationsQuery"/>.
/// </summary>
/// <param name="declarations">The declarations.</param>
/// <param name="executor">The executor.</param>
public sealed class ListConsignmentDeclarationsQueryHandler(
    IRepository<ConsignmentDeclaration> declarations,
    IQueryExecutor executor)
    : IRequestHandler<ListConsignmentDeclarationsQuery, GridPagedResult<ConsignmentDeclarationDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<ConsignmentDeclarationDto>> Handle(ListConsignmentDeclarationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<ConsignmentDeclarationDto>> HandleCoreAsync(ListConsignmentDeclarationsQuery request, CancellationToken cancellationToken)
    {
        var query = declarations.Query();
        if (request.AgreementId is { } agreement)
        {
            query = query.Where(d => d.AgreementId == agreement);
        }

        if (!string.IsNullOrEmpty(request.DeclarationType))
        {
            query = query.Where(d => d.DeclarationType == request.DeclarationType);
        }

        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(
            query.OrderByDescending(d => d.PeriodDate).ThenByDescending(d => d.CreatedAt).ThenByDescending(d => d.Id).Skip((request.Page - 1) * request.PerPage).Take(request.PerPage),
            cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<ConsignmentDeclarationDto>([.. rows.Select(ConsignmentViews.Declaration)], total, request.Page, request.PerPage);
    }
}
