// <copyright file="ListFreeTradeAgreementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Catalog.TradeAgreements;

/// <summary>
/// Handles <see cref="ListFreeTradeAgreementsQuery"/>.
/// </summary>
/// <param name="agreements">The agreement repository.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListFreeTradeAgreementsQueryHandler(IRepository<FreeTradeAgreement> agreements, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListFreeTradeAgreementsQuery, GridResult<FreeTradeAgreementDto>>
{
    /// <summary>
    /// Gets the grid columns (the scalar attributes except the decimals, which SQLite cannot sort).
    /// </summary>
    public static GridColumnMap<FreeTradeAgreement> Columns { get; } = new GridColumnMap<FreeTradeAgreement>()
        .Add("id", a => a.Id)
        .Add("code", a => a.Code)
        .Add("supports_approved_exporter", a => a.SupportsApprovedExporter)
        .Add("supports_rex", a => a.SupportsRex)
        .Add("notes", a => a.Notes)
        .Add("is_active", a => a.IsActive)
        .Add("created_at", a => a.CreatedAt)
        .Add("updated_at", a => a.UpdatedAt);

    /// <inheritdoc/>
    public Task<GridResult<FreeTradeAgreementDto>> Handle(ListFreeTradeAgreementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<FreeTradeAgreementDto>> HandleCoreAsync(ListFreeTradeAgreementsQuery request, CancellationToken cancellationToken)
    {
        var query = agreements.Query();
        if (request.IsActive is { } isActive)
        {
            query = query.Where(a => a.IsActive == isActive);
        }

        var page = await gridQuery.ExecuteAsync(query.OrderBy(a => a.Code), Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(mapper.Map<FreeTradeAgreementDto>);
    }
}
