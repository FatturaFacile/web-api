// <copyright file="ListVarroaCountsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="ListVarroaCountsQuery"/>.
/// </summary>
/// <param name="counts">The counts.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListVarroaCountsQueryHandler(
    IRepository<VarroaCount> counts,
    IMapper mapper)
    : IRequestHandler<ListVarroaCountsQuery, IReadOnlyList<VarroaCountDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<VarroaCountDto>> Handle(ListVarroaCountsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<VarroaCountDto>> HandleCoreAsync(ListVarroaCountsQuery request, CancellationToken cancellationToken)
    {
        Guid? hiveId = null;
        if (!string.IsNullOrWhiteSpace(request.HiveId))
        {
            if (!Guid.TryParse(request.HiveId, out var parsed))
            {
                return [];
            }

            hiveId = parsed;
        }

        var rows = await counts.ListAsync(c => hiveId == null || c.HiveId == hiveId, cancellationToken).ConfigureAwait(false);
        return mapper.Map<List<VarroaCountDto>>(rows.OrderByDescending(c => c.CountedOn).Take(200));
    }
}
