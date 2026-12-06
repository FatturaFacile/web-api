// <copyright file="ListCustomsTaricCodesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Catalog.CustomsTaric;

/// <summary>
/// Handles <see cref="ListCustomsTaricCodesQuery"/>.
/// </summary>
/// <param name="codes">The tariff code repository.</param>
/// <param name="search">The text search.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCustomsTaricCodesQueryHandler(IRepository<CustomsTaricCode> codes, ITaricCodeSearch search, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListCustomsTaricCodesQuery, GridResult<CustomsTaricCodeDto>>
{
    /// <summary>
    /// Gets the grid columns (the scalar attributes except the decimals, which SQLite cannot sort).
    /// </summary>
    public static GridColumnMap<CustomsTaricCode> Columns { get; } = new GridColumnMap<CustomsTaricCode>()
        .Add("id", c => c.Id)
        .Add("code", c => c.Code)
        .Add("level", c => c.Level)
        .Add("chapter", c => c.Chapter)
        .Add("supplementary_unit", c => c.SupplementaryUnit)
        .Add("is_active", c => c.IsActive)
        .Add("valid_from", c => c.ValidFrom)
        .Add("valid_to", c => c.ValidTo)
        .Add("duty_specific_currency", c => c.DutySpecificCurrency)
        .Add("duty_specific_unit", c => c.DutySpecificUnit)
        .Add("source", c => c.Source)
        .Add("imported_at", c => c.ImportedAt)
        .Add("created_at", c => c.CreatedAt)
        .Add("updated_at", c => c.UpdatedAt);

    /// <inheritdoc/>
    public Task<GridResult<CustomsTaricCodeDto>> Handle(ListCustomsTaricCodesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CustomsTaricCodeDto>> HandleCoreAsync(ListCustomsTaricCodesQuery request, CancellationToken cancellationToken)
    {
        var query = codes.Query();

        var text = request.Search?.Trim();
        if (!string.IsNullOrEmpty(text))
        {
            query = search.Search(query, text);
        }

        if (!string.IsNullOrWhiteSpace(request.Level))
        {
            var level = request.Level;
            query = query.Where(c => c.Level == level);
        }

        if (request.IsActive is { } isActive)
        {
            query = query.Where(c => c.IsActive == isActive);
        }

        if (request.ValidOn is { } validOn)
        {
            query = query.Where(c => (c.ValidFrom == null || c.ValidFrom <= validOn) && (c.ValidTo == null || c.ValidTo >= validOn));
        }

        var page = await gridQuery.ExecuteAsync(query.OrderBy(c => c.Code), Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(mapper.Map<CustomsTaricCodeDto>);
    }
}
