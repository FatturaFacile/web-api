// <copyright file="GetAssetHistoryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>Handles <see cref="GetAssetHistoryQuery"/> (Laravel "FixedAssetController::history"): at most 100 rows of each kind, latest first.</summary>
/// <param name="assets">The assets.</param>
/// <param name="transfers">The transfers.</param>
/// <param name="valuations">The valuations.</param>
/// <param name="improvements">The improvements.</param>
/// <param name="disposals">The disposals.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetAssetHistoryQueryHandler(
    IRepository<ManagedAsset> assets,
    IRepository<AssetTransfer> transfers,
    IRepository<AssetValuation> valuations,
    IRepository<AssetImprovement> improvements,
    IRepository<AssetDisposal> disposals,
    IMapper mapper) : IRequestHandler<GetAssetHistoryQuery, AssetHistoryDto>
{
    private const int Limit = 100;

    /// <inheritdoc/>
    public Task<AssetHistoryDto> Handle(GetAssetHistoryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static List<TDto> Latest<TEntity, TDto>(IReadOnlyList<TEntity> rows, IMapper mapper)
        where TEntity : BaseEnterpriseEntity =>
        [.. rows.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id).Take(Limit).Select(mapper.Map<TDto>)];

    private async Task<AssetHistoryDto> HandleCoreAsync(GetAssetHistoryQuery request, CancellationToken cancellationToken)
    {
        if (!await assets.AnyAsync(a => a.Id == request.AssetId, cancellationToken).ConfigureAwait(false))
        {
            throw AssetManagementErrors.AssetNotFound();
        }

        var id = request.AssetId;
        return new AssetHistoryDto
        {
            Transfers = Latest<AssetTransfer, AssetTransferDto>(await transfers.ListAsync(t => t.AssetId == id, cancellationToken).ConfigureAwait(false), mapper),
            Valuations = Latest<AssetValuation, AssetValuationDto>(await valuations.ListAsync(v => v.AssetId == id, cancellationToken).ConfigureAwait(false), mapper),
            Improvements = Latest<AssetImprovement, AssetImprovementDto>(await improvements.ListAsync(i => i.AssetId == id, cancellationToken).ConfigureAwait(false), mapper),
            Disposals = Latest<AssetDisposal, AssetDisposalDto>(await disposals.ListAsync(d => d.AssetId == id, cancellationToken).ConfigureAwait(false), mapper),
        };
    }
}
