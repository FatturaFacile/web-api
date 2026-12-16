// <copyright file="CommissionAssetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Assets;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>Handles <see cref="CommissionAssetCommand"/> (Laravel "AssetLifecycleService::commissionAsset").</summary>
/// <param name="assets">The assets.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CommissionAssetCommandHandler(IRepository<ManagedAsset> assets, IDateTimeProvider clock, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CommissionAssetCommand, ManagedAssetDto>
{
    /// <inheritdoc/>
    public Task<ManagedAssetDto> Handle(CommissionAssetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ManagedAssetDto> HandleCoreAsync(CommissionAssetCommand request, CancellationToken cancellationToken)
    {
        var asset = await assets.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.AssetNotFound();
        AssetGuards.EnsureUnlocked(asset);
        if (!string.Equals(asset.Status, AssetStatuses.Capitalized, StringComparison.Ordinal) && !string.Equals(asset.Status, AssetStatuses.Commissioned, StringComparison.Ordinal))
        {
            throw AssetManagementErrors.NotCommissionable(asset.Status);
        }

        var date = request.CommissioningDate.Value ?? DateOnly.FromDateTime(clock.UtcNow);
        asset.Status = AssetStatuses.InService;
        asset.CommissioningDate = date;
        asset.InServiceDate ??= date;
        assets.Update(asset);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ManagedAssetDto>(asset);
    }
}
