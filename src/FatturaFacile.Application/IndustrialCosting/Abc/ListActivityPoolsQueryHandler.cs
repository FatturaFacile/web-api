// <copyright file="ListActivityPoolsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>Handles <see cref="ListActivityPoolsQuery"/>.</summary>
/// <param name="pools">The pools.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListActivityPoolsQueryHandler(IRepository<AbcActivityPool> pools, IMapper mapper)
    : IRequestHandler<ListActivityPoolsQuery, IReadOnlyList<ActivityPoolDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<ActivityPoolDto>> Handle(ListActivityPoolsQuery request, CancellationToken cancellationToken)
    {
        var rows = await pools.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(p => p.Code, StringComparer.Ordinal).Select(mapper.Map<ActivityPoolDto>)];
    }
}
