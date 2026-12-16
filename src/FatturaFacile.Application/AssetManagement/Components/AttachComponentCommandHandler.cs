// <copyright file="AttachComponentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Components;

/// <summary>
/// Handles <see cref="AttachComponentCommand"/> (Laravel "AssetLifecycleService::attachComponent"): the cost allocated to the active
/// components cannot exceed the cost of the asset, and an asset cannot be a component of itself.
/// </summary>
/// <param name="assets">The assets.</param>
/// <param name="components">The components.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AttachComponentCommandHandler(IRepository<ManagedAsset> assets, IRepository<AssetComponent> components, IDateTimeProvider clock, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<AttachComponentCommand, AssetComponentDto>
{
    private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private const int CodeLength = 6;

    /// <inheritdoc/>
    public Task<AssetComponentDto> Handle(AttachComponentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssetComponentDto> HandleCoreAsync(AttachComponentCommand request, CancellationToken cancellationToken)
    {
        var asset = await assets.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.AssetNotFound();
        AssetGuards.EnsureOpen(asset);
        var allocation = AssetFormat.Round2(request.CostAllocation.Value ?? 0m);
        var active = await components.ListAsync(c => c.ParentAssetId == asset.Id && c.Status == "active", cancellationToken).ConfigureAwait(false);
        var allocated = active.Sum(c => c.CostAllocation);
        var cost = asset.CapitalizedCost > 0m ? asset.CapitalizedCost : asset.AcquisitionCost;
        if (allocated + allocation > cost)
        {
            throw AssetManagementErrors.ComponentCostExceedsAsset();
        }

        if (request.ComponentAssetId.Value == asset.Id)
        {
            throw AssetManagementErrors.ComponentOfItself();
        }

        var component = new AssetComponent
        {
            ParentAssetId = asset.Id,
            ComponentAssetId = request.ComponentAssetId.Value,
            ComponentCode = request.ComponentCode.Value ?? ("CMP-" + RandomNumberGenerator.GetString(Alphabet, CodeLength)),
            Name = request.Name.Value!,
            SerialNumber = request.SerialNumber.Value,
            CostAllocation = allocation,
            UsefulLifeMonths = request.UsefulLifeMonths.Value ?? asset.UsefulLifeMonths,
            Condition = request.Condition.Value ?? "new",
            Status = "active",
            InstalledDate = request.InstalledDate.Value ?? DateOnly.FromDateTime(clock.UtcNow),
        };
        await components.AddAsync(component, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AssetComponentDto>(component);
    }
}
