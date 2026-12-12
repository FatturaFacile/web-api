// <copyright file="WeighbridgeWeights.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// Reads the weight of a weighing (the legacy "WeighbridgeService::weightFrom").
/// </summary>
/// <param name="readings">The device readings.</param>
public sealed class WeighbridgeWeights(IRepository<WeighbridgeReading> readings)
{
    /// <summary>
    /// Gets the weight in kg: the device reading when one is named, else the typed weight.
    /// </summary>
    /// <param name="body">The weighing body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The weight, with three decimals.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The body has neither a weight nor a reading.</exception>
    public Task<decimal> WeightAsync(IWeighbridgeWeighingBody body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return WeightCoreAsync(body, cancellationToken);
    }

    private async Task<decimal> WeightCoreAsync(IWeighbridgeWeighingBody body, CancellationToken cancellationToken)
    {
        if (body.ReadingId.Value is { } id)
        {
            var reading = await readings.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw FatturaFacile.Domain.Exceptions.EntityNotFoundException.For(nameof(WeighbridgeReading), id);
            return reading.WeightKg;
        }

        return body.WeightKg.Value is { } weight ? Math.Round(weight, 3, MidpointRounding.AwayFromZero) : throw InventoryWaveErrors.NoWeight();
    }
}
