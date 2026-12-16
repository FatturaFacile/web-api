// <copyright file="CapitalizeAssetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AssetManagement.Assets;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>Handles <see cref="CapitalizeAssetCommand"/> (Laravel "FixedAssetController::capitalize").</summary>
/// <param name="assets">The assets.</param>
/// <param name="capitalizer">The capitalizer.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CapitalizeAssetCommandHandler(IRepository<ManagedAsset> assets, AssetCapitalizer capitalizer, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CapitalizeAssetCommand, ManagedAssetDto>
{
    /// <inheritdoc/>
    public Task<ManagedAssetDto> Handle(CapitalizeAssetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ManagedAssetDto> HandleCoreAsync(CapitalizeAssetCommand request, CancellationToken cancellationToken)
    {
        var asset = await assets.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.AssetNotFound();
        var parameters = new CapitalizationRequest(
            request.CapitalizedCost.Value ?? 0m,
            request.SalvageValue.Value ?? asset.SalvageValue,
            request.CapitalizationDate.Value,
            request.InServiceDate.Value,
            request.DepreciationStartDate.Value,
            request.ProRataConvention.Value,
            request.DepreciationMethod.Value,
            request.UsefulLifeYears.Value,
            request.AutoPostToGl.Value ?? true);
        await capitalizer.CapitalizeAsync(asset, parameters, cancellationToken).ConfigureAwait(false);
        assets.Update(asset);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ManagedAssetDto>(asset);
    }
}
