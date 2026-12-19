// <copyright file="ListFrontierMunicipalitiesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ListFrontierMunicipalitiesQuery"/>.</summary>
/// <param name="municipalities">The municipalities.</param>
/// <param name="queries">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListFrontierMunicipalitiesQueryHandler(IRepository<PayrollFrontierMunicipality> municipalities, IQueryExecutor queries, IMapper mapper)
    : IRequestHandler<ListFrontierMunicipalitiesQuery, IReadOnlyList<FrontierMunicipalityDto>>
{
    private const int MaxRows = 200;

    /// <inheritdoc/>
    public Task<IReadOnlyList<FrontierMunicipalityDto>> Handle(ListFrontierMunicipalitiesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<FrontierMunicipalityDto>> HandleCoreAsync(ListFrontierMunicipalitiesQuery request, CancellationToken cancellationToken)
    {
        var query = municipalities.Query();
        if (request.Filter.Search is { Length: > 0 } search)
        {
            var term = search.ToUpperInvariant();
            query = query.Where(m => m.Name.ToUpperInvariant().Contains(term) || m.IstatCode.Contains(term));
        }

        var rows = await queries.ToListAsync(query.OrderBy(m => m.Name).ThenBy(m => m.IstatCode).Take(MaxRows), cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(mapper.Map<FrontierMunicipalityDto>)];
    }
}
