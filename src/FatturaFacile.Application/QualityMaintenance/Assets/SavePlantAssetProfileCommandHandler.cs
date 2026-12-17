// <copyright file="SavePlantAssetProfileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Assets;

/// <summary>Handles <see cref="SavePlantAssetProfileCommand"/>.</summary>
/// <param name="book">The book.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SavePlantAssetProfileCommandHandler(PlantAssetBook book, IUnitOfWork unitOfWork)
    : IRequestHandler<SavePlantAssetProfileCommand, PlantAssetDto>
{
    /// <inheritdoc/>
    public Task<PlantAssetDto> Handle(SavePlantAssetProfileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PlantAssetDto> HandleCoreAsync(SavePlantAssetProfileCommand request, CancellationToken cancellationToken)
    {
        var asset = await book.RequireAsync(request.AssetId, cancellationToken).ConfigureAwait(false);
        var (profile, isNew) = await book.ProfileAsync(asset.Id, cancellationToken).ConfigureAwait(false);
        profile.Criticality = request.Criticality.Value ?? profile.Criticality;
        profile.OperationalStatus = request.OperationalStatus.Value ?? profile.OperationalStatus;
        profile.NodeType = request.NodeType.Value ?? profile.NodeType;
        profile.Manufacturer = request.Manufacturer.Or(profile.Manufacturer);
        profile.Model = request.Model.Or(profile.Model);
        profile.OperatingHours = request.OperatingHours.Value ?? profile.OperatingHours;
        profile.CycleCount = request.CycleCount.Value ?? profile.CycleCount;
        profile.HoursMeterCode = request.HoursMeterCode.Value ?? profile.HoursMeterCode;
        if (request.SpareParts.HasValue)
        {
            profile.SpareParts = JsonSerializer.Serialize(
                (request.SpareParts.Value ?? []).Select(x => new Dictionary<string, object?>(StringComparer.Ordinal) { ["product_id"] = x.ProductId, ["quantity"] = x.Quantity, ["notes"] = x.Notes }));
        }

        if (request.TechnicalSpecs.HasValue)
        {
            profile.TechnicalSpecs = request.TechnicalSpecs.Value is { } specs ? JsonSerializer.Serialize(specs) : null;
        }

        await book.StoreAsync(profile, isNew, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(asset, cancellationToken).ConfigureAwait(false);
    }
}
