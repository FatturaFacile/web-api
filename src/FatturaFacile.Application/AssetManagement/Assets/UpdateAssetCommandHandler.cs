// <copyright file="UpdateAssetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Assets;

/// <summary>Handles <see cref="UpdateAssetCommand"/> (Laravel "AssetLifecycleService::updateAsset").</summary>
/// <param name="assets">The assets.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateAssetCommandHandler(IRepository<ManagedAsset> assets, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateAssetCommand, ManagedAssetDto>
{
    /// <inheritdoc/>
    public Task<ManagedAssetDto> Handle(UpdateAssetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal? Rounded(decimal? value) => value is { } amount ? AssetFormat.Round2(amount) : null;

    private static string? Serialize(IReadOnlyDictionary<string, JsonElement>? specifications) =>
        specifications is null ? null : JsonSerializer.Serialize(specifications);

    private async Task<ManagedAssetDto> HandleCoreAsync(UpdateAssetCommand request, CancellationToken cancellationToken)
    {
        var asset = await assets.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.AssetNotFound();
        if (asset.IsLocked)
        {
            throw AssetManagementErrors.AssetLocked(asset.AssetNumber);
        }

        asset.Name = request.Name.Value ?? asset.Name;
        asset.Condition = request.Condition.Value ?? asset.Condition;
        asset.ReplacementCost = request.ReplacementCost.Value is { } replacement ? AssetFormat.Round2(replacement) : asset.ReplacementCost;
        asset.Description = request.Description.Or(asset.Description);
        asset.SerialNumber = request.SerialNumber.Or(asset.SerialNumber);
        asset.BarcodeTag = request.BarcodeTag.Or(asset.BarcodeTag);
        asset.AssetClassId = request.AssetClassId.Or(asset.AssetClassId);
        asset.WarrantyProvider = request.WarrantyProvider.Or(asset.WarrantyProvider);
        asset.InsuranceProvider = request.InsuranceProvider.Or(asset.InsuranceProvider);
        asset.InsurancePolicyNumber = request.InsurancePolicyNumber.Or(asset.InsurancePolicyNumber);
        asset.InsuredValue = request.InsuredValue.HasValue ? Rounded(request.InsuredValue.Value) : asset.InsuredValue;
        asset.SpecificationsJson = request.Specifications.HasValue ? Serialize(request.Specifications.Value) : asset.SpecificationsJson;

        // A new end of the warranty or of the insurance arms its expiry alert again.
        if (request.WarrantyExpiryDate.HasValue && request.WarrantyExpiryDate.Value != asset.WarrantyExpiryDate)
        {
            asset.WarrantyExpiryDate = request.WarrantyExpiryDate.Value;
            asset.WarrantyAlertedAt = null;
        }

        if (request.InsuranceExpiryDate.HasValue && request.InsuranceExpiryDate.Value != asset.InsuranceExpiryDate)
        {
            asset.InsuranceExpiryDate = request.InsuranceExpiryDate.Value;
            asset.InsuranceAlertedAt = null;
        }

        assets.Update(asset);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ManagedAssetDto>(asset);
    }
}
