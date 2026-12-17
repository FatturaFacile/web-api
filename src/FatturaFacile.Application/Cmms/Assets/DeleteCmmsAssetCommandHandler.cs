// <copyright file="DeleteCmmsAssetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>Handles <see cref="DeleteCmmsAssetCommand"/>.</summary>
/// <param name="book">The asset book.</param>
/// <param name="assets">The managed assets.</param>
/// <param name="profiles">The plant profiles.</param>
/// <param name="details">The CMMS details.</param>
/// <param name="orders">The work orders.</param>
/// <param name="plans">The maintenance plans.</param>
/// <param name="rules">The condition rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCmmsAssetCommandHandler(CmmsAssetBook book, IRepository<ManagedAsset> assets, IRepository<QmcPlantAssetProfile> profiles, IRepository<CmmsAssetDetail> details, IRepository<MaintenanceWorkOrder> orders, IRepository<MaintenancePlan> plans, IRepository<QmcConditionRule> rules, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCmmsAssetCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCmmsAssetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCmmsAssetCommand request, CancellationToken cancellationToken)
    {
        var asset = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var id = asset.Id;
        if (await assets.AnyAsync(x => x.ParentAssetId == id, cancellationToken).ConfigureAwait(false))
        {
            throw CmmsErrors.HasChildren();
        }

        if (await orders.AnyAsync(x => x.AssetId == id, cancellationToken).ConfigureAwait(false)
            || await plans.AnyAsync(x => x.AssetId == id, cancellationToken).ConfigureAwait(false)
            || await rules.AnyAsync(x => x.AssetId == id, cancellationToken).ConfigureAwait(false))
        {
            throw CmmsErrors.HasHistory();
        }

        if (asset.AcquisitionCost != 0m || !string.Equals(asset.Status, AssetStatuses.Registered, StringComparison.Ordinal))
        {
            throw CmmsErrors.InRegister();
        }

        // The code is unique in the database, deleted rows included: it is freed for a new asset.
        var suffix = "~" + id.ToString("N")[^12..];
        asset.AssetNumber = string.Concat(asset.AssetNumber.AsSpan(0, Math.Min(asset.AssetNumber.Length, 60 - suffix.Length)), suffix);
        asset.BarcodeTag = null;
        assets.Update(asset);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        foreach (var profile in await profiles.ListAsync(x => x.AssetId == id, cancellationToken).ConfigureAwait(false))
        {
            profiles.Remove(profile);
        }

        foreach (var detail in await details.ListAsync(x => x.AssetId == id, cancellationToken).ConfigureAwait(false))
        {
            details.Remove(detail);
        }

        assets.Remove(asset);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
