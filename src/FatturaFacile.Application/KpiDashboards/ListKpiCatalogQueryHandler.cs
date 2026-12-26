// <copyright file="ListKpiCatalogQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Handles <see cref="ListKpiCatalogQuery"/>.</summary>
/// <param name="mapper">The mapper.</param>
public sealed class ListKpiCatalogQueryHandler(IMapper mapper) : IRequestHandler<ListKpiCatalogQuery, IReadOnlyList<KpiCatalogEntryDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<KpiCatalogEntryDto>> Handle(ListKpiCatalogQuery request, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<KpiCatalogEntryDto>>(mapper.Map<List<KpiCatalogEntryDto>>(KpiCatalogue.All));
}
