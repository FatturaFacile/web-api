// <copyright file="ListVatActivitiesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Handles <see cref="ListVatActivitiesQuery"/>.</summary>
/// <param name="activities">The activities.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListVatActivitiesQueryHandler(IRepository<SeparateVatActivityArt36> activities, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListVatActivitiesQuery, GridResult<VatActivityDto>>
{
    private static readonly GridColumnMap<SeparateVatActivityArt36> Columns = new GridColumnMap<SeparateVatActivityArt36>()
        .Add("activity_code", a => a.ActivityCode)
        .Add("ateco_code", a => a.AtecoCode)
        .Add("description", a => a.Description)
        .Add("regime_type", a => a.RegimeType)
        .Add("is_main_activity", a => a.IsMainActivity)
        .Add("is_active", a => a.IsActive);

    /// <inheritdoc/>
    public Task<GridResult<VatActivityDto>> Handle(ListVatActivitiesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = activities.Query();
        if (request.IsActive is { } active)
        {
            query = query.Where(a => a.IsActive == active);
        }

        return gridQuery.ExecuteAsync(
            query.OrderByDescending(a => a.IsMainActivity).ThenBy(a => a.ActivityCode),
            Columns,
            request.Grid,
            q => q.ProjectTo<VatActivityDto>(mapper.ConfigurationProvider),
            cancellationToken);
    }
}
