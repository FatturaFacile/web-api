// <copyright file="GetAdrUnCatalogEntryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Reads an entry.</summary>
/// <param name="catalog">The catalog dependency.</param>
/// <param name="mapper">The mapper dependency.</param>
public sealed class GetAdrUnCatalogEntryQueryHandler(
    IRepository<AdrUnCatalogEntry> catalog,
    IMapper mapper)
    : IRequestHandler<GetAdrUnCatalogEntryQuery, AdrUnCatalogEntryDto>
{
    /// <inheritdoc/>
    public Task<AdrUnCatalogEntryDto> Handle(GetAdrUnCatalogEntryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AdrUnCatalogEntryDto> HandleCoreAsync(GetAdrUnCatalogEntryQuery request, CancellationToken cancellationToken)
    {
        return mapper.Map<AdrUnCatalogEntryDto>(await catalog.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw DangerousGoodsErrors.NotFound("dg_catalog_entry_not_found"));
    }
}
