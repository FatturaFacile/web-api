// <copyright file="GetGoodwillQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="GetGoodwillQuery"/>.</summary>
/// <param name="views">The perimeters.</param>
/// <param name="schedules">The schedules.</param>
/// <param name="nodes">The entities.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetGoodwillQueryHandler(PerimeterViews views, IRepository<GoodwillSchedule> schedules, IRepository<OwnershipNode> nodes, IMapper mapper)
    : IRequestHandler<GetGoodwillQuery, IReadOnlyList<GoodwillDto>>
{
    private const string Pending = "pending";

    /// <inheritdoc/>
    public Task<IReadOnlyList<GoodwillDto>> Handle(GetGoodwillQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<GoodwillDto>> HandleCoreAsync(GetGoodwillQuery request, CancellationToken cancellationToken)
    {
        var perimeter = await views.RequireAsync(request.PerimeterId, cancellationToken).ConfigureAwait(false);
        var rows = (await schedules.ListAsync(s => s.PerimeterId == perimeter.Id && s.Kind != Pending, cancellationToken).ConfigureAwait(false))
            .OrderBy(s => s.FiscalYear)
            .ToLookup(s => s.NodeId);
        var members = await nodes.ListAsync(n => n.PerimeterId == perimeter.Id, cancellationToken).ConfigureAwait(false);
        return
        [
            .. members.Where(n => rows.Contains(n.Id)).OrderBy(n => n.Code, StringComparer.Ordinal).Select(n =>
            {
                var first = rows[n.Id].ElementAt(0);
                return new GoodwillDto
                {
                    NodeId = n.Id,
                    NodeName = n.Name,
                    Method = n.ConsolidationMethod,
                    GoodwillPolicy = n.GoodwillPolicy,
                    Years = n.GoodwillAmortizationYears,
                    InitialDifference = GroupMath.Text(first.InitialDifference),
                    Kind = first.Kind,
                    FairValueStepup = GroupMath.Text(first.FairValueStepup),
                    Rows = mapper.Map<IReadOnlyList<GoodwillRowDto>>(rows[n.Id].ToList()),
                };
            }),
        ];
    }
}
