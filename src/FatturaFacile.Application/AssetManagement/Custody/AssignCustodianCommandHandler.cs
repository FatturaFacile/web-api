// <copyright file="AssignCustodianCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Custody;

/// <summary>Handles <see cref="AssignCustodianCommand"/> (Laravel "AssetOperationsController::assignCustodian").</summary>
/// <param name="assets">The assets.</param>
/// <param name="keeper">The custody keeper.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AssignCustodianCommandHandler(IRepository<ManagedAsset> assets, AssetCustodyKeeper keeper, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<AssignCustodianCommand, AssetCustodianDto>
{
    /// <inheritdoc/>
    public Task<AssetCustodianDto> Handle(AssignCustodianCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssetCustodianDto> HandleCoreAsync(AssignCustodianCommand request, CancellationToken cancellationToken)
    {
        var asset = await assets.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.AssetNotFound();
        AssetGuards.EnsureOpen(asset);
        var custody = await keeper.AssignAsync(asset, request.CustodianUserId.Value!.Value, request.Department.Value, persistAsset: true, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AssetCustodianDto>(custody);
    }
}
