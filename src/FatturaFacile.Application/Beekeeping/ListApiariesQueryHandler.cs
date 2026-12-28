// <copyright file="ListApiariesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="ListApiariesQuery"/>.
/// </summary>
/// <param name="apiaries">The apiaries.</param>
/// <param name="hives">The hives.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListApiariesQueryHandler(IRepository<Apiary> apiaries, IRepository<Hive> hives, IMapper mapper)
    : IRequestHandler<ListApiariesQuery, IReadOnlyList<ApiaryDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<ApiaryDto>> Handle(ListApiariesQuery request, CancellationToken cancellationToken)
    {
        var rows = await apiaries.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var counts = (await hives.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false))
            .GroupBy(h => h.ApiaryId)
            .ToDictionary(g => g.Key, g => g.Count());
        return
        [
            .. rows.OrderBy(a => a.Code, StringComparer.Ordinal)
                .Select(a => mapper.Map<ApiaryDto>(a) with { HivesCount = counts.GetValueOrDefault(a.Id) }),
        ];
    }
}
