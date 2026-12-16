// <copyright file="TransferAssetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.AssetManagement.Custody;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>
/// Handles <see cref="TransferAssetCommand"/> (Laravel "AssetLifecycleService::transferAsset" and "performTransfer"): the asset takes the new
/// location, project, cost center and custodian and the transfer is completed. A new custodian also opens a custody record.
/// </summary>
/// <param name="assets">The assets.</param>
/// <param name="transfers">The transfers.</param>
/// <param name="custody">The custody keeper.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class TransferAssetCommandHandler(IRepository<ManagedAsset> assets, IRepository<AssetTransfer> transfers, AssetCustodyKeeper custody, IDateTimeProvider clock, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<TransferAssetCommand, AssetTransferDto>
{
    /// <inheritdoc/>
    public Task<AssetTransferDto> Handle(TransferAssetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssetTransferDto> HandleCoreAsync(TransferAssetCommand request, CancellationToken cancellationToken)
    {
        var asset = await assets.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.AssetNotFound();
        AssetGuards.EnsureUnlocked(asset);
        AssetGuards.EnsureOpen(asset);
        var now = clock.UtcNow;
        var transfer = new AssetTransfer
        {
            AssetId = asset.Id,
            TransferNumber = AssetNumbering.Dated("TRF", now),
            FromLocationId = asset.LocationId,
            ToLocationId = request.ToLocationId.Value ?? asset.LocationId,
            FromCustodianId = asset.CustodianUserId,
            ToCustodianId = request.ToCustodianId.Value ?? asset.CustodianUserId,
            FromProjectId = asset.ProjectId,
            ToProjectId = request.ToProjectId.Value ?? asset.ProjectId,
            FromCostCenterId = asset.CostCenterId,
            ToCostCenterId = request.ToCostCenterId.Value ?? asset.CostCenterId,
            TransferDate = request.TransferDate.Value ?? DateOnly.FromDateTime(now),
            Status = "completed",
            Reason = request.Reason.Value,
            CompletedAt = now,
        };
        asset.LocationId = transfer.ToLocationId;
        asset.ProjectId = transfer.ToProjectId;
        asset.CostCenterId = transfer.ToCostCenterId;
        await transfers.AddAsync(transfer, cancellationToken).ConfigureAwait(false);
        if (transfer.ToCustodianId is { } custodian && custodian != transfer.FromCustodianId)
        {
            _ = await custody.AssignAsync(asset, custodian, department: null, persistAsset: false, cancellationToken).ConfigureAwait(false);
        }

        assets.Update(asset);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AssetTransferDto>(transfer);
    }
}
