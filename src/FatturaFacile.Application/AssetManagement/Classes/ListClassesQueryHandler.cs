// <copyright file="ListClassesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Classes;

/// <summary>Handles <see cref="ListClassesQuery"/> (Laravel "AssetCatalogController::classes").</summary>
/// <param name="classes">The classes.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListClassesQueryHandler(IRepository<AssetClass> classes, IMapper mapper)
    : IRequestHandler<ListClassesQuery, IReadOnlyList<AssetClassDto>>
{
    private const int Limit = 500;

    /// <inheritdoc/>
    public Task<IReadOnlyList<AssetClassDto>> Handle(ListClassesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<AssetClassDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var found = await classes.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(c => c.Code, StringComparer.Ordinal).Take(Limit).Select(mapper.Map<AssetClassDto>)];
    }
}
