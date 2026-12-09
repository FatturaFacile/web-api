// <copyright file="PpeRegistrar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Writes the received fields on an item and enforces the rules of the register.
/// </summary>
/// <param name="assets">The items.</param>
public sealed class PpeRegistrar(IRepository<PpeAsset> assets)
{
    /// <summary>
    /// Copies the fields that were sent. Size, status, cycles and hours keep their value when sent empty.
    /// </summary>
    /// <param name="asset">The item.</param>
    /// <param name="fields">The fields.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">A maximum ends up below its minimum.</exception>
    public static void Apply(PpeAsset asset, PpeFields fields)
    {
        ArgumentNullException.ThrowIfNull(asset);
        ArgumentNullException.ThrowIfNull(fields);

        asset.Category = fields.Category.Value ?? asset.Category;
        asset.ManufacturerMaxLifespanDate = fields.ManufacturerMaxLifespanDate.Value ?? asset.ManufacturerMaxLifespanDate;
        asset.Size = fields.Size.Value ?? asset.Size;
        asset.Status = fields.Status.Value ?? asset.Status;
        asset.RentalCycleCount = fields.RentalCycleCount.Value ?? asset.RentalCycleCount;
        asset.CumulativeUsageHours = fields.CumulativeUsageHours.Value is { } hours
            ? Math.Round(hours, 2, MidpointRounding.AwayFromZero)
            : asset.CumulativeUsageHours;
        ApplyRanges(asset, fields);
        ApplyDescription(asset, fields);

        if (asset.MaxHeightCm < asset.MinHeightCm)
        {
            throw AdventureParksErrors.Range("max_height_cm");
        }

        if (asset.MaxWeightKg < asset.MinWeightKg)
        {
            throw AdventureParksErrors.Range("max_weight_kg");
        }
    }

    /// <summary>Refuses a serial code that another item of the tenant holds.</summary>
    /// <param name="serialCode">The serial code.</param>
    /// <param name="ignoreId">The item being changed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The code is taken.</exception>
    public async Task EnsureSerialFreeAsync(string serialCode, Guid? ignoreId, CancellationToken cancellationToken)
    {
        if (await assets.AnyAsync(a => a.SerialCode == serialCode && a.Id != ignoreId, cancellationToken).ConfigureAwait(false))
        {
            throw AdventureParksErrors.Serial();
        }
    }

    private static T Sent<T>(Optional<T> field, T current) => field.Or(current);

    private static void ApplyRanges(PpeAsset asset, PpeFields fields)
    {
        asset.MinHeightCm = Sent(fields.MinHeightCm, asset.MinHeightCm);
        asset.MaxHeightCm = Sent(fields.MaxHeightCm, asset.MaxHeightCm);
        asset.MinWeightKg = Sent(fields.MinWeightKg, asset.MinWeightKg);
        asset.MaxWeightKg = Sent(fields.MaxWeightKg, asset.MaxWeightKg);
    }

    private static void ApplyDescription(PpeAsset asset, PpeFields fields)
    {
        asset.Brand = Sent(fields.Brand, asset.Brand);
        asset.Model = Sent(fields.Model, asset.Model);
        asset.BatchNumber = Sent(fields.BatchNumber, asset.BatchNumber);
        asset.PurchaseDate = Sent(fields.PurchaseDate, asset.PurchaseDate);
        asset.FirstUseDate = Sent(fields.FirstUseDate, asset.FirstUseDate);
        asset.LastInspectionDate = Sent(fields.LastInspectionDate, asset.LastInspectionDate);
        asset.NextInspectionDueDate = Sent(fields.NextInspectionDueDate, asset.NextInspectionDueDate);
        asset.Notes = Sent(fields.Notes, asset.Notes);
    }
}
