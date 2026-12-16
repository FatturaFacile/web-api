// <copyright file="ListComponentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Components;

/// <summary>Handles <see cref="ListComponentsQuery"/>.</summary>
/// <param name="assets">The assets.</param>
/// <param name="components">The components.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListComponentsQueryHandler(IRepository<ManagedAsset> assets, IRepository<AssetComponent> components, IMapper mapper)
    : IRequestHandler<ListComponentsQuery, IReadOnlyList<AssetComponentDto>>
{
    private const int Limit = 200;

    /// <inheritdoc/>
    public Task<IReadOnlyList<AssetComponentDto>> Handle(ListComponentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<AssetComponentDto>> HandleCoreAsync(ListComponentsQuery request, CancellationToken cancellationToken)
    {
        if (!await assets.AnyAsync(a => a.Id == request.AssetId, cancellationToken).ConfigureAwait(false))
        {
            throw AssetManagementErrors.AssetNotFound();
        }

        var rows = await components.ListAsync(c => c.ParentAssetId == request.AssetId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(c => c.ComponentCode, StringComparer.Ordinal).Take(Limit).Select(mapper.Map<AssetComponentDto>)];
    }
}
