// <copyright file="CmmsAssetWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>Writes the fields of an asset onto the managed asset, its plant profile and its CMMS details.</summary>
/// <param name="book">The asset book.</param>
/// <param name="assets">The managed assets.</param>
/// <param name="profiles">The plant profiles.</param>
/// <param name="details">The CMMS details.</param>
public sealed class CmmsAssetWriter(CmmsAssetBook book, IRepository<ManagedAsset> assets, IRepository<QmcPlantAssetProfile> profiles, IRepository<CmmsAssetDetail> details)
{
    /// <summary>Applies the sent fields and stages the three records.</summary>
    /// <param name="asset">The asset.</param>
    /// <param name="isNew">Whether the asset is new.</param>
    /// <param name="fields">The sent fields.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public Task ApplyAsync(ManagedAsset asset, bool isNew, CmmsAssetFields fields, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(asset);
        ArgumentNullException.ThrowIfNull(fields);
        return ApplyCoreAsync(asset, isNew, fields, cancellationToken);
    }

    private static void ApplyProfile(QmcPlantAssetProfile profile, CmmsAssetFields fields)
    {
        if (fields.AssetLevel.Value is { } level)
        {
            profile.NodeType = CmmsVocabulary.ToNodeType(level);
        }

        profile.Criticality = fields.Criticality.Value ?? profile.Criticality;

        // A finer plant status (degraded, breakdown) is kept while the CMMS status it belongs to does not change.
        if (fields.OperationalStatus.Value is { } status && !string.Equals(CmmsVocabulary.ToStatus(profile.OperationalStatus), status, StringComparison.Ordinal))
        {
            profile.OperationalStatus = CmmsVocabulary.ToPlantStatuses(status)[0];
        }

        profile.Manufacturer = fields.Manufacturer.Or(profile.Manufacturer);
        profile.Model = fields.Model.Or(profile.Model);
        if (fields.Specs.HasValue)
        {
            var clean = fields.Specs.Value?.Where(x => !string.IsNullOrWhiteSpace(x.Key)).ToDictionary(x => x.Key.Trim(), x => x.Value, StringComparer.Ordinal);
            profile.TechnicalSpecs = clean is { Count: > 0 } ? JsonSerializer.Serialize(clean) : null;
        }
    }

    private static void ApplyDetail(CmmsAssetDetail detail, CmmsAssetFields fields)
    {
        detail.ManufactureYear = fields.ManufactureYear.Or(detail.ManufactureYear);
        detail.InstallationDate = fields.InstallationDate.Or(detail.InstallationDate);
        detail.Location = fields.Location.Or(detail.Location);
        detail.Department = fields.Department.Or(detail.Department);
        detail.MeterType = fields.MeterType.Or(detail.MeterType);
        detail.MeterUnit = fields.MeterUnit.Or(detail.MeterUnit);
        if (string.IsNullOrEmpty(detail.MeterUnit) && detail.MeterType is { } meter)
        {
            detail.MeterUnit = CmmsVocabulary.DefaultUnit(meter);
        }

        detail.OperatingHoursPerDay = fields.OperatingHoursPerDay.Value ?? detail.OperatingHoursPerDay;
    }

    private async Task ApplyCoreAsync(ManagedAsset asset, bool isNew, CmmsAssetFields fields, CancellationToken cancellationToken)
    {
        await EnsureUniqueAsync(asset.Id, fields, cancellationToken).ConfigureAwait(false);
        asset.AssetNumber = fields.Code.Value ?? asset.AssetNumber;
        asset.Name = fields.Name.Value ?? asset.Name;
        asset.Description = fields.Description.Or(asset.Description);
        asset.SerialNumber = fields.SerialNumber.Or(asset.SerialNumber);
        asset.WarrantyExpiryDate = fields.WarrantyExpiresAt.Or(asset.WarrantyExpiryDate);
        if (fields.Barcode.HasValue)
        {
            asset.BarcodeTag = string.IsNullOrWhiteSpace(fields.Barcode.Value) ? null : fields.Barcode.Value;
        }

        var (profile, newProfile) = await book.ProfileAsync(asset.Id, cancellationToken).ConfigureAwait(false);
        var (detail, newDetail) = await book.DetailAsync(asset.Id, cancellationToken).ConfigureAwait(false);
        ApplyProfile(profile, fields);
        ApplyDetail(detail, fields);

        if (isNew)
        {
            await assets.AddAsync(asset, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            assets.Update(asset);
        }

        if (newProfile)
        {
            await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            profiles.Update(profile);
        }

        if (newDetail)
        {
            await details.AddAsync(detail, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            details.Update(detail);
        }
    }

    private async Task EnsureUniqueAsync(Guid id, CmmsAssetFields fields, CancellationToken cancellationToken)
    {
        if (fields.Code.Value is { } code && await assets.AnyAsync(x => x.AssetNumber == code && x.Id != id, cancellationToken).ConfigureAwait(false))
        {
            throw CmmsErrors.CodeExists();
        }

        if (fields.Barcode.Value is { Length: > 0 } barcode && await assets.AnyAsync(x => x.BarcodeTag == barcode && x.Id != id, cancellationToken).ConfigureAwait(false))
        {
            throw CmmsErrors.BarcodeExists();
        }
    }
}
